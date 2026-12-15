using System;
using System.Collections.Generic;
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

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>
    /// One whole cycle of the Tentacle Spike: grow into the up swing, turn, down swing, shrinking to nothing as the hand stops, pause.
    /// The tentacle is a spine: every point further from the hand copies the angle the handle had a little earlier, so it drags.
    /// The same spine is used to draw, to hit and to lay the trails.
    /// A hit can move a spike off the tentacle into the enemy (TentacleSpikeProjectile); a new cycle grows all three back.
    /// MULTIPLAYER: the owner's client decides the click, the aim, the next cycle and the hits. ai[0] = aim, ai[1] = lost spikes (one bit
    /// each), ai[2] = the aim of the cycle before; the melee speed travels in SendExtraAI.
    /// Every machine runs the same pose functions; no custom packets.
    /// </summary>
    public class TentacleSpikeSwingProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.TentacleSpike;

        float Aim => Projectile.ai[0];
        float PreviousAim => Projectile.ai[2];
        // ai[1] bit set = that spike has left the tentacle: it is not drawn and its trail stops.
        bool HasSpike(int index) => ((int)Projectile.ai[1] & (1 << index)) == 0;
        int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        float speed = 1f;      // melee speed, captured at the spawn and synced

        // Per machine, never synced.
        int ticks;
        float time;
        float previousTime;
        float hitFrom;
        float hitTo;
        int swing = -1;        // -1 nothing can be hit, 0 the up swing, 1 the down swing
        int announced = -1;    // the last swing that started
        bool shrinkAnnounced;
        bool hitSoundPlayed;
        Vector2 ownerFrom;
        Vector2 ownerTo;
        Vector2[] spine = Array.Empty<Vector2>();    // as posed this tick (drawn)
        Vector2[] sample = Array.Empty<Vector2>();   // scratch for hits and trails
        SweepTrail[] trails = Array.Empty<SweepTrail>();   // one per spike
        bool armFree;          // the pause: the arm and the item pose have been handed back to the player
        readonly List<int> spiked = new List<int>();       // owner only: enemies that took a spike this swing
        readonly RemoteHitTracker remoteHits = new RemoteHitTracker();

        // ---- the timeline ----
        static int UpEnd => TentacleSpikeTuning.UpTicks;
        static int DownStart => UpEnd + TentacleSpikeTuning.TurnTicks;
        static int CycleEnd => DownStart + TentacleSpikeTuning.DownTicks;
        static int ShrinkStart => CycleEnd - TentacleSpikeTuning.ShrinkTicks;

        static float Part(float t, int from, int length) => MathHelper.Clamp((t - from) / Math.Max(1, length), 0f, 1f);
        static float Smooth(float x) => MathHelper.SmoothStep(0f, 1f, x);

        // Speeds up evenly until 'peak', then slows evenly to a full stop.
        static float Swing(float x, float peak)
        {
            peak = MathHelper.Clamp(peak, 0.05f, 0.95f);
            return x < peak ? x * x / peak : 1f - (1f - x) * (1f - x) / (1f - peak);
        }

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
            Projectile.localNPCHitCooldown = -1; // once per swing; cleared when a swing starts
            Projectile.ownerHitCheck = true;
        }

        // Owner only.
        public static void Spawn(Player player, IEntitySource source, int damage, float knockback)
        {
            Vector2 toMouse = Main.MouseWorld - player.MountedCenter;
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : (player.direction >= 0 ? 0f : MathHelper.Pi);
            if (player.gravDir == -1f)
                aim = -aim;
            // The cycle before, if this one chains from it, so the tilt eases over instead of snapping.
            float before = aim;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (other.active && other.owner == player.whoAmI && other.ModProjectile is TentacleSpikeSwingProjectile)
                    before = other.ai[0];
            }
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<TentacleSpikeSwingProjectile>(),
                damage, knockback, player.whoAmI, aim, 0f, before);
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
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            speed = reader.ReadSingle();
        }

        // ---- the pose functions ----

        // The arm and the handle's angle (degrees, facing right) at cycle time t.
        static void PoseAt(float t, out float arm, out float blade)
        {
            float topArm = TentacleSpikeTuning.TopArmDeg + TentacleSpikeTuning.TopDriftDeg;
            float topBlade = TentacleSpikeTuning.TopBladeDeg + TentacleSpikeTuning.TopDriftDeg;

            if (t < UpEnd)
            {
                float p = Swing(Part(t, 0, TentacleSpikeTuning.UpTicks), TentacleSpikeTuning.UpPeak);
                arm = MathHelper.Lerp(TentacleSpikeTuning.LowArmDeg, TentacleSpikeTuning.TopArmDeg, p);
                blade = MathHelper.Lerp(TentacleSpikeTuning.LowBladeDeg, TentacleSpikeTuning.TopBladeDeg, p);
            }
            else if (t < DownStart)
            {
                float p = Smooth(Part(t, UpEnd, TentacleSpikeTuning.TurnTicks));
                arm = MathHelper.Lerp(TentacleSpikeTuning.TopArmDeg, topArm, p);
                blade = MathHelper.Lerp(TentacleSpikeTuning.TopBladeDeg, topBlade, p);
            }
            else
            {
                float p = Swing(Part(t, DownStart, TentacleSpikeTuning.DownTicks), TentacleSpikeTuning.DownPeak);
                arm = MathHelper.Lerp(topArm, TentacleSpikeTuning.LowArmDeg, p);
                blade = MathHelper.Lerp(topBlade, TentacleSpikeTuning.LowBladeDeg, p);
            }
        }

        // 0 = not there, 1 = full size. Pops a little past 1 when it finishes growing; reaches 0 when the cycle ends.
        static float GrowAt(float t)
        {
            if (t < ShrinkStart)
            {
                float x = Part(t, 0, TentacleSpikeTuning.GrowTicks) - 1f;
                return Math.Max(0f, 1f + 2.4f * x * x * x + 1.4f * x * x);
            }
            return 1f - Smooth(Part(t, ShrinkStart, TentacleSpikeTuning.ShrinkTicks));
        }

        // The tip's flick past the end of a swing.
        static float Whip(float t, int swingEnd, float direction)
        {
            float u = (t - swingEnd) / Math.Max(1, TentacleSpikeTuning.WhipTicks);
            return u <= 0f || u >= 1f ? 0f : direction * TentacleSpikeTuning.WhipDeg * MathF.Sin(u * MathHelper.Pi);
        }

        // The angle of the tentacle at 'along' (0 = hand, 1 = tip) at cycle time t.
        static float AngleAt(float t, float along, float handle, float grow)
        {
            float past = Math.Max(0f, t - TentacleSpikeTuning.LagTicks * MathF.Pow(along, TentacleSpikeTuning.LagPower));
            PoseAt(past, out _, out float dragged);
            dragged += Whip(past, UpEnd, -1f) * along; // no flick after the down swing: it is shrinking there
            float max = TentacleSpikeTuning.MaxBendDeg;
            float bend = MathHelper.Clamp(dragged - handle, -max, max);
            return handle + bend + TentacleSpikeTuning.CurlDeg * along * Math.Max(0f, 1f - grow);
        }

        static float PitchOf(float aim)
        {
            float local = MathHelper.WrapAngle(Math.Cos(aim) >= 0.0 ? aim : MathHelper.Pi - aim);
            float max = MathHelper.ToRadians(TentacleSpikeTuning.AimTiltMaxDeg);
            return MathHelper.Clamp(local, -max, max);
        }

        float Pitch(float t) => MathHelper.Lerp(PitchOf(PreviousAim), PitchOf(Aim), Smooth(Part(t, 0, TentacleSpikeTuning.GrowTicks)));

        float WorldOf(float degrees, float t) => HeldSwordPose.ToWorld(Facing, MathHelper.ToRadians(degrees) + Pitch(t));

        static int Points => Math.Max(4, TentacleSpikeTuning.Segments) + 1;

        // Fills 'points' with the spine at cycle time t, with the owner shifted to where they were then.
        void BuildSpine(float t, Vector2 shift, ref Vector2[] points)
        {
            int count = Points;
            if (points.Length != count)
                points = new Vector2[count];

            PoseAt(t, out float arm, out float handle);
            float grow = GrowAt(t);
            float scale = Projectile.scale * grow;
            float step = TentacleSpikeMesh.SpineLength * scale / (count - 1);
            Vector2 first = HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(handle, t));
            points[0] = HeldSwordPose.HandWorld(Owner, WorldOf(arm, t)) + shift - first * (TentacleSpikeTuning.GripOffset * scale);
            for (int i = 1; i < count; i++)
            {
                float along = (i - 0.5f) / (count - 1);
                float angle = AngleAt(t, along, handle, grow);
                points[i] = points[i - 1] + HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(angle, t)) * step;
            }
        }

        static Vector2 PointOn(Vector2[] points, float along)
        {
            float x = MathHelper.Clamp(along, 0f, 1f) * (points.Length - 1);
            int i = Math.Min(points.Length - 2, (int)x);
            return Vector2.Lerp(points[i], points[i + 1], x - i);
        }

        static bool CanHold(Player owner) => !owner.noItems && !owner.CCed && owner.HeldItem.type == ItemID.TentacleSpike;

        // The pause: ease the arm from the end of the down swing to hanging, then stop posing the player.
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
            int length = Math.Max(1, Math.Min(TentacleSpikeTuning.ArmDropTicks, TentacleSpikeTuning.PauseTicks));
            float p = Part(time, CycleEnd, length);
            PoseAt(CycleEnd, out float arm, out _);
            float from = WorldOf(arm, CycleEnd);
            float worldArm = from + MathHelper.WrapAngle(MathHelper.PiOver2 - from) * Smooth(p); // PiOver2 = hanging
            owner.ChangeDir(Facing);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Projectile.Center = HeldSwordPose.HandWorld(owner, worldArm);
            armFree = p >= 1f;
            // 0 ends the use pose. CanUseItem still blocks the next pair, because this projectile is alive until the pause ends.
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
            Projectile.scale = TentacleSpikeTuning.SwordScale * owner.GetAdjustedItemScale(owner.HeldItem);
            // Not the owner's heldProj on purpose: the mesh draws in the normal projectile pass, so the hand stays over the grip.
            owner.itemAnimation = 2;
            owner.itemTime = 2;
        }

        // ---- AI ----

        public override void AI()
        {
            Player owner = Owner;
            // During the pause it stays alive whatever is held: it is what blocks the next pair, so swapping away and back can't skip it.
            if (!owner.active || owner.dead || (time < CycleEnd && !CanHold(owner)))
            {
                Projectile.Kill();
                return;
            }
            if (time >= CycleEnd + TentacleSpikeTuning.PauseTicks)
            {
                // Still held: the owner starts the next cycle in the same tick.
                if (IsOwner && CanHold(owner) && owner.controlUseItem && !owner.mouseInterface)
                {
                    Spawn(owner, Projectile.GetSource_FromThis(), owner.GetWeaponDamage(owner.HeldItem),
                        owner.GetWeaponKnockback(owner.HeldItem, owner.HeldItem.knockBack));
                }
                else if (!armFree && CanHold(owner))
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
                TentacleSpikeFx.PlayGrow(owner.Center);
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

            // The tip keeps moving for LagTicks after the handle stops, so it can still hit for that long.
            float tail = TentacleSpikeTuning.LagTicks;
            swing = GrowAt(time) < TentacleSpikeTuning.MinHitSize ? -1
                : time >= DownStart ? 1
                : time < UpEnd + tail ? 0
                : -1;
            if (swing >= 0 && swing != announced)
            {
                announced = swing;
                hitSoundPlayed = false;
                spiked.Clear();
                Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
                TentacleSpikeFx.PlaySwing(owner.Center, swing == 1);
                StartTrails();
            }
            if (!shrinkAnnounced && time >= ShrinkStart)
            {
                shrinkAnnounced = true;
                TentacleSpikeFx.PlayShrink(spine[0]);
            }

            if (swing >= 0)
            {
                LayTrails();
                float along = Main.rand.NextFloat(0.4f, 1f);
                BuildSpine(Math.Max(0f, time - 1f), Vector2.Zero, ref sample);
                TentacleSpikeFx.Drip(PointOn(spine, along), PointOn(spine, along) - PointOn(sample, along));
                if (!IsOwner)
                    remoteHits.Update(Projectile, swing, HitEffects);
            }

            foreach (SweepTrail trail in trails)
                trail.Tick();
            previousTime = time;
            time += speed;
            ticks++;
        }

        // ---- trails ----

        static float SpikeAlong(int index) => index switch
        {
            0 => TentacleSpikeTuning.Spike1Along,
            1 => TentacleSpikeTuning.Spike2Along,
            _ => TentacleSpikeTuning.Spike3Along
        };

        // Where spike 'index' sits on the spine, and the tentacle's direction there.
        Vector2 SpikeSpot(Vector2[] points, int index, out Vector2 tangent)
        {
            float along = SpikeAlong(index);
            tangent = (PointOn(points, along + 0.05f) - PointOn(points, along - 0.05f)).SafeNormalize(Vector2.UnitX);
            return PointOn(points, along) + new Vector2(-tangent.Y, tangent.X) * (SpikeSide * TentacleSpikeTuning.SpikeSidePx * Projectile.scale);
        }

        // All three spikes are on one side; they switch to the other for the down swing (by the clock, so they don't flip back while it shrinks).
        float SpikeSide => (time >= DownStart ? 1f : -1f) * Facing * Owner.gravDir;

        // ---- spikes ----

        // The base of spike 'index' on the tentacle and the way its tip points.
        Vector2 SpikeBase(Vector2[] points, int index, float grow, out Vector2 outward)
        {
            SpikeSpot(points, index, out Vector2 tangent);
            Vector2 normal = new Vector2(-tangent.Y, tangent.X) * SpikeSide;
            float lean = MathHelper.ToRadians(TentacleSpikeTuning.SpikeLeanDeg);
            outward = normal * MathF.Cos(lean) + tangent * MathF.Sin(lean);
            return PointOn(points, SpikeAlong(index)) + normal * (TentacleSpikeTuning.SpikeBasePx * Projectile.scale * grow);
        }

        // Owner only: move the spike nearest the hit into the enemy, or bounce it off if the enemy is full.
        void GiveSpike(NPC target)
        {
            if (!IsOwner || swing < 0 || spine.Length < 2 || !TentacleSpikeProjectile.CanStick(target))
                return;
            int root = TentacleSpikeProjectile.Root(target);
            if (spiked.Count >= TentacleSpikeTuning.SpikesPerSwing || spiked.Contains(root))
                return;

            Vector2 contact = Contact.EntryPoint(spine[0], spine[spine.Length - 1], target.Hitbox);
            int nearest = -1;
            float best = float.MaxValue;
            for (int i = 0; i < 3; i++)
            {
                if (!HasSpike(i))
                    continue;
                float distance = Vector2.DistanceSquared(SpikeSpot(spine, i, out _), contact);
                if (distance < best)
                {
                    best = distance;
                    nearest = i;
                }
            }
            if (nearest < 0)
                return;

            spiked.Add(root);
            Projectile.ai[1] = (int)Projectile.ai[1] | (1 << nearest);
            Projectile.netUpdate = true;

            Vector2 away = (contact - target.Center).SafeNormalize(-Vector2.UnitX * Facing);
            if (TentacleSpikeProjectile.Full(root))
                TentacleSpikeProjectile.Bounce(Projectile.GetSource_FromThis(), Projectile.owner, contact, away, root);
            else
                TentacleSpikeProjectile.Stick(Projectile.GetSource_FromThis(), Projectile.owner, target, contact, -away);
        }

        void DrawSpikes(float grow)
        {
            Texture2D art = TentacleSpikeProjectile.Art();
            Vector2 origin = new Vector2(art.Width * 0.5f, art.Height - 2);
            for (int i = 0; i < 3; i++)
            {
                if (!HasSpike(i))
                    continue;
                Vector2 position = SpikeBase(spine, i, grow, out Vector2 outward);
                Main.EntitySpriteDraw(art, position - Main.screenPosition, null, Lighting.GetColor(position.ToTileCoordinates()),
                    outward.ToRotation() + MathHelper.PiOver2, origin, TentacleSpikeTuning.SpikeScale * Projectile.scale * grow, SpriteEffects.None, 0);
            }
        }

        // A fresh trail per spike for every swing; the old ones keep fading on their own.
        void StartTrails()
        {
            if (Main.dedServ)
                return;
            foreach (SweepTrail old in trails)
                DetachedTrails.Hand(old);
            trails = new SweepTrail[3];
            for (int i = 0; i < trails.Length; i++)
                trails[i] = new SweepTrail(new TentacleSpikeTrailStyle(), IsOwner);
        }

        void LayTrails()
        {
            if (Main.dedServ || trails.Length == 0)
                return;
            int samples = Math.Max(1, TentacleSpikeTuning.TrailSamplesPerTick);
            float offset = 4f;
            // Only at full size: nothing is sampled while it grows at the start of the pair or shrinks at the end.
            float begin = Math.Max(swing == 0 ? 0 : DownStart, TentacleSpikeTuning.GrowTicks) - offset;
            for (int k = 1; k <= samples; k++)
            {
                float fraction = k / (float)samples;
                float t = MathHelper.Lerp(previousTime, time, fraction);
                if (t < begin || t >= ShrinkStart + offset)
                    continue;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BuildSpine(t, shift, ref sample);
                float half = TentacleSpikeTuning.TrailWidthPx * 0.5f;
                for (int i = 0; i < trails.Length; i++)
                {
                    if (!HasSpike(i))
                        continue;
                    Vector2 spot = SpikeSpot(sample, i, out Vector2 tangent);
                    trails[i].Add(spot + tangent * half, spot - tangent * half);
                }
            }
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return swing >= 0 ? (bool?)null : false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (swing < 0)
                return false;
            int steps = Math.Max(1, TentacleSpikeTuning.SweepHitSteps);
            for (int s = 1; s <= steps; s++)
            {
                float fraction = s / (float)steps;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BuildSpine(MathHelper.Lerp(hitFrom, hitTo, fraction), shift, ref sample);
                for (int i = 0; i < sample.Length - 1; i++)
                {
                    if ((i + 1f) / (sample.Length - 1) < TentacleSpikeTuning.HitStart)
                        continue;
                    float point = 0f;
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), sample[i], sample[i + 1],
                        TentacleSpikeTuning.HitWidth * Projectile.scale, ref point))
                        return true;
                }
            }
            return false;
        }

        public override void CutTiles()
        {
            if (swing < 0 || spine.Length < 2)
                return;
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            for (int i = 0; i < spine.Length - 1; i++)
                Utils.PlotTileLine(spine[i], spine[i + 1], TentacleSpikeTuning.HitWidth, DelegateMethods.CutTiles);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X > Owner.Center.X ? 1 : -1;
            modifiers.SourceDamage *= TentacleSpikeTuning.SwingDamageMultiplier;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            HitEffects(target);
            GiveSpike(target);
        }

        void HitEffects(NPC target)
        {
            if (Main.dedServ || spine.Length < 2)
                return;
            Vector2 contact = Contact.EntryPoint(spine[0], spine[spine.Length - 1], target.Hitbox);
            Vector2 away = (target.Center - Owner.MountedCenter).SafeNormalize(Vector2.UnitX * Facing);
            TentacleSpikeFx.Hit(contact, away, !hitSoundPlayed);
            hitSoundPlayed = true;
        }

        public override void OnKill(int timeLeft)
        {
            foreach (SweepTrail trail in trails)
                DetachedTrails.Hand(trail);
            trails = Array.Empty<SweepTrail>();
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            foreach (SweepTrail trail in trails)
                trail.Draw();

            float grow = GrowAt(previousTime);
            if (spine.Length >= 2 && grow > 0.02f)
            {
                DrawSpikes(grow); // first, so the tentacle covers their bases
                TentacleSpikeMesh.Draw(spine, spine.Length, Projectile.scale * grow, Facing * Owner.gravDir);
            }

            if (TentacleSpikeTuning.ShowHitboxDebug)
                DrawDebug();
            return false;
        }

        // ShowHitboxDebug: the spine as posed this tick. Magenta = can hit, grey = can't.
        void DrawDebug()
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color color = swing >= 0 ? Color.Magenta : Color.Gray;
            for (int i = 0; i < spine.Length - 1; i++)
            {
                Vector2 along = spine[i + 1] - spine[i];
                Main.spriteBatch.Draw(pixel, spine[i] - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, along.ToRotation(),
                    new Vector2(0f, 0.5f), new Vector2(along.Length(), 2f), SpriteEffects.None, 0f);
            }
        }
    }
}