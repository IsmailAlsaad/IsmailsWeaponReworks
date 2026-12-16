using System;
using System.IO;
using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// One heavy swing of the Purple Clubberfish: a slow wind-up with the fish raised behind, a hold, a fast slam, a long recovery
    /// (then, when the button was let go, a short put-away). The fish is a spine: every point further from the hand copies the angle the
    /// handle had a little earlier, so the head drags and whips over. The same spine is used to draw, to hit, to test tiles and to lay the trail.
    /// The head touching a solid tile during the slam shakes the ground and bounces the fish back (once per swing).
    /// A held button chains the next swing INSIDE this same projectile (it starts over, nothing is killed and respawned, so the fish is never missing).
    /// After a tile impact the mouth opens at the top of the bounce and the owner sends one PurpleClubberfishBubbleProjectile out.
    /// MULTIPLAYER: the owner's client decides the click, the aim, the swing, the chained swing and the hits. ai[0] = aim, ai[1] = flags
    /// (bit 0 the head has hit a tile, bit 1 this swing chains from the one before, bits 2 and up which swing of the chain this is: a change
    /// tells the other machines to start over), ai[2] = the aim of the swing before; the melee speed and
    /// the point of the tile impact travel in SendExtraAI. Every machine runs the same pose functions; when the impact flag arrives each machine
    /// plays the shake, dust, sound and the bounce for itself. No custom packets.
    /// </summary>
    public class PurpleClubberfishSwingProjectile : ModProjectile, ILagSpineSource
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.PurpleClubberfish;

        float Aim => Projectile.ai[0];
        float PreviousAim => Projectile.ai[2];
        bool Impacted => ((int)Projectile.ai[1] & 1) != 0;
        bool Chained => ((int)Projectile.ai[1] & 2) != 0;
        int SwingIndex => (int)Projectile.ai[1] >> 2;
        int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        float speed = 1f;          // melee speed, captured at the spawn and synced
        Vector2 impactPoint;       // where the head hit the tile, synced

        // Per machine, never synced.
        int ticks;
        float time;
        float previousTime;
        float hitFrom;
        float hitTo;
        float impactTime = -1f;    // swing time of the tile impact: the fish bounces back from there; -1 = no impact
        bool active;               // the slam can hit now
        bool slamAnnounced;
        bool tileArmed;            // the head has been free of tiles once during the slam, so touching one now is a real impact
        bool impactPlayed;
        bool hitSoundPlayed;
        bool endDecided;
        float bounceBlade = float.NaN; // the handle angle (degrees, facing right) the fish bounces to: toward the cursor at the tile hit; NaN = the fixed constant
        bool burped;               // the burp at the top of the bounce has played (every machine); the owner has sent the bubble

        int swingCount;            // the SwingIndex this machine is playing; a different one arriving means the owner started the next swing
        bool armFree;              // the put-away: the arm and the item pose have been handed back to the player
        Vector2 ownerFrom;
        Vector2 ownerTo;
        Vector2[] spine = Array.Empty<Vector2>();    // as posed this tick (drawn)
        Vector2[] sample = Array.Empty<Vector2>();   // scratch for hits, tiles and the trail
        SweepTrail trail;
        readonly RemoteHitTracker remoteHits = new RemoteHitTracker();

        // ---- the timeline ----
        static int WindEnd => PurpleClubberfishTuning.WindUpTicks;
        static int HoldEnd => WindEnd + PurpleClubberfishTuning.HoldTicks;
        static int SlamEnd => HoldEnd + PurpleClubberfishTuning.SlamTicks;
        // After a tile impact: bounce back, hold the burp pose (the burp itself comes in C2), ease back to hanging.
        float CycleEnd => impactTime >= 0f
            ? impactTime + PurpleClubberfishTuning.BounceTicks + PurpleClubberfishTuning.BurpTicks + PurpleClubberfishTuning.BounceRecoverTicks
            : SlamEnd + PurpleClubberfishTuning.RecoverTicks;

        static float Part(float t, float from, int length) => SwingMath.Part(t, from, length);
        static float Smooth(float x) => SwingMath.Smooth(x);

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10000;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // once per swing; cleared when the slam starts
            Projectile.ownerHitCheck = true;
        }

        // Owner only: the aim toward the cursor (mirrored in flipped gravity).
        static float AimAt(Player player)
        {
            Vector2 toMouse = Main.MouseWorld - player.MountedCenter;
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : (player.direction >= 0 ? 0f : MathHelper.Pi);
            return player.gravDir == -1f ? -aim : aim;
        }

        // Owner only: the first swing of a chain (the next ones restart inside this projectile, see Rechain).
        public static void Spawn(Player player, IEntitySource source, int damage, float knockback)
        {
            float aim = AimAt(player);
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<PurpleClubberfishSwingProjectile>(),
                damage, knockback, player.whoAmI, aim, 0f, aim);
        }

        // Owner: the button is still held at the end of a swing, so start the next one in this same projectile, straight from the hanging pose.
        void Rechain(Player owner)
        {
            Projectile.ai[2] = Aim;
            Projectile.ai[0] = AimAt(owner);
            Projectile.ai[1] = (((SwingIndex + 1) & 0xFFF) << 2) | 2;
            Projectile.damage = owner.GetWeaponDamage(owner.HeldItem);
            Projectile.knockBack = owner.GetWeaponKnockback(owner.HeldItem, owner.HeldItem.knockBack);
            speed = Math.Max(0.1f, owner.GetTotalAttackSpeed(DamageClass.Melee));
            impactPoint = Vector2.Zero;
            Projectile.netUpdate = true;
            StartOver();
        }

        // Every machine: forget the swing before and begin the next one (the old trail keeps fading on its own).
        void StartOver()
        {
            swingCount = SwingIndex;
            if (trail != null)
                DetachedTrails.Hand(trail);
            trail = null;
            time = 0f;
            previousTime = 0f;
            impactTime = -1f;
            active = false;
            slamAnnounced = false;
            tileArmed = false;
            impactPlayed = false;
            hitSoundPlayed = false;
            endDecided = false;
            armFree = false;
            burped = false;
            bounceBlade = float.NaN;
            Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player owner = Owner;
            speed = Math.Max(0.1f, owner.GetTotalAttackSpeed(DamageClass.Melee));
            ApplyPose(owner);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(speed);
            writer.Write(impactPoint.X);
            writer.Write(impactPoint.Y);
            writer.Write(bounceBlade);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            speed = reader.ReadSingle();
            impactPoint = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            bounceBlade = reader.ReadSingle();
        }

        // ---- the pose functions ----

        // The arm and the handle's angle (degrees, facing right) at swing time t, with the bounce if the head has hit a tile.
        void PoseAt(float t, out float arm, out float blade)
        {
            if (impactTime < 0f || t < impactTime)
            {
                BasePoseAt(t, out arm, out blade);
                return;
            }
            BasePoseAt(impactTime, out float fromArm, out float fromBlade);
            float toBlade = float.IsNaN(bounceBlade) ? PurpleClubberfishTuning.BounceBladeDeg : bounceBlade;
            float toArm = toBlade + (PurpleClubberfishTuning.BounceArmDeg - PurpleClubberfishTuning.BounceBladeDeg); // keeps the arm's lead over the handle
            float bounceEnd = impactTime + PurpleClubberfishTuning.BounceTicks;
            float holdEnd = bounceEnd + PurpleClubberfishTuning.BurpTicks;
            if (t < bounceEnd)
            {
                float x = 1f - Part(t, impactTime, PurpleClubberfishTuning.BounceTicks);
                float p = 1f - x * x * x; // fast off the tile, slowing at the top
                arm = MathHelper.Lerp(fromArm, toArm, p);
                blade = MathHelper.Lerp(fromBlade, toBlade, p);
            }
            else if (t < holdEnd)
            {
                arm = toArm;
                blade = toBlade;
            }
            else
            {
                float p = Smooth(Part(t, holdEnd, PurpleClubberfishTuning.BounceRecoverTicks));
                arm = MathHelper.Lerp(toArm, PurpleClubberfishTuning.RestArmDeg, p);
                blade = MathHelper.Lerp(toBlade, PurpleClubberfishTuning.RestBladeDeg, p);
            }
        }

        // The swing without a bounce.
        static void BasePoseAt(float t, out float arm, out float blade)
        {
            float cockArm = PurpleClubberfishTuning.RaiseArmDeg + PurpleClubberfishTuning.CockDeg;
            float cockBlade = PurpleClubberfishTuning.RaiseBladeDeg + PurpleClubberfishTuning.CockDeg;

            if (t < WindEnd)
            {
                float p = Smooth(Part(t, 0, PurpleClubberfishTuning.WindUpTicks));
                arm = MathHelper.Lerp(PurpleClubberfishTuning.RestArmDeg, PurpleClubberfishTuning.RaiseArmDeg, p);
                blade = MathHelper.Lerp(PurpleClubberfishTuning.RestBladeDeg, PurpleClubberfishTuning.RaiseBladeDeg, p);
            }
            else if (t < HoldEnd)
            {
                float p = Smooth(Part(t, WindEnd, PurpleClubberfishTuning.HoldTicks));
                arm = MathHelper.Lerp(PurpleClubberfishTuning.RaiseArmDeg, cockArm, p);
                blade = MathHelper.Lerp(PurpleClubberfishTuning.RaiseBladeDeg, cockBlade, p);
            }
            else if (t < SlamEnd)
            {
                float p = SwingMath.Swing(Part(t, HoldEnd, PurpleClubberfishTuning.SlamTicks), PurpleClubberfishTuning.SlamPeak);
                arm = MathHelper.Lerp(cockArm, PurpleClubberfishTuning.SlamArmDeg, p);
                blade = MathHelper.Lerp(cockBlade, PurpleClubberfishTuning.SlamBladeDeg, p);
            }
            else
            {
                float p = Smooth(Part(t, SlamEnd, PurpleClubberfishTuning.RecoverTicks));
                arm = MathHelper.Lerp(PurpleClubberfishTuning.SlamArmDeg, PurpleClubberfishTuning.RestArmDeg, p);
                blade = MathHelper.Lerp(PurpleClubberfishTuning.SlamBladeDeg, PurpleClubberfishTuning.RestBladeDeg, p);
            }
        }

        // 0 = not there, 1 = full size. The first swing pops the fish out of the hand; a chained one has it already; the put-away shrinks it.
        float GrowAt(float t)
        {
            if (t < CycleEnd)
            {
                if (Chained)
                    return 1f;
                float x = Part(t, 0, PurpleClubberfishTuning.GrowTicks) - 1f;
                return Math.Max(0f, 1f + 2.4f * x * x * x + 1.4f * x * x);
            }
            return 1f - Smooth(Part(t, CycleEnd, PurpleClubberfishTuning.PutAwayTicks));
        }

        // The bend is Common/LagSpine: each point of the spine copies the handle's angle from a moment earlier.
        float ILagSpineSource.LagTicks => PurpleClubberfishTuning.LagTicks;
        float ILagSpineSource.LagPower => PurpleClubberfishTuning.LagPower;
        float ILagSpineSource.MaxBendDeg => PurpleClubberfishTuning.MaxBendDeg;
        float ILagSpineSource.CurlDeg => PurpleClubberfishTuning.CurlDeg;

        float ILagSpineSource.DraggedAngle(float past, float along)
        {
            PoseAt(past, out _, out float dragged);
            return dragged;
        }

        Vector2 ILagSpineSource.DirectionOf(float degrees, float t) => HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(degrees, t));

        static float PitchOf(float aim) => SwingMath.PitchOf(aim, PurpleClubberfishTuning.AimTiltMaxDeg);

        float Pitch(float t) => MathHelper.Lerp(PitchOf(PreviousAim), PitchOf(Aim), Smooth(Part(t, 0, PurpleClubberfishTuning.WindUpTicks)));

        float WorldOf(float degrees, float t) => HeldSwordPose.ToWorld(Facing, MathHelper.ToRadians(degrees) + Pitch(t));

        static int Points => Math.Max(4, PurpleClubberfishTuning.Segments) + 1;

        // Fills 'points' with the spine at swing time t, with the owner shifted to where they were then.
        void BuildSpine(float t, Vector2 shift, ref Vector2[] points)
        {
            int count = Points;
            if (points.Length != count)
                points = new Vector2[count];

            PoseAt(t, out float arm, out float handle);
            float grow = GrowAt(t);
            float scale = Projectile.scale * grow;
            float step = PurpleClubberfishMesh.SpineLength * scale / (count - 1);
            Vector2 first = HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(handle, t));
            Vector2 start = HeldSwordPose.HandWorld(Owner, WorldOf(arm, t)) + shift - first * (PurpleClubberfishTuning.GripOffset * scale);
            LagSpine.Build(this, t, start, step, handle, grow, ref points, count);
        }

        static bool CanHold(Player owner) => !owner.noItems && !owner.CCed && owner.HeldItem.type == ItemID.PurpleClubberfish;

        // The put-away: ease the arm from the end of the recovery to hanging, then stop posing the player.
        void DropArm(Player owner)
        {
            if (armFree)
                return;
            // Swapped away or stunned: the arm and itemAnimation belong to something else now, so don't write either.
            if (!CanHold(owner))
            {
                armFree = true;
                return;
            }
            int length = Math.Max(1, Math.Min(PurpleClubberfishTuning.ArmDropTicks, PurpleClubberfishTuning.PutAwayTicks));
            float p = Part(time, CycleEnd, length);
            PoseAt(CycleEnd, out float arm, out _);
            float from = WorldOf(arm, CycleEnd);
            float worldArm = from + MathHelper.WrapAngle(MathHelper.PiOver2 - from) * Smooth(p); // PiOver2 = hanging
            owner.ChangeDir(Facing);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Projectile.Center = HeldSwordPose.HandWorld(owner, worldArm);
            armFree = p >= 1f;
            // 0 ends the use pose. CanUseItem still blocks the next swing, because this projectile is alive until the put-away ends.
            owner.itemAnimation = armFree ? 0 : 2;
            owner.itemTime = armFree ? 0 : 2;
        }

        void ApplyPose(Player owner)
        {
            float t = Math.Min(time, CycleEnd);
            PoseAt(t, out float arm, out _);
            float worldArm = WorldOf(arm, t);
            owner.ChangeDir(Facing);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Projectile.Center = HeldSwordPose.HandWorld(owner, worldArm);
            Projectile.spriteDirection = Facing;
            Projectile.scale = PurpleClubberfishTuning.FishScale * owner.GetAdjustedItemScale(owner.HeldItem);
            // Not the owner's heldProj on purpose: the mesh draws in the normal projectile pass, so the hand stays over the grip.
            owner.itemAnimation = 2;
            owner.itemTime = 2;
        }

        // ---- AI ----

        public override void AI()
        {
            Player owner = Owner;
            // During the put-away it stays alive whatever is held: it is what blocks the next swing, so swapping away and back can't skip it.
            if (!owner.active || owner.dead || (time < CycleEnd && !CanHold(owner)))
            {
                Projectile.Kill();
                return;
            }
            // Another machine: the owner started the next swing of the chain.
            if (!IsOwner && SwingIndex != swingCount)
                StartOver();
            if (time >= CycleEnd && !endDecided)
            {
                endDecided = true;
                // Still held: the owner starts the next swing in this same tick, inside this same projectile, straight from the hanging pose.
                if (IsOwner && CanHold(owner) && owner.controlUseItem && !owner.mouseInterface)
                    Rechain(owner);
            }
            if (time >= CycleEnd + PurpleClubberfishTuning.PutAwayTicks)
            {
                if (!armFree && CanHold(owner))
                {
                    owner.itemAnimation = 0;
                    owner.itemTime = 0;
                }
                Projectile.Kill();
                return;
            }

            if (ticks == 0)
            {
                ownerTo = owner.Center;
                previousTime = time;
                if (!Chained)
                    PurpleClubberfishFx.PlayGrow(owner.Center);
            }
            ownerFrom = ownerTo;
            ownerTo = owner.Center;

            if (time < CycleEnd)
                ApplyPose(owner);
            else
                DropArm(owner);
            BuildSpine(time, Vector2.Zero, ref spine);
            hitFrom = previousTime;
            hitTo = time;
            UpdateBurp(owner);

            // The head keeps moving for LagTicks after the handle stops, so it can still hit for that long.
            active = impactTime < 0f && time >= HoldEnd && time < SlamEnd + PurpleClubberfishTuning.LagTicks && GrowAt(time) >= PurpleClubberfishTuning.MinHitSize;
            if (active && !slamAnnounced)
            {
                slamAnnounced = true;
                hitSoundPlayed = false;
                Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
                PurpleClubberfishFx.PlaySlam(owner.Center);
                StartTrail();
            }

            if (active)
            {
                if (time != previousTime)
                {
                    LayTrail();
                    FlingDust();
                }
                if (IsOwner)
                    CheckTileContact();
                else
                    remoteHits.Update(Projectile, 1, HitEffects);
            }
            // Another machine's swing: the owner told us the head hit a tile.
            if (!IsOwner && Impacted && !impactPlayed)
                PlayImpact(impactPoint == Vector2.Zero ? spine[spine.Length - 1] : impactPoint);

            trail?.Tick();
            previousTime = time;
            time += speed;
            ticks++;
        }

        // ---- tiles ----

        static bool SolidTile(int x, int y) => TileDust.IsSolid(x, y);

        static bool SolidAt(Vector2 position) => SolidTile((int)(position.X / 16f), (int)(position.Y / 16f));

        // The head part of the spine (TileHitFromAlong to the tip, a little wide) touches a solid tile; 'contact' is the point nearest the tip.
        bool HeadTouchesTile(Vector2[] points, out Vector2 contact)
        {
            contact = default;
            if (points.Length < 2)
                return false;
            int steps = Math.Max(2, PurpleClubberfishTuning.TileProbeSteps);
            float radius = PurpleClubberfishTuning.TileHitRadius * Projectile.scale;
            for (int s = 0; s <= steps; s++)
            {
                float along = MathHelper.Lerp(1f, PurpleClubberfishTuning.TileHitFromAlong, s / (float)steps);
                Vector2 point = LagSpine.PointOn(points, along);
                Vector2 tangent = (LagSpine.PointOn(points, along + 0.05f) - LagSpine.PointOn(points, along - 0.05f)).SafeNormalize(Vector2.UnitX);
                Vector2 side = new Vector2(-tangent.Y, tangent.X) * radius;
                if (SolidAt(point))
                {
                    contact = point;
                    return true;
                }
                if (SolidAt(point + side))
                {
                    contact = point + side;
                    return true;
                }
                if (SolidAt(point - side))
                {
                    contact = point - side;
                    return true;
                }
            }
            return false;
        }

        // Owner only: the slam's poses between last tick and now, so a thin tile is not skipped. Once per swing.
        void CheckTileContact()
        {
            if (Impacted)
                return;
            int steps = Math.Max(1, PurpleClubberfishTuning.TileSweepSteps);
            for (int s = 1; s <= steps; s++)
            {
                float fraction = s / (float)steps;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BuildSpine(MathHelper.Lerp(hitFrom, hitTo, fraction), shift, ref sample);
                if (!HeadTouchesTile(sample, out Vector2 contact))
                {
                    tileArmed = true;
                    continue;
                }
                if (!tileArmed)
                    continue; // the head started the slam inside a block (a low ceiling, a wall behind): not an impact
                impactPoint = contact;
                impactTime = MathHelper.Lerp(hitFrom, hitTo, fraction);
                bounceBlade = BounceBladeTowardMouse();

                Projectile.ai[1] = (int)Projectile.ai[1] | 1;
                Projectile.netUpdate = true;
                PlayImpact(contact);
                return;
            }
        }

        // Owner only, at the tile hit: the handle angle that points the fish at the cursor, blended with the fixed bounce pose.
        float BounceBladeTowardMouse()
        {
            Vector2 toMouse = Main.MouseWorld - Owner.MountedCenter;
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : Aim;
            if (Owner.gravDir == -1f)
                aim = -aim;
            float local = MathHelper.WrapAngle(Facing == 1 ? aim : MathHelper.Pi - aim); // the cursor's angle for a fish facing right
            float degrees = MathHelper.ToDegrees(local - PitchOf(Aim));                   // pose angles are relative to the swing's tilt
            degrees = MathHelper.Lerp(PurpleClubberfishTuning.BounceBladeDeg, degrees, PurpleClubberfishTuning.BounceAimBlend);
            return MathHelper.Clamp(degrees, PurpleClubberfishTuning.BounceAimMinDeg, PurpleClubberfishTuning.BounceAimMaxDeg);
        }

        // The open side of the surface at 'point': away from the solid tiles around it.
        Vector2 SurfaceNormal(Vector2 point)
        {
            int cx = (int)(point.X / 16f);
            int cy = (int)(point.Y / 16f);
            Vector2 open = Vector2.Zero;
            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dy = -2; dy <= 2; dy++)
                {
                    if ((dx != 0 || dy != 0) && !SolidTile(cx + dx, cy + dy))
                        open += new Vector2(dx, dy);
                }
            }
            return open.SafeNormalize(new Vector2(0f, -Owner.gravDir));
        }

        // Every machine, once per swing: the hit stop, the shake, the dust and the sound.
        void PlayImpact(Vector2 point)
        {
            impactPlayed = true;
            if (impactTime < 0f)
                impactTime = time; // another machine's copy: the bounce starts when the news arrives
            if (Main.dedServ)
                return;
            PurpleClubberfishFx.TileImpact(point, SurfaceNormal(point), (int)(point.X / 16f), (int)(point.Y / 16f));
        }

        // ---- the burp ----

        // The mouth is open from the top of the bounce through the hold (plus a little).
        bool MouthOpen(float t)
        {
            float from = impactTime + PurpleClubberfishTuning.BounceTicks;
            return impactTime >= 0f && t >= from && t < from + PurpleClubberfishTuning.BurpTicks + PurpleClubberfishTuning.MouthLingerTicks;
        }

        // Every machine plays the burp when the fish reaches the top of the bounce; only the owner sends the bubble (a synced projectile).
        void UpdateBurp(Player owner)
        {
            if (burped || impactTime < 0f || spine.Length < 2 || time < impactTime + PurpleClubberfishTuning.BounceTicks)
                return;
            burped = true;
            // Everything is taken from the pose of THIS tick (the burp moment), not from the tile hit: the bubble starts at the head tip as it is
            // now and flies away from the player's hand along the line of the fish.
            PoseAt(time, out float arm, out _);
            Vector2 hand = HeldSwordPose.HandWorld(owner, WorldOf(arm, time));
            Vector2 tip = LagSpine.PointOn(spine, 1f);
            Vector2 direction = (tip - hand).SafeNormalize(Vector2.UnitX * Facing);
            Vector2 mouth = tip + direction * (PurpleClubberfishTuning.MouthForwardPx * Projectile.scale);
            PurpleClubberfishFx.Burp(mouth, direction);
            if (!IsOwner)
                return;
            int damage = Math.Max(1, (int)(Projectile.damage * PurpleClubberfishTuning.BlastDamageMultiplier));
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), mouth, direction * PurpleClubberfishTuning.BubbleSpeed,
                ModContent.ProjectileType<PurpleClubberfishBubbleProjectile>(), damage, Projectile.knockBack * PurpleClubberfishTuning.BlastKnockbackMultiplier, Projectile.owner);
        }

        // ---- trail and dust ----

        void StartTrail()
        {
            if (Main.dedServ)
                return;
            trail = new SweepTrail(new PurpleClubberfishTrailStyle(), IsOwner);
        }

        void LayTrail()
        {
            if (Main.dedServ || trail == null)
                return;
            int samples = Math.Max(1, PurpleClubberfishTuning.TrailSamplesPerTick);
            for (int k = 1; k <= samples; k++)
            {
                float fraction = k / (float)samples;
                float t = MathHelper.Lerp(previousTime, time, fraction);
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BuildSpine(t, shift, ref sample);
                // A straight line from the base of the fish toward the head tip (not the bent spine), but the outer edge is a fixed distance
                // from the base, not at the tip; 'fraction' feeds the width ramp.
                Vector2 basePoint = sample[0];
                Vector2 direction = (sample[sample.Length - 1] - basePoint).SafeNormalize(Vector2.UnitX * Facing);
                trail.AddBlade(basePoint, direction, PurpleClubberfishTuning.TrailOuterPx * Projectile.scale, 1f, PurpleClubberfishTuning.TrailInner, 1f, fraction);
            }
        }

        // Dust off the head while it moves fast.
        void FlingDust()
        {
            if (Main.dedServ || spine.Length < 2)
                return;
            BuildSpine(Math.Max(0f, previousTime), Vector2.Zero, ref sample);
            Vector2 now = LagSpine.PointOn(spine, 1f);
            Vector2 motion = now - LagSpine.PointOn(sample, 1f);
            if (motion.Length() >= PurpleClubberfishTuning.FlingMinSpeed)
                PurpleClubberfishFx.Fling(now, motion);
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return active ? (bool?)null : false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!active)
                return false;
            int steps = Math.Max(1, PurpleClubberfishTuning.SweepHitSteps);
            for (int s = 1; s <= steps; s++)
            {
                float fraction = s / (float)steps;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BuildSpine(MathHelper.Lerp(hitFrom, hitTo, fraction), shift, ref sample);
                for (int i = 0; i < sample.Length - 1; i++)
                {
                    if ((i + 1f) / (sample.Length - 1) < PurpleClubberfishTuning.HitStart)
                        continue;
                    float point = 0f;
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), sample[i], sample[i + 1],
                        PurpleClubberfishTuning.HitWidth * Projectile.scale, ref point))
                        return true;
                }
            }
            return false;
        }

        public override void CutTiles()
        {
            if (!active || spine.Length < 2)
                return;
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            for (int i = 0; i < spine.Length - 1; i++)
                Utils.PlotTileLine(spine[i], spine[i + 1], PurpleClubberfishTuning.HitWidth, DelegateMethods.CutTiles);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X > Owner.Center.X ? 1 : -1;
            modifiers.SourceDamage *= PurpleClubberfishTuning.SwingDamageMultiplier;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            HitEffects(target);
            // Vanilla's Confused: put on by the owner's client (the buff syncs itself).
            if (IsOwner && Main.rand.NextFloat() < PurpleClubberfishTuning.ConfusedChance)
            {
                int seconds = Main.rand.Next(PurpleClubberfishTuning.ConfusedMinSeconds, PurpleClubberfishTuning.ConfusedMaxSeconds + 1);
                target.AddBuff(BuffID.Confused, 60 * seconds);
            }
        }

        // Runs on the owner (OnHitNPC) and on every other machine (RemoteHitTracker): the hit stop and the effects.
        void HitEffects(NPC target)
        {
            if (Main.dedServ || spine.Length < 2)
                return;
            Vector2 contact = Contact.EntryPoint(spine[0], spine[spine.Length - 1], target.Hitbox);
            Vector2 away = (target.Center - Owner.MountedCenter).SafeNormalize(Vector2.UnitX * Facing);
            PurpleClubberfishFx.Hit(contact, away, !hitSoundPlayed);
            hitSoundPlayed = true;
        }

        public override void OnKill(int timeLeft)
        {
            if (trail != null)
                DetachedTrails.Hand(trail);
            trail = null;
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            trail?.Draw();

            float grow = GrowAt(previousTime);
            if (spine.Length >= 2 && grow > 0.02f)
                PurpleClubberfishMesh.Draw(spine, spine.Length, Projectile.scale * grow, Facing * Owner.gravDir, MouthOpen(previousTime));

            if (PurpleClubberfishTuning.ShowHitboxDebug)
                DrawDebug();
            return false;
        }

        // ShowHitboxDebug: the spine as posed this tick. Magenta = the swing hit can hit, grey = can't, cyan = the part that tests tiles.
        void DrawDebug()
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            for (int i = 0; i < spine.Length - 1; i++)
            {
                bool head = (i + 1f) / (spine.Length - 1) >= PurpleClubberfishTuning.TileHitFromAlong;
                Color color = head && active ? Color.Cyan : active ? Color.Magenta : Color.Gray;
                Vector2 along = spine[i + 1] - spine[i];
                Main.spriteBatch.Draw(pixel, spine[i] - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, along.ToRotation(),
                    new Vector2(0f, 0.5f), new Vector2(along.Length(), 2f), SpriteEffects.None, 0f);
            }
        }
    }
}