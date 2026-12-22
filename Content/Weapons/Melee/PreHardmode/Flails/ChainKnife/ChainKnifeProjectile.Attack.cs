using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Chain;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    /// <summary>
    /// The attack (patches K2 to K4b). Idle - Windup (arm lift and back spin) - Flight - Fall - Reel - Idle.
    /// A head that hits an enemy or a solid tile latches (Flight - Latch - Fall): the arm rears back, a loop runs down the chain and the
    /// snap rips the head out. The snap damages the enemy, or (tile) pulls the player toward the point with one impulse (owner's client).
    /// MULTIPLAYER: the owner's client decides the click, the aim and every state change. Synced: ai[0] state, ai[1] aim (the player's own
    /// frame), ai[2] windup ticks, the head (Center and velocity), the attack serial and whether the fall comes from a hit. Every machine
    /// plays the spin, the arm, the chain and the wave itself, and moves the head with the same physics between syncs.
    /// Angles named "local": 0 = the way the player faces, positive = toward the player's feet.
    /// </summary>
    public partial class ChainKnifeProjectile
    {
        public enum Phase { Idle, Windup, Flight, Fall, Reel, Latch }

        Phase State => (Phase)(int)Projectile.ai[0];

        byte attackSerial;         // synced
        bool hitFall;              // synced: the fall follows a hit
        bool tileSnap;             // synced: the latch is in a solid tile, not in an enemy
        bool yanked;               // synced: the tile snap that just happened pulled the player
        bool latchedTile;          // per machine: the latch this machine entered was in a tile
        short latchNpc;            // synced: the enemy the head is in
        Vector2 latchOffset;       // synced: where, from the enemy's center
        int latchType;             // owner only
        int whipTicks;             // ticks the whip wave needs to reach the head (0 = not whipping yet)
        float whipSpeed;
        bool whipWave;             // the running wave is the whip's big loop
        bool snapTick;             // owner only: the latched enemy is hit this tick
        int hookStreak;            // ticks of dust left behind the pulled player
        float stickAngle;          // synced: the world direction the head is stuck in
        float aimLast, aimMoved, aimShift;   // the cursor's turning during the windup, which the spin follows
        Vector2 pullPoint, pullLast;         // owner only: the downward pull
        float pullSpeed;
        int pullTicks, pullStill;

        bool Stuck => State == Phase.Latch;
        int LatchPause => Math.Max(2, (int)Math.Round(ChainKnifeTuning.LatchPauseTicks / Math.Max(0.1f, SpeedScale)));
        int WaveLife => whipWave ? whipTicks + 4 : ChainKnifeTuning.WaveLifeTicks;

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
            writer.Write(tileSnap);
            writer.Write(yanked);
            writer.Write(stickAngle);
            writer.Write(latchNpc);
            writer.Write(latchOffset.X);
            writer.Write(latchOffset.Y);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            attackSerial = reader.ReadByte();
            hitFall = reader.ReadBoolean();
            tileSnap = reader.ReadBoolean();
            yanked = reader.ReadBoolean();
            stickAngle = reader.ReadSingle();
            latchNpc = reader.ReadInt16();
            latchOffset = new Vector2(reader.ReadSingle(), reader.ReadSingle());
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
                    aimLast = aimLocal;
                    aimMoved = 0f;
                    aimShift = 0f;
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
                    facing = HeldAim.Facing(Projectile.ai[1]);   // the aim may have crossed to the other side in the windup
                    owner.ChangeDir(facing);
                    jerked = false;
                    whipWave = false;
                    waveAge = 0;
                    prevHead = Projectile.Center;
                    SegmentHit.ClearLocalImmunity(Projectile);
                    ChainKnifeFx.Throw(Projectile.Center, Projectile.velocity);
                    break;

                case Phase.Latch:
                    behindBody = false;
                    whipTicks = 0;
                    waveAge = -1;
                    latchedTile = tileSnap;
                    ChainKnifeFx.Hit(Projectile.Center, -stickAngle.ToRotationVector2());
                    if (latchedTile)
                        ChainKnifeFx.TileSnap(Projectile.Center);
                    else
                        ChainKnifeFx.Latch(Projectile.Center);
                    break;

                case Phase.Fall:
                    behindBody = false;
                    if (previous == Phase.Latch)
                    {
                        ChainKnifeFx.SnapOut(Projectile.Center, hand - Projectile.Center);
                        whipWave = false;
                        waveAge = 0;   // the chain shudders after the crack
                        if (latchedTile)
                        {
                            ChainKnifeFx.Unstick(Projectile.Center, stickAngle.ToRotationVector2());
                            if (yanked)
                            {
                                hookStreak = ChainKnifeTuning.HookStreakTicks;
                                ChainKnifeFx.Pull(owner.Center);
                            }
                        }
                    }
                    if (hitFall)
                        ChainKnifeFx.Hit(Projectile.Center, Projectile.velocity);
                    break;

                case Phase.Reel:
                    behindBody = false;
                    reelSpeed = ChainKnifeTuning.ReelStartSpeed;
                    ChainKnifeFx.Reel(Projectile.Center);
                    if (tileSnap)
                        ChainKnifeFx.Unstick(Projectile.Center, stickAngle.ToRotationVector2());
                    break;

                case Phase.Idle:
                    behindBody = false;
                    if (previous != Phase.Idle)
                    {
                        chain?.SetHeadVelocity(Projectile.velocity * ChainKnifeTuning.ReelCarry);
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
                float aimNow = LocalAngle(owner, HeldAim.ToWorldDirection(owner, Projectile.ai[1]));
                aimMoved += MathHelper.WrapAngle(aimNow - aimLast);
                aimLast = aimNow;
                aimShift += (aimMoved - aimShift) * ChainKnifeTuning.SpinAimFollow;
                float total = spinTotal + aimShift;

                float startSlope = spinStartSpeed * ticks;
                float endSlope = total * ChainKnifeTuning.SpinEndSpeed;
                spin = spinStart + (t3 - 2f * t2 + t) * startSlope + (-2f * t3 + 3f * t2) * total + (t3 - t2) * endSlope;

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
                    if (Math.Cos(aimLocal) < 0.0)
                        aimLocal = MathHelper.WrapAngle(MathHelper.Pi - aimLocal);   // swing as if in front: the turn at the throw mirrors it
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
                float follow = ChainKnifeTuning.ArmFollow;
                if (seenState == Phase.Latch)
                {
                    // rear back (negative = up), then crack through
                    float back = MathHelper.ToRadians(ChainKnifeTuning.WhipArmBackDeg);
                    if (stateAge < LatchPause)
                        target -= back * Smooth(stateAge / (float)LatchPause);
                    else
                        target += MathHelper.ToRadians(ChainKnifeTuning.WhipArmThroughDeg);
                    follow = 0.6f;
                }
                arm += MathHelper.WrapAngle(target - arm) * follow;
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

            snapTick = false;
            if (isOwner)
                TickPull(owner);

            if (hookStreak > 0)
            {
                hookStreak--;
                ChainKnifeFx.PullStreak(owner.Center, owner.velocity);
            }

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

                if (isOwner && State == Phase.Windup)
                {
                    Projectile.ai[1] = HeldAim.Capture(owner);   // the aim is the cursor at the moment of the throw
                    if (t >= 1f)
                        Release(owner);
                }
            }
            else if (seenState == Phase.Flight)
            {
                prevHead = Projectile.Center;
                Vector2 velocity = Projectile.velocity;
                velocity.Y += ChainKnifeTuning.ThrowGravity * gravDir;
                Vector2 incoming = velocity;
                bool blocked = MoveHead(ref velocity, ChainKnifeTuning.TileBounce);

                Vector2 offset = Projectile.Center - hand;
                bool full = offset.Length() > reach;
                if (full && !blocked)   // a tile hit keeps the head on the tile: that is the hook point
                    Tether(ref velocity, offset, reach, ChainKnifeTuning.JerkKeep);
                Projectile.velocity = velocity;
                ChainKnifeFx.Flight(prevHead, Projectile.Center);

                if (full && !blocked && !jerked)
                {
                    jerked = true;
                    ChainKnifeFx.Jerk(Projectile.Center);
                }
                if (isOwner && State == Phase.Flight)
                {
                    if (blocked)
                        TileHit(owner, incoming);
                    else if (full || stateAge >= ChainKnifeTuning.MaxFlightTicks)
                        Drop(false, ChainKnifeTuning.FallTicks);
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
                    Tether(ref velocity, offset, Math.Max(reach, offset.Length() - ChainKnifeTuning.SlackPullInPx), 1f);
                Projectile.velocity = velocity;

                if (isOwner && State == Phase.Fall && stateAge >= fallTicks)
                    Go(Phase.Reel);
            }
            else if (seenState == Phase.Latch)
            {
                TickLatch(owner, isOwner);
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
                ChainKnifeFx.Clink(Projectile.Center, 8f);
                Drop(false, ChainKnifeTuning.FallTicks);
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
            if (snapTick)
                return true;   // only the latched enemy gets this far (CanHitNPC)
            return SegmentHit.Overlaps(targetHitbox, prevHead, Projectile.Center, ChainKnifeTuning.HitThicknessPx);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X >= Main.player[Projectile.owner].MountedCenter.X ? 1 : -1;
            if (snapTick)
                modifiers.SourceDamage *= ChainKnifeTuning.SnapDamageMult;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => AfterHit();

        // ---- latch (enemy or tile) ----
        // Every machine: the head rides the enemy or stays in the tile, the whip runs down the chain. The owner decides the snap and the letting go.
        void TickLatch(Player owner, bool isOwner)
        {
            NPC npc = !tileSnap && latchNpc >= 0 && latchNpc < Main.maxNPCs ? Main.npc[latchNpc] : null;
            bool there = npc != null && npc.active;
            if (there)
                Projectile.Center = npc.Center + latchOffset;
            Projectile.velocity = Vector2.Zero;

            if (stateAge == LatchPause)
            {
                float distance = Vector2.Distance(hand, Projectile.Center);
                whipTicks = Math.Max(ChainKnifeTuning.WhipMinTicks, (int)Math.Ceiling(distance / Math.Max(1f, ChainKnifeTuning.WhipWaveSpeed)));
                whipSpeed = distance / whipTicks;
                whipWave = true;
                waveAge = 0;
                ChainKnifeFx.Whip(hand);
            }

            if (!isOwner || State != Phase.Latch)
                return;

            // the tile is mined, or the enemy dies or vanishes first, or the head gets too far: it just retracts
            bool lost = tileSnap ? !TileStillThere() : !there || npc.type != latchType || npc.life <= 0 || npc.dontTakeDamage;
            if (lost || Vector2.Distance(hand, Projectile.Center) > ChainKnifeTuning.ReachPx * ChainKnifeTuning.LatchBreakMult)
            {
                Go(Phase.Reel);
                return;
            }

            if (whipTicks > 0 && stateAge >= LatchPause + whipTicks)
            {
                yanked = false;
                if (tileSnap)
                {
                    // aimed from where the player is now, not from where he was at the hit
                    yanked = Hooks(owner, Projectile.Center);
                    if (yanked)
                        Pull(owner, Projectile.Center);
                }
                else
                {
                    snapTick = true;   // the hit itself happens right after this AI
                    SegmentHit.ClearLocalImmunity(Projectile);
                }
                Vector2 back = (hand - Projectile.Center).SafeNormalize(-Vector2.UnitY);
                Projectile.velocity = back * ChainKnifeTuning.SnapPopSpeed - Vector2.UnitY * GravDir(owner) * 3f;
                Drop(false, ChainKnifeTuning.HitHangTicks);
            }
        }

        // A loose test around the head, so a mined or actuated block lets the knife go.
        bool TileStillThere()
        {
            float half = HeadHalfPx + 6f;
            return Collision.SolidCollision(Projectile.Center - new Vector2(half), (int)(half * 2f), (int)(half * 2f));
        }

        public override bool? CanHitNPC(NPC target) => snapTick && target.whoAmI != latchNpc ? false : null;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer || State != Phase.Flight)
                return;
            if (!target.active || target.life <= 0)
            {
                AfterHit();
                return;
            }

            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX * facing);
            stickAngle = direction.ToRotation();
            latchNpc = (short)target.whoAmI;
            latchType = target.type;
            // the tip goes LatchBuryPx past the edge of the hitbox, along the throw
            Rectangle box = target.Hitbox;
            Vector2 tip = Vector2.Clamp(Projectile.Center, box.TopLeft() + Vector2.One, box.BottomRight() - Vector2.One * 2f);
            for (int i = box.Width + box.Height; i > 0 && box.Contains(tip.ToPoint()); i--)
                tip -= direction;
            latchOffset = tip - direction * (HeadHalfPx - ChainKnifeTuning.LatchBuryPx) - target.Center;
            Projectile.Center = target.Center + latchOffset;
            Projectile.velocity = Vector2.Zero;
            tileSnap = false;
            hitFall = false;
            Go(Phase.Latch);
        }

        // Owner only: a player hit (or an enemy that died of it) stops the throw with a bounce.
        void AfterHit()
        {
            if (Projectile.owner != Main.myPlayer || State != Phase.Flight)
                return;
            Projectile.velocity = Projectile.velocity * -ChainKnifeTuning.HitBounce - Vector2.UnitY * GravDir(Main.player[Projectile.owner]) * 2f;
            Drop(true, ChainKnifeTuning.HitHangTicks);
        }

        // Owner only: the throw is over, the head hangs for a moment before the reel.
        void Drop(bool snapped, int ticks)
        {
            hitFall = snapped;
            tileSnap = false;
            fallTicks = ticks;
            Go(Phase.Fall);
        }

        // ---- impulse hook ----
        static bool Hooks(Player owner, Vector2 point) => Vector2.Distance(owner.Center, point) >= ChainKnifeTuning.HookMinPx;

        float HeadHalfPx => TextureAssets.Projectile[Type].Value.Height * 0.5f * ChainKnifeTuning.HeadScale;

        // Distance to the first solid tile from 'from' along 'direction', or -1.
        static float SurfaceAhead(Vector2 from, Vector2 direction, float max)
        {
            for (float d = 0f; d <= max; d += 1f)
                if (Collision.SolidCollision(from + direction * d - Vector2.One, 2, 2))
                    return d;
            return -1f;
        }

        // Owner only: the head ran into a solid tile and sticks in it. The pull comes with the snap (TickLatch).
        void TileHit(Player owner, Vector2 incoming)
        {
            Vector2 direction = incoming.SafeNormalize(Vector2.UnitX * facing);
            stickAngle = direction.ToRotation();
            float surface = SurfaceAhead(Projectile.Center, direction, 32f);
            if (surface >= 0f)
                Projectile.Center += direction * (surface - (HeadHalfPx - ChainKnifeTuning.HookBuryPx));
            Projectile.velocity = Vector2.Zero;
            latchNpc = -1;
            tileSnap = true;
            hitFall = false;
            yanked = false;
            Go(Phase.Latch);
        }

        // Owner only. Level and upward: ONE impulse. Downward: the velocity is driven every tick like the katana dash, so platforms are
        // passed and vanilla's fall speed limit does not apply. Solid blocks stop the player either way, and no fall damage is kept.
        void Pull(Player owner, Vector2 point)
        {
            pullTicks = 0;
            PlayerPull.ClearTarget(owner);
            Vector2 toPoint = point - owner.Center;
            float distance = toPoint.Length();
            Vector2 direction = toPoint.SafeNormalize(-Vector2.UnitY);

            // speed already going that way is kept
            float speed = Math.Min(ChainKnifeTuning.HookSpeedMax, Math.Max(ChainKnifeTuning.HookSpeed, Vector2.Dot(owner.velocity, direction)));

            // a grapple, a pulley or a held jump would overwrite the pull
            owner.RemoveAllGrapplingHooks();
            owner.pulley = false;
            owner.jump = 0;

            if (direction.Y * GravDir(owner) > ChainKnifeTuning.HookDownMin)
            {
                pullPoint = point;
                pullLast = owner.position;
                pullSpeed = speed;
                pullTicks = (int)(distance / Math.Max(1f, speed)) + 8;
                pullStill = 0;
                PlayerPull.SetTarget(owner, point, speed, true);
                PlayerPull.HoldFall(owner);
                SyncMove(owner);
                return;
            }

            Vector2 velocity = direction * speed;
            float ticks = distance / Math.Max(1f, speed);
            velocity.Y -= owner.gravity * GravDir(owner) * ticks * 0.5f * ChainKnifeTuning.HookLift;
            if (velocity.Length() > ChainKnifeTuning.HookSpeedMax)
                velocity = Vector2.Normalize(velocity) * ChainKnifeTuning.HookSpeedMax;

            PlayerPull.DragPlayer(owner, velocity, 0);
            SyncMove(owner);
        }

        // Owner only, every tick of a downward pull: until the player arrives, is stopped by a block, grapples or runs out of time.
        void TickPull(Player owner)
        {
            if (pullTicks <= 0)
                return;
            pullTicks--;
            pullStill = Vector2.DistanceSquared(owner.position, pullLast) < 4f ? pullStill + 1 : 0;
            pullLast = owner.position;
            Vector2 toPoint = pullPoint - owner.Center;

            if (pullTicks == 0 || pullStill >= 3 || owner.grappling[0] >= 0 || toPoint.Length() <= ChainKnifeTuning.HookArrivePx)
            {
                pullTicks = 0;
                PlayerPull.ClearTarget(owner);
                if (owner.grappling[0] < 0)
                    owner.velocity = toPoint.SafeNormalize(Vector2.Zero) * pullSpeed * ChainKnifeTuning.HookKeep;
                PlayerPull.HoldFall(owner);
                SyncMove(owner);
                return;
            }

            owner.jump = 0;
            PlayerPull.SetTarget(owner, pullPoint, pullSpeed, true);
            if (pullTicks % 4 == 0)
                SyncMove(owner);
        }

        // Vanilla's movement message, so the others see the pull at once.
        static void SyncMove(Player owner)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, owner.whoAmI);
        }

        // ---- the chain's wave (drawn only) ----
        // Sideways offset at 'along' px from the hand, on a chain 'total' px long.
        float Wave(float along, float total)
        {
            if (waveAge < 0)
                return 0f;
            if (whipWave)
            {
                // one tall loop, arched upward, running to the head
                float off = (along - waveAge * whipSpeed) / Math.Max(1f, ChainKnifeTuning.WhipWaveWidthPx);
                float taper = Math.Max(0f, Math.Min(1f, along / 14f) * Math.Min(1f, (total - along) / 14f));
                return -facing * GravDir(Main.player[Projectile.owner]) * ChainKnifeTuning.WhipWaveHeightPx * (float)Math.Exp(-off * off) * taper;
            }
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