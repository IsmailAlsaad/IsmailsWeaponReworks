using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Chain;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    /// <summary>
    /// The attack (patch K2). Idle - Windup (arm lift and back spin) - Flight - Fall - Reel - Idle.
    /// MULTIPLAYER: the owner's client decides the click, the aim and every state change. Synced: ai[0] state, ai[1] aim (the player's own
    /// frame), ai[2] windup ticks, the head (Center and velocity), the attack serial and whether the fall comes from a hit. Every machine
    /// plays the spin, the arm, the chain and the wave itself, and moves the head with the same physics between syncs.
    /// Angles named "local": 0 = the way the player faces, positive = toward the player's feet.
    /// </summary>
    public partial class ChainKnifeProjectile
    {
        public enum Phase { Idle, Windup, Flight, Fall, Reel }

        Phase State => (Phase)(int)Projectile.ai[0];

        byte attackSerial;         // synced
        bool hitFall;              // synced: the fall follows a hit

        Phase seenState;           // the state this machine has entered
        byte seenSerial;
        int stateAge;
        int facing = 1;
        float arm = float.NaN;     // local angle of the arm

        float spinStart, spinTotal, spinStartSpeed, spinRadiusStart, armStart;
        int spinHalfTurns;
        float idleAngle, idleSpin; // the idle head's swing around the hand (world angle), so the spin keeps its momentum
        bool behindBody;

        int fallTicks;             // owner only
        float reelSpeed;
        bool jerked;
        Vector2 prevHead;
        int waveAge = -1;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(attackSerial);
            writer.Write(hitFall);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            attackSerial = reader.ReadByte();
            hitFall = reader.ReadBoolean();
        }

        static float GravDir(Player owner) => owner.gravDir >= 0f ? 1f : -1f;

        Vector2 LocalDirection(Player owner, float local) =>
            new Vector2(facing * (float)Math.Cos(local), GravDir(owner) * (float)Math.Sin(local));

        float LocalAngle(Player owner, Vector2 v) => (float)Math.Atan2(v.Y * GravDir(owner), v.X * facing);

        float SpeedScale => ChainKnifeTuning.WindupTicks / (float)Math.Max(1f, Projectile.ai[2]);

        static float Smooth(float t) => t * t * (3f - 2f * t);

        // Owner only.
        void Go(Phase next)
        {
            Projectile.ai[0] = (float)next;
            Projectile.netUpdate = true;
        }

        // Owner only: the click.
        void Control(Player owner)
        {
            if (State != Phase.Idle || seenState != Phase.Idle || presence < 1f || chain == null || !chain.Ready)
                return;
            if (!owner.controlUseItem || owner.mouseInterface)
                return;

            Item item = owner.HeldItem;
            Projectile.damage = owner.GetWeaponDamage(item);
            Projectile.knockBack = owner.GetWeaponKnockback(item, item.knockBack);
            Projectile.CritChance = owner.GetWeaponCrit(item);

            float speed = Math.Max(0.1f, owner.GetTotalAttackSpeed(DamageClass.Melee));
            Projectile.ai[1] = HeldAim.Capture(owner);
            Projectile.ai[2] = Math.Max(8, (int)Math.Round(ChainKnifeTuning.WindupTicks / speed));
            attackSerial++;
            Go(Phase.Windup);
        }

        // Every machine, once per state change.
        void Enter(Player owner)
        {
            Phase previous = seenState;
            seenState = State;
            seenSerial = attackSerial;
            stateAge = 0;

            switch (seenState)
            {
                case Phase.Windup:
                    int before = facing;
                    facing = HeldAim.Facing(Projectile.ai[1]);
                    owner.ChangeDir(facing);
                    behindBody = false;
                    spinHalfTurns = 0;
                    if (float.IsNaN(arm))
                        arm = MathHelper.ToRadians(ChainKnifeTuning.IdleArmDeg);
                    armStart = MathHelper.WrapAngle(arm);

                    Vector2 startHand = HeldSwordPose.HandWorld(owner, HeldSwordPose.ToWorld(facing, arm));
                    Vector2 rel = chain != null && chain.Ready ? chain.Head - startHand : new Vector2(0f, ChainKnifeTuning.IdleChainPx * GravDir(owner));
                    spinStart = LocalAngle(owner, rel);
                    spinRadiusStart = rel.Length();
                    spinStartSpeed = MathHelper.Clamp(idleSpin * facing * GravDir(owner), -ChainKnifeTuning.SpinCarryMax, ChainKnifeTuning.SpinCarryMax);
                    if (before != facing)
                        idleSpin = -idleSpin;

                    float aimLocal = LocalAngle(owner, HeldAim.ToWorldDirection(owner, Projectile.ai[1]));
                    float release = aimLocal + MathHelper.PiOver2;   // where the circle's tangent points along the aim
                    float minimum = MathHelper.ToRadians(ChainKnifeTuning.SpinMinDeg);
                    float extra = (spinStart - release - minimum) % MathHelper.TwoPi;
                    if (extra < 0f)
                        extra += MathHelper.TwoPi;
                    spinTotal = -(minimum + extra);
                    ChainKnifeFx.Windup(owner.MountedCenter);
                    break;

                case Phase.Flight:
                    behindBody = false;
                    jerked = false;
                    waveAge = 0;
                    prevHead = Projectile.Center;
                    SegmentHit.ClearLocalImmunity(Projectile);
                    ChainKnifeFx.Throw(Projectile.Center, Projectile.velocity);
                    break;

                case Phase.Fall:
                    behindBody = false;
                    if (hitFall)
                        ChainKnifeFx.Hit(Projectile.Center, Projectile.velocity);
                    break;

                case Phase.Reel:
                    behindBody = false;
                    reelSpeed = ChainKnifeTuning.ReelStartSpeed;
                    ChainKnifeFx.Reel(Projectile.Center);
                    break;

                case Phase.Idle:
                    behindBody = false;
                    if (previous != Phase.Idle)
                    {
                        chain?.SetHeadVelocity(Projectile.velocity * ChainKnifeTuning.ReelCarry / Math.Max(1, ChainKnifeTuning.Substeps));
                        ChainKnifeFx.Catch(Projectile.Center);
                    }
                    Projectile.velocity = Vector2.Zero;
                    break;
            }
        }

        // Facing, arm and hand. In the windup this also returns the spin angle of the head.
        float Pose(Player owner)
        {
            float idleArm = MathHelper.ToRadians(ChainKnifeTuning.IdleArmDeg);
            if (float.IsNaN(arm))
                arm = idleArm;
            float spin = 0f;

            if (seenState == Phase.Windup)
            {
                owner.ChangeDir(facing);
                float ticks = Math.Max(1f, Projectile.ai[2]);
                float t = Math.Min(1f, stateAge / ticks);

                // Hermite: leaves with the idle swing's speed, arrives fast.
                float t2 = t * t, t3 = t2 * t;
                float startSlope = spinStartSpeed * ticks;
                float endSlope = spinTotal * ChainKnifeTuning.SpinEndSpeed;
                spin = spinStart + (t3 - 2f * t2 + t) * startSlope + (-2f * t3 + 3f * t2) * spinTotal + (t3 - t2) * endSlope;

                float lift = MathHelper.Clamp(ChainKnifeTuning.ArmLiftPart, 0.05f, 0.9f);
                float swing = MathHelper.Clamp(ChainKnifeTuning.ArmSwingStart, lift + 0.05f, 0.98f);
                float raised = MathHelper.ToRadians(ChainKnifeTuning.WindupArmDeg);
                if (t < lift)
                    arm = MathHelper.Lerp(armStart, raised, Smooth(t / lift));
                else if (t < swing)
                {
                    float ramp = (float)Math.Sin(MathHelper.Pi * (t - lift) / (swing - lift));
                    arm = raised + MathHelper.ToRadians(ChainKnifeTuning.ArmWobbleDeg) * ramp * (float)Math.Sin(spin);
                }
                else
                {
                    float u = (t - swing) / (1f - swing);
                    float aimLocal = LocalAngle(owner, HeldAim.ToWorldDirection(owner, Projectile.ai[1]));
                    arm = MathHelper.Lerp(raised, aimLocal, u * u);
                }
            }
            else
            {
                float target = idleArm;
                if (seenState == Phase.Idle)
                    facing = owner.direction >= 0 ? 1 : -1;
                else
                {
                    Vector2 toHead = Projectile.Center - owner.MountedCenter;
                    if (seenState != Phase.Flight && Math.Abs(toHead.X) > 16f)
                        facing = toHead.X > 0f ? 1 : -1;
                    owner.ChangeDir(facing);
                    target = LocalAngle(owner, toHead);
                }
                arm += MathHelper.WrapAngle(target - arm) * ChainKnifeTuning.ArmFollow;
            }

            float armWorld = HeldSwordPose.ToWorld(facing, arm);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armWorld - MathHelper.PiOver2);
            hand = HeldSwordPose.HandWorld(owner, armWorld);
            owner.heldProj = Projectile.whoAmI;
            Projectile.spriteDirection = facing;
            return spin;
        }

        // Moves the driven head for this tick.
        void TickHead(Player owner, float spin)
        {
            bool isOwner = Projectile.owner == Main.myPlayer;
            float gravDir = GravDir(owner);
            float reach = ChainKnifeTuning.ReachPx;

            // The player teleported away from the head.
            if (isOwner && seenState != Phase.Idle && Vector2.Distance(hand, Projectile.Center) > reach * 2f)
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.Center = hand;
                Go(Phase.Idle);
                return;
            }

            if (seenState == Phase.Windup)
            {
                float t = Math.Min(1f, stateAge / Math.Max(1f, Projectile.ai[2]));
                float radius = MathHelper.Lerp(spinRadiusStart, ChainKnifeTuning.SpinRadiusPx, Smooth(Math.Min(1f, t / 0.35f)));
                Vector2 before = Projectile.Center;
                Vector2 wanted = hand + LocalDirection(owner, spin) * radius - owner.MountedCenter;
                Vector2 allowed = VerletChain.Move(owner.MountedCenter, wanted, ChainKnifeTuning.HeadBoxPx, out bool hitX, out bool hitY);
                Projectile.Center = owner.MountedCenter + allowed;
                Projectile.velocity = Projectile.Center - before;
                if ((hitX || hitY) && stateAge % 3 == 0)
                    ChainKnifeFx.Scrape(Projectile.Center, Projectile.velocity, new Vector2(0f, gravDir), 3);

                if (Math.Cos(spin) < -0.3)
                    behindBody = true;
                int half = (int)(Math.Abs(spin - spinStart) / MathHelper.Pi);
                if (half > spinHalfTurns)
                {
                    spinHalfTurns = half;
                    ChainKnifeFx.SpinWhoosh(Projectile.Center, t);
                }
                ChainKnifeFx.SpinStreak(Projectile.Center, Projectile.velocity, t);

                if (isOwner && t >= 1f && State == Phase.Windup)
                    Release(owner);
            }
            else if (seenState == Phase.Flight)
            {
                prevHead = Projectile.Center;
                Vector2 velocity = Projectile.velocity;
                velocity.Y += ChainKnifeTuning.ThrowGravity * gravDir;
                bool blocked = MoveHead(ref velocity, ChainKnifeTuning.TileBounce);

                Vector2 offset = Projectile.Center - hand;
                bool full = offset.Length() > reach;
                if (full)
                    Tether(ref velocity, offset, reach, ChainKnifeTuning.JerkKeep);
                Projectile.velocity = velocity;
                ChainKnifeFx.Flight(prevHead, Projectile.Center);

                if ((full || blocked) && !jerked)
                {
                    jerked = true;
                    if (blocked)
                        ChainKnifeFx.Clink(Projectile.Center, 10f);
                    else
                        ChainKnifeFx.Jerk(Projectile.Center);
                }
                if (isOwner && State == Phase.Flight && (full || blocked || stateAge >= ChainKnifeTuning.MaxFlightTicks))
                {
                    hitFall = false;
                    fallTicks = ChainKnifeTuning.FallTicks;
                    Go(Phase.Fall);
                }
            }
            else if (seenState == Phase.Fall)
            {
                Vector2 velocity = Projectile.velocity * ChainKnifeTuning.FallDrag;
                velocity.Y += ChainKnifeTuning.ThrowGravity * gravDir;
                float speed = velocity.Length();
                if (MoveHead(ref velocity, ChainKnifeTuning.TileBounce) && speed > ChainKnifeTuning.ClinkSpeed)
                    ChainKnifeFx.Clink(Projectile.Center, speed);
                Vector2 offset = Projectile.Center - hand;
                if (offset.Length() > reach)
                    Tether(ref velocity, offset, reach, 1f);
                Projectile.velocity = velocity;

                if (isOwner && State == Phase.Fall && stateAge >= fallTicks)
                    Go(Phase.Reel);
            }
            else if (seenState == Phase.Reel)
            {
                reelSpeed = Math.Min(ChainKnifeTuning.ReelMaxSpeed, reelSpeed + ChainKnifeTuning.ReelAccel);
                Vector2 toHand = hand - Projectile.Center;
                float distance = toHand.Length();
                float step = Math.Min(reelSpeed * SpeedScale, Math.Max(0f, distance - ChainKnifeTuning.IdleChainPx * 0.8f));
                Vector2 velocity = distance > 0.001f ? toHand * (step / distance) : Vector2.Zero;
                Projectile.Center += velocity;   // reeled through blocks, so it can never get stuck
                Projectile.velocity = velocity;

                if (isOwner && State == Phase.Reel && distance - step <= ChainKnifeTuning.IdleChainPx + 2f)
                    Go(Phase.Idle);
            }
        }

        // Owner only: the throw leaves from the top of the spin.
        void Release(Player owner)
        {
            // If a block is between the body and the release point, the head stops at the block.
            Vector2 from = owner.MountedCenter;
            Vector2 wanted = Projectile.Center - from;
            Vector2 allowed = VerletChain.Move(from, wanted, ChainKnifeTuning.HeadBoxPx, out bool blockedX, out bool blockedY);
            Projectile.Center = from + allowed;

            Vector2 target = from + HeldAim.ToWorldDirection(owner, Projectile.ai[1]) * ChainKnifeTuning.ReachPx;
            Vector2 direction = (target - Projectile.Center).SafeNormalize(Vector2.UnitX * facing);
            float speed = ChainKnifeTuning.ThrowSpeed * (float)Math.Sqrt(SpeedScale);
            Projectile.velocity = direction * speed;
            // the head leaves low, so it is lobbed by the drop it will have on the way
            float flightTicks = Vector2.Distance(target, Projectile.Center) / Math.Max(1f, speed);
            Projectile.velocity.Y -= ChainKnifeTuning.ThrowGravity * GravDir(owner) * flightTicks * 0.5f * ChainKnifeTuning.AimLift;

            if (blockedX || blockedY)
            {
                Projectile.velocity = Vector2.Zero;
                hitFall = false;
                fallTicks = ChainKnifeTuning.FallTicks;
                ChainKnifeFx.Clink(Projectile.Center, 8f);
                Go(Phase.Fall);
            }
            else
                Go(Phase.Flight);
        }

        bool MoveHead(ref Vector2 velocity, float bounce)
        {
            Vector2 allowed = VerletChain.Move(Projectile.Center, velocity, ChainKnifeTuning.HeadBoxPx, out bool blockedX, out bool blockedY);
            Projectile.Center += allowed;
            if (!blockedX && !blockedY)
                return false;
            velocity.X *= blockedX ? -bounce : bounce;
            velocity.Y *= blockedY ? -bounce : bounce;
            return true;
        }

        // The chain is at full length: the head stays on the circle and loses the outward speed.
        void Tether(ref Vector2 velocity, Vector2 offset, float reach, float keep)
        {
            Vector2 outward = offset.SafeNormalize(Vector2.UnitX);
            Projectile.Center = hand + outward * reach;
            float radial = Vector2.Dot(velocity, outward);
            if (radial > 0f)
                velocity -= outward * radial;
            velocity *= keep;
        }

        // ---- hits ----
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return SegmentHit.Overlaps(targetHitbox, prevHead, Projectile.Center, ChainKnifeTuning.HitThicknessPx);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X >= Main.player[Projectile.owner].MountedCenter.X ? 1 : -1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => AfterHit();

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => AfterHit();

        // Owner only: the first enemy stops the throw.
        void AfterHit()
        {
            if (Projectile.owner != Main.myPlayer || State != Phase.Flight)
                return;
            Projectile.velocity = Projectile.velocity * -ChainKnifeTuning.HitBounce - Vector2.UnitY * GravDir(Main.player[Projectile.owner]) * 2f;
            hitFall = true;
            fallTicks = ChainKnifeTuning.HitHangTicks;
            Go(Phase.Fall);
        }

        // ---- the chain's wave (drawn only) ----
        // Sideways offset at 'along' px from the hand, on a chain 'total' px long.
        float Wave(float along, float total)
        {
            if (waveAge < 0)
                return 0f;
            float fromCenter = along - waveAge * ChainKnifeTuning.WaveSpeed;
            float width = Math.Max(1f, ChainKnifeTuning.WaveWidthPx);
            float envelope = (float)Math.Exp(-(fromCenter * fromCenter) / (width * width));
            float fade = 1f - waveAge / (float)Math.Max(1, ChainKnifeTuning.WaveLifeTicks);
            float ends = Math.Min(1f, along / 14f) * Math.Min(1f, (total - along) / 14f);
            return ChainKnifeTuning.WaveAmplitudePx * envelope * fade * Math.Max(0f, ends)
                * (float)Math.Sin(fromCenter * MathHelper.TwoPi / Math.Max(1f, ChainKnifeTuning.WaveLengthPx));
        }
    }
}