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

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// One heavy swing of the Bat Bat: a slow wind-up with the club raised behind (the wing spreads), a hold, a fast slam, a long recovery
    /// (then, when the button was let go, a short put-away). The club is a spine: every point further from the hand copies the angle the
    /// handle had a little earlier, so the head drags and whips over. The same spine is used to draw, to hit and to lay the spine trails.
    /// From the first wind-up tick until the slam starts, a falling owner is slowed (Common/FallBrakePlayer): the club works a bit like wings.
    /// A held button chains the next swing INSIDE this same projectile (it starts over, nothing is killed and respawned, so the club is never missing).
    /// MULTIPLAYER: the owner's client decides the click, the aim, the swing, the chained swing, the slam moment, the hits and the fall brake.
    /// ai[0] = aim, ai[1] = flags (bit 0 the slam has started: set by the owner with netUpdate; the owner also spawns the gust and pushes itself there; bit 1 this swing chains
    /// from the one before; bits 2 and up which swing of the chain this is: a change tells the other machines to start over), ai[2] = the aim of the
    /// swing before; the melee speed travels in SendExtraAI. Every machine runs the same pose, spine and spine trails. No custom packets.
    /// </summary>
    public class BatBatSwingProjectile : ModProjectile, ILagSpineSource
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.BatBat;

        float Aim => Projectile.ai[0];
        float PreviousAim => Projectile.ai[2];
        bool Chained => ((int)Projectile.ai[1] & 2) != 0;
        int SwingIndex => (int)Projectile.ai[1] >> 2;
        int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        float speed = 1f;          // melee speed, captured at the spawn and synced

        // Per machine, never synced.
        int ticks;
        float time;
        float previousTime;
        float hitFrom;
        float hitTo;
        bool active;               // the slam can hit now
        bool slamAnnounced;
        bool windAnnounced;
        bool hitSoundPlayed;
        bool endDecided;
        float gustAim;             // owner only: the aim read when the slam began (the club's own pose keeps the aim of the swing's start)
        bool gustPending;          // owner only: the slam has begun and the gust has not left yet
        int swingCount;            // the SwingIndex this machine is playing; a different one arriving means the owner started the next swing
        bool armFree;              // the put-away: the arm and the item pose have been handed back to the player
        Vector2 ownerFrom;
        Vector2 ownerTo;
        Vector2[] spine = Array.Empty<Vector2>();    // as posed this tick (drawn)
        Vector2[] sample = Array.Empty<Vector2>();   // scratch for hits and trails
        SweepTrail[] trails = new SweepTrail[2];     // one per spine
        SweepTrail swingTrail;                       // the wide trail of the slam
        readonly Vector2[] lastSpot = new Vector2[2];
        readonly bool[] haveSpot = new bool[2];
        readonly RemoteHitTracker remoteHits = new RemoteHitTracker();

        // ---- the timeline ----
        static int WindEnd => BatBatTuning.WindUpTicks;
        static int HoldEnd => WindEnd + BatBatTuning.HoldTicks;
        static int SlamEnd => HoldEnd + BatBatTuning.SlamTicks;
        static int CycleEnd => SlamEnd + BatBatTuning.RecoverTicks;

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
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<BatBatSwingProjectile>(),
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
            Projectile.netUpdate = true;
            StartOver();
        }

        // Every machine: forget the swing before and begin the next one (the old trails keep fading on their own).
        void StartOver()
        {
            swingCount = SwingIndex;
            HandTrails();
            time = 0f;
            previousTime = 0f;
            active = false;
            slamAnnounced = false;
            windAnnounced = false;
            hitSoundPlayed = false;
            endDecided = false;
            gustPending = false;
            armFree = false;
            Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
        }

        public override void OnSpawn(IEntitySource source)
        {
            speed = Math.Max(0.1f, Owner.GetTotalAttackSpeed(DamageClass.Melee));
            ApplyPose(Owner);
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

        // The arm and the handle's angle (degrees, facing right) at swing time t.
        static void PoseAt(float t, out float arm, out float blade)
        {
            float cockArm = BatBatTuning.RaiseArmDeg + BatBatTuning.CockDeg;
            float cockBlade = BatBatTuning.RaiseBladeDeg + BatBatTuning.CockDeg;

            if (t < WindEnd)
            {
                float p = Smooth(Part(t, 0, BatBatTuning.WindUpTicks));
                arm = MathHelper.Lerp(BatBatTuning.RestArmDeg, BatBatTuning.RaiseArmDeg, p);
                blade = MathHelper.Lerp(BatBatTuning.RestBladeDeg, BatBatTuning.RaiseBladeDeg, p);
            }
            else if (t < HoldEnd)
            {
                float p = Smooth(Part(t, WindEnd, BatBatTuning.HoldTicks));
                arm = MathHelper.Lerp(BatBatTuning.RaiseArmDeg, cockArm, p);
                blade = MathHelper.Lerp(BatBatTuning.RaiseBladeDeg, cockBlade, p);
            }
            else if (t < SlamEnd)
            {
                float p = SwingMath.Swing(Part(t, HoldEnd, BatBatTuning.SlamTicks), BatBatTuning.SlamPeak);
                arm = MathHelper.Lerp(cockArm, BatBatTuning.SlamArmDeg, p);
                blade = MathHelper.Lerp(cockBlade, BatBatTuning.SlamBladeDeg, p);
            }
            else
            {
                float p = Smooth(Part(t, SlamEnd, BatBatTuning.RecoverTicks));
                arm = MathHelper.Lerp(BatBatTuning.SlamArmDeg, BatBatTuning.RestArmDeg, p);
                blade = MathHelper.Lerp(BatBatTuning.SlamBladeDeg, BatBatTuning.RestBladeDeg, p);
            }
        }

        // 0 = not there, 1 = full size. The first swing pops the club out of the hand; a chained one has it already; the put-away shrinks it.
        float GrowAt(float t)
        {
            if (t < CycleEnd)
            {
                if (Chained)
                    return 1f;
                float x = Part(t, 0, BatBatTuning.GrowTicks) - 1f;
                return Math.Max(0f, 1f + 2.4f * x * x * x + 1.4f * x * x);
            }
            return 1f - Smooth(Part(t, CycleEnd, BatBatTuning.PutAwayTicks));
        }

        // The bend is Common/LagSpine: each point of the spine copies the handle's angle from a moment earlier.
        float ILagSpineSource.LagTicks => BatBatTuning.LagTicks;
        float ILagSpineSource.LagPower => BatBatTuning.LagPower;
        float ILagSpineSource.MaxBendDeg => BatBatTuning.MaxBendDeg;
        float ILagSpineSource.CurlDeg => BatBatTuning.CurlDeg;

        float ILagSpineSource.DraggedAngle(float past, float along)
        {
            PoseAt(past, out _, out float dragged);
            return dragged;
        }

        Vector2 ILagSpineSource.DirectionOf(float degrees, float t) => HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(degrees, t));

        static float PitchOf(float aim) => SwingMath.PitchOf(aim, BatBatTuning.AimTiltMaxDeg);

        float Pitch(float t) => MathHelper.Lerp(PitchOf(PreviousAim), PitchOf(Aim), Smooth(Part(t, 0, BatBatTuning.WindUpTicks)));

        float WorldOf(float degrees, float t) => HeldSwordPose.ToWorld(Facing, MathHelper.ToRadians(degrees) + Pitch(t));

        static int Points => Math.Max(4, BatBatTuning.Segments) + 1;

        // Fills 'points' with the spine at swing time t, with the owner shifted to where they were then.
        void BuildSpine(float t, Vector2 shift, ref Vector2[] points)
        {
            int count = Points;
            if (points.Length != count)
                points = new Vector2[count];

            PoseAt(t, out float arm, out float handle);
            float grow = GrowAt(t);
            float scale = Projectile.scale * grow;
            float step = BatBatMesh.SpineLength * scale / (count - 1);
            Vector2 first = HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(handle, t));
            Vector2 start = HeldSwordPose.HandWorld(Owner, WorldOf(arm, t)) + shift - first * (BatBatTuning.GripOffset * scale);
            LagSpine.Build(this, t, start, step, handle, grow, ref points, count);
        }

        static bool CanHold(Player owner) => !owner.noItems && !owner.CCed && owner.HeldItem.type == ItemID.BatBat;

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
            int length = Math.Max(1, Math.Min(BatBatTuning.ArmDropTicks, BatBatTuning.PutAwayTicks));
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
            Projectile.scale = BatBatTuning.BatScale * owner.GetAdjustedItemScale(owner.HeldItem);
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
            if (time >= CycleEnd + BatBatTuning.PutAwayTicks)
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
            }
            ownerFrom = ownerTo;
            ownerTo = owner.Center;

            if (!windAnnounced)
            {
                windAnnounced = true;
                BatBatFx.PlayWindUp(owner.Center);
                StartTrails();
            }

            if (time < CycleEnd)
                ApplyPose(owner);
            else
                DropArm(owner);
            BuildSpine(time, Vector2.Zero, ref spine);
            hitFrom = previousTime;
            hitTo = time;

            // The wing brake: from the first wind-up tick until the slam starts (owner's client only; applied on the next movement update).
            if (IsOwner && time < HoldEnd)
                owner.GetModPlayer<FallBrakePlayer>().Request(BatBatTuning.FlapFallSpeed, BatBatTuning.FlapBrakePerTick);

            // The head keeps moving for LagTicks after the handle stops, so it can still hit for that long.
            active = time >= HoldEnd && time < SlamEnd + BatBatTuning.LagTicks && GrowAt(time) >= BatBatTuning.MinHitSize;
            if (active && !slamAnnounced)
            {
                slamAnnounced = true;
                hitSoundPlayed = false;
                Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
                BatBatFx.PlaySlam(owner.Center);
                if (IsOwner)
                {
                    // The slam flag, and the gust: one per swing (slamAnnounced is cleared by StartOver, so a chained swing makes its own).
                    Projectile.ai[1] = (int)Projectile.ai[1] | 1;
                    Projectile.netUpdate = true;
                    // The gust's direction is read NOW, when the blade begins to swing (not at the click or during the wind-up); it leaves later in the slam.
                    gustAim = AimAt(owner);
                    gustPending = true;
                }
            }

            // The gust leaves in the middle of the swing: GustSpawnDelayTicks of swing time after the slam began (so it scales with melee speed like the swing does).
            if (IsOwner && gustPending && time >= Math.Min(HoldEnd + BatBatTuning.GustSpawnDelayTicks, CycleEnd - 1))
            {
                gustPending = false;
                FireGust(owner);
            }

            if (time < CycleEnd && time != previousTime)
                LayTrails();
            if (active && !IsOwner)
                remoteHits.Update(Projectile, SwingIndex + 1, HitEffects);

            swingTrail?.Tick();
            foreach (SweepTrail trail in trails)
                trail?.Tick();
            previousTime = time;
            time += speed;
            ticks++;
        }

        // ---- the gust ----

        // Owner only, once per swing, in the middle of the slam. The gust is a normal projectile, so tModLoader syncs it to everyone else: the aim travels in
        // the spawn velocity. It carries no damage and no knockback; it pushes enemies itself (BatBatGustNet). The aim was read when the slam began
        // and is stored mirrored in flipped gravity, so undo that for the world.
        void FireGust(Player owner)
        {
            Vector2 direction = (owner.gravDir == -1f ? -gustAim : gustAim).ToRotationVector2();
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter + direction * BatBatTuning.GustSpawnDistancePx,
                direction * BatBatTuning.GustSpeedPx, ModContent.ProjectileType<BatBatGustProjectile>(), 0, 0f, Projectile.owner);
            PushOwner(owner, direction);
        }

        // Owner's client: the recoil. The push is added to the player's velocity opposite the aim (so a downward swing lifts and an upward one
        // drives down), weaker on the ground; the result is capped at PlayerPushMaxSpeed, but a player already faster than that is not slowed.
        // Vanilla's player sync carries the new velocity to everyone else. Mounts, grapples and pulleys are left alone (like the fall brake).
        static void PushOwner(Player owner, Vector2 direction)
        {
            if (BatBatTuning.PlayerPushSpeed <= 0f || owner.dead || owner.mount.Active || owner.grappling[0] >= 0 || owner.pulley)
                return;
            float strength = BatBatTuning.PlayerPushSpeed * (owner.velocity.Y == 0f ? BatBatTuning.PlayerPushGroundFactor : 1f);
            Vector2 before = owner.velocity;
            Vector2 after = before - direction * strength;
            float length = after.Length();
            float limit = Math.Max(BatBatTuning.PlayerPushMaxSpeed, before.Length());
            if (length > limit)
                after *= limit / length;
            owner.velocity = after;
        }

        // ---- the spines and their trails ----

        static float SpineAlong(int index) => index == 0 ? BatBatTuning.Spine1Along : BatBatTuning.Spine2Along;

        static float SpineAcross(int index) => index == 0 ? BatBatTuning.Spine1AcrossPx : BatBatTuning.Spine2AcrossPx;

        // Where spine 'index' sits on the club, and the club's direction there.
        Vector2 SpineSpot(Vector2[] points, int index, float grow, out Vector2 tangent)
        {
            float along = SpineAlong(index);
            tangent = (LagSpine.PointOn(points, along + 0.05f) - LagSpine.PointOn(points, along - 0.05f)).SafeNormalize(Vector2.UnitX);
            Vector2 normal = new Vector2(-tangent.Y, tangent.X) * (Facing * Owner.gravDir);
            return LagSpine.PointOn(points, along) + normal * (SpineAcross(index) * Projectile.scale * grow);
        }

        // The straight club at swing time t (no bend): where its base is and which way it points. The trails follow this instead of the bent
        // sprite, so they run on a clean circle around the hand and are not irregular where the club bends.
        void StraightClub(float t, Vector2 shift, out Vector2 basePoint, out Vector2 direction, out float scale)
        {
            PoseAt(t, out float arm, out float handle);
            scale = Projectile.scale * GrowAt(t);
            direction = HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(handle, t));
            basePoint = HeldSwordPose.HandWorld(Owner, WorldOf(arm, t)) + shift - direction * (BatBatTuning.GripOffset * scale);
        }

        // A fresh set of trails (one wide swing trail, one per spine) for every swing; the old ones keep fading on their own.
        void StartTrails()
        {
            if (Main.dedServ)
                return;
            HandTrails();
            swingTrail = new SweepTrail(new BatBatSwingTrailStyle(), IsOwner);
            for (int i = 0; i < trails.Length; i++)
                trails[i] = new SweepTrail(new BatBatSpineTrailStyle(), IsOwner);
            Array.Clear(haveSpot, 0, haveSpot.Length);
        }

        void HandTrails()
        {
            if (swingTrail != null && !swingTrail.IsEmpty)
                DetachedTrails.Hand(swingTrail);
            swingTrail = null;
            for (int i = 0; i < trails.Length; i++)
            {
                if (trails[i] != null && !trails[i].IsEmpty)
                    DetachedTrails.Hand(trails[i]);
                trails[i] = null;
            }
        }

        // The wide swing trail is a fan between two points of the straight club, laid during the slam. A spine trail is a short piece along the club at the
        // spine's place on the straight club, laid only while that place moves faster than SpineTrailMinSpeed (and, unless SpineTrailsInWindUp, only from the
        // slam on); when it slows down the trail is handed over to fade and a new one starts later, so a trail never bridges a gap with a long streak.
        void LayTrails()
        {
            if (Main.dedServ || trails[0] == null || swingTrail == null)
                return;
            int samples = Math.Max(1, BatBatTuning.SpineTrailSamplesPerTick);
            float lag = Math.Max(0f, BatBatTuning.SpineTrailLagTicks) * speed;
            float swingLag = Math.Max(0f, BatBatTuning.SwingTrailLagTicks) * speed;
            for (int k = 1; k <= samples; k++)
            {
                float fraction = k / (float)samples;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;

                float ts = MathHelper.Lerp(previousTime, time, fraction) - swingLag;
                if (ts >= HoldEnd && ts <= SlamEnd)
                {
                    StraightClub(ts, shift, out Vector2 swingBase, out Vector2 swingDirection, out float swingScale);
                    swingTrail.AddBlade(swingBase, swingDirection, BatBatTuning.SwingTrailOuterPx * swingScale, 1f, BatBatTuning.SwingTrailInner, 1f, fraction);
                }

                float t = MathHelper.Lerp(previousTime, time, fraction) - lag;
                if (t < 0f)
                    continue;
                StraightClub(t, shift, out Vector2 basePoint, out Vector2 direction, out float scale);
                Vector2 normal = new Vector2(-direction.Y, direction.X) * (Facing * Owner.gravDir);
                bool allowed = t >= HoldEnd || BatBatTuning.SpineTrailsInWindUp;
                for (int i = 0; i < trails.Length; i++)
                {
                    Vector2 spot = basePoint + direction * (BatBatMesh.SpineLength * scale * SpineAlong(i)) + normal * (SpineAcross(i) * scale);
                    bool moving = allowed && haveSpot[i] && Vector2.Distance(spot, lastSpot[i]) * samples >= BatBatTuning.SpineTrailMinSpeed;
                    lastSpot[i] = spot;
                    haveSpot[i] = true;
                    if (!moving)
                    {
                        if (!trails[i].IsEmpty)
                        {
                            DetachedTrails.Hand(trails[i]);
                            trails[i] = new SweepTrail(new BatBatSpineTrailStyle(), IsOwner);
                        }
                        continue;
                    }
                    trails[i].Add(spot + direction * (BatBatTuning.SpineTrailOuterPx * scale), spot - direction * (BatBatTuning.SpineTrailInnerPx * scale));
                }
            }
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return active ? (bool?)null : false;
        }

        // The hit part of one spine segment: HitStart to HitLengthScale along the whole club (a scale above 1 reaches past the tip).
        static bool HitPiece(Vector2[] points, int i, out Vector2 from, out Vector2 to)
        {
            int segments = points.Length - 1;
            float a = i / (float)segments;
            float b = (i + 1f) / segments;
            from = to = default;
            if (b <= BatBatTuning.HitStart || a >= BatBatTuning.HitLengthScale)
                return false;
            float lo = Math.Max(a, BatBatTuning.HitStart);
            float hi = Math.Min(b, BatBatTuning.HitLengthScale);
            from = LagSpine.PointOn(points, lo);
            to = LagSpine.PointOn(points, hi);
            // Past the tip: carry the last segment's direction on.
            if (i == segments - 1 && BatBatTuning.HitLengthScale > 1f)
            {
                Vector2 last = points[segments] - points[segments - 1];
                to = points[segments] + last * (segments * (BatBatTuning.HitLengthScale - 1f));
            }
            return true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!active)
                return false;
            int steps = Math.Max(1, BatBatTuning.SweepHitSteps);
            for (int s = 1; s <= steps; s++)
            {
                float fraction = s / (float)steps;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BuildSpine(MathHelper.Lerp(hitFrom, hitTo, fraction), shift, ref sample);
                for (int i = 0; i < sample.Length - 1; i++)
                {
                    if (!HitPiece(sample, i, out Vector2 from, out Vector2 to))
                        continue;
                    float point = 0f;
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), from, to,
                        BatBatTuning.HitWidth * Projectile.scale, ref point))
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
                Utils.PlotTileLine(spine[i], spine[i + 1], BatBatTuning.HitWidth, DelegateMethods.CutTiles);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X > Owner.Center.X ? 1 : -1;
            modifiers.SourceDamage *= BatBatTuning.SwingDamageMultiplier;
            modifiers.Knockback *= BatBatTuning.SwingKnockbackMultiplier;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            HitEffects(target);
            // Vanilla's Bat Bat heal (it lives in the vanilla melee hit code, which noMelee skips): the owner's client gets life back per enemy hit.
            if (IsOwner && BatBatTuning.HealPerHit > 0 && !target.immortal && !target.friendly)
            {
                int heal = Math.Min(BatBatTuning.HealPerHit, Owner.statLifeMax2 - Owner.statLife);
                if (heal > 0)
                {
                    Owner.statLife += heal;
                    Owner.HealEffect(heal);
                }
            }
        }

        // Runs on the owner (OnHitNPC) and on every other machine (RemoteHitTracker): the effects.
        void HitEffects(NPC target)
        {
            if (Main.dedServ || spine.Length < 2)
                return;
            Vector2 contact = Contact.EntryPoint(spine[0], spine[spine.Length - 1], target.Hitbox);
            Vector2 away = (target.Center - Owner.MountedCenter).SafeNormalize(Vector2.UnitX * Facing);
            BatBatFx.Hit(contact, away, !hitSoundPlayed);
            hitSoundPlayed = true;
        }

        public override void OnKill(int timeLeft)
        {
            HandTrails();
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            swingTrail?.Draw();
            foreach (SweepTrail trail in trails)
                trail?.Draw();

            float grow = GrowAt(previousTime);
            if (spine.Length >= 2 && grow > 0.02f)
                BatBatMesh.Draw(spine, spine.Length, Projectile.scale * grow, Facing * Owner.gravDir);

            if (BatBatTuning.ShowHitboxDebug)
                DrawDebug();
            if (BatBatTuning.ShowSpineDebug)
                DrawSpineMarkers(grow);
            return false;
        }

        // ShowHitboxDebug: the hit part of the spine as posed this tick. Magenta = can hit, grey = can't.
        void DrawDebug()
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color color = active ? Color.Magenta : Color.Gray;
            for (int i = 0; i < spine.Length - 1; i++)
            {
                if (!HitPiece(spine, i, out Vector2 from, out Vector2 to))
                    continue;
                Vector2 along = to - from;
                Main.spriteBatch.Draw(pixel, from - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, along.ToRotation(),
                    new Vector2(0f, 0.5f), new Vector2(along.Length(), 2f), SpriteEffects.None, 0f);
            }
        }

        // ShowSpineDebug: a small square on each spine place, so it can be lined up with the sprite.
        void DrawSpineMarkers(float grow)
        {
            if (spine.Length < 2)
                return;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            for (int i = 0; i < 2; i++)
            {
                Vector2 spot = SpineSpot(spine, i, grow, out _);
                Main.spriteBatch.Draw(pixel, spot - Main.screenPosition, new Rectangle(0, 0, 1, 1), i == 0 ? Color.Yellow : Color.Cyan, 0f,
                    new Vector2(0.5f, 0.5f), new Vector2(5f, 5f), SpriteEffects.None, 0f);
            }
        }
    }
}