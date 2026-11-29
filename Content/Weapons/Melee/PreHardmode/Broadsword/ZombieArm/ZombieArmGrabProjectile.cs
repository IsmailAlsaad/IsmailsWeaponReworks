using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Common.Rework;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>
    /// The Zombie Arm's right click (patch Z2: the lunge and the clamp). A fresh right click starts one of these: the player turns to the side of the
    /// cursor, the arm is drawn back a little (Windup), jumps a short way along the aim (Lunge, about one tile, no chain), and at its apex or on the
    /// first enemy it touches the hand clamps shut (Clamp: the sprite changes to ZombieArmClosed.png), then it comes back and the held blade forms
    /// again (Retract). While it runs it replaces the held ZombieArmBladeProjectile (every machine ends its own copy; ZombieArmPlayer does not spawn
    /// a new one meanwhile), so it alone poses the arm and draws the sprite. The retract ends in the held blade's ready pose.
    /// The hand finds out WHAT it touched: a movable enemy (Snarable.CanGrip), an immovable one (a boss, a worm, the target dummy) or nothing.
    /// Z3, A MOVABLE ENEMY: the hand keeps hold (Hold phase, no timer). The enemy hangs from the hand by the spot it was gripped at (gripOffset), the arm
    /// turns toward the cursor and the hand eases to the cursor's distance (HoldMinReachPx to HoldMaxReachPx), never pushing the enemy into tiles
    /// (CarriedNPC.ClampToOpenAir). While right click is held the arm grows tired: the fatigue is holdTicks / MaxHoldTicks, the arm shakes and turns red
    /// with it, and at MaxHoldTicks (or on releasing the button, or when the enemy is dead or stuck behind a wall) the hand lets go and the enemy is
    /// dropped (the throw comes in Z4). OnKill then starts the refractory (ZombieArmPlayer.StartRefractory): the arm cannot start again for
    /// RefractoryMinTicks + fatigue x RefractoryTicksPerFatigue and is red, fading back to normal.
    /// Z4, THE THROW: releasing right click while the arm is turning fast (ZombieArmTuning.ThrowMinAimSpeed, the decaying peak of how fast the aim eased toward the
    /// cursor) throws the enemy along the arm's pointing direction (speed from ThrowSpeedMin to ThrowSpeedMax with the arm speed) through Common/ThrownNPC; a slow release
    /// just drops it. The owner decides the throw and sends the launch velocity; every machine launches the enemy itself. The hand opens when it lets go.
    /// The refractory (the red arm and no right click) only follows a FULL tire-out. Any other end KEEPS the fatigue level the hold reached (ZombieArmPlayer.Fatigue)
    /// and it fades to 0 at FatigueDecayTicks (a full span in 1 s); the next hold starts from the level the arm has then (it travels in ai[2]), so a quick second grab tires sooner.
    /// Z5, THE LIFT: an IMMOVABLE enemy (a boss, a worm, the target dummy) is not held, the PLAYER is lifted: the Lift phase (instead of the old empty clamp). The pivot
    /// is the grip point on the enemy (where the arm's line entered its hitbox; liftOffset = contact - the enemy's center, so every machine rebuilds it from the NPC id
    /// plus that synced offset and it moves with the enemy; the boss itself is never held). Z5b: the owner's client keeps the player a FIXED distance from the pivot
    /// (LiftHangPx, reeled in or out from the distance at the grab) and the MOUSE swings him around it: liftAngle eases toward the direction from the pivot to the cursor
    /// (LiftAngleEase) and the player is moved to pivot - direction x distance (PlayerPull.SetTarget), so the arm always points from him to the pivot, toward the cursor.
    /// Releasing right click lets go and the player keeps the speed of his last step. The hand lets go at once when the grip point
    /// is inside a tile, after LiftBlockGraceTicks when tiles block the line to it, when the grip point is farther than LiftSnapPx, or when the enemy is gone. The same
    /// fatigue (MaxHoldTicks, shake, red) applies and only a full tire-out starts the refractory. The lifted player gets no i-frames. The grab itself never damages.
    /// MULTIPLAYER: the owner's client decides (the press, the aim, the hit test, movable or immovable). The spawn packet carries the aim (ai[0],
    /// the player's own frame); every machine then runs the same windup and lunge timers on its own copy. The clamp is the owner's decision and is
    /// sent in SendExtraAI (the phase, the extension it clamped at, the enemy's id, the kind, the contact point, the enemy's center, the grip offset and
    /// the hold ticks); the other machines apply it at once (so the server relays the right state) and play the effects on their next tick. During the
    /// hold the owner's live aim and reach travel in ai[0] and ai[1] (netUpdate every 3 ticks) and the others ease toward them; the hand's position is
    /// therefore the same everywhere and every machine places the held enemy itself (CarriedNPC.Hold, the server's copy stays the authority). The
    /// release is the owner's decision (button, tired out, wedged) and arrives as the Retract phase; every machine also ends the hold by itself when
    /// the enemy is gone. The shake is deterministic (a function of the hold ticks). No other packets.
    /// </summary>
    public class ZombieArmGrabProjectile : ModProjectile
    {
        // The arm draws the item sprite (and the closed sprite); this is only a placeholder.
        public override string Texture => "Terraria/Images/Item_" + ItemID.ZombieArm;

        const string ClosedPath = "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/ZombieArm/ZombieArmClosed";

        enum ArmPhase { Windup, Lunge, Clamp, Hold, Lift, Retract }
        enum GripKind { None, Movable, Immovable }

        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;
        float Aim => ticks == 0 ? Projectile.ai[0] : poseAim;   // the direction the arm points, in the player's own frame (HeldAim): the click's at first, then the cursor's while holding
        int Facing => phase == ArmPhase.Lift ? liftFacing : HeldAim.Facing(Aim);   // during the lift the player only turns when the grip point is clearly to one side (no flicker when swinging under it)

        IChargedBladeTuning tune;
        IChargedBladeTuning Tune => tune ?? (tune = new OreSwordBladeTune(ItemID.ZombieArm));

        // 0..1: how tired the arm is (grows during the hold, stays at what it reached while the hand lets go).
        // 0..1: how tired the arm is: the level it started with plus the hold's share; outside a hold it is fatigueShown (what the hand let go with, fading).
        float Fatigue => phase == ArmPhase.Hold || phase == ArmPhase.Lift ? MathHelper.Clamp(startFatigue + holdTicks / (float)Math.Max(1, ZombieArmTuning.MaxHoldTicks), 0f, 1f) : fatigueShown;

        // How many ticks of holding take the arm from its starting level to full (a quick tap still holds a moment).
        int TiredTicks => Math.Max(ZombieArmTuning.HoldMinTicks + 1, (int)Math.Ceiling((1f - startFatigue) * Math.Max(1, ZombieArmTuning.MaxHoldTicks)));

        ArmPhase phase;
        float phaseTimer;
        int ticks;
        float extension;          // px along the aim from the hand to the arm's hilt (negative = pulled back)
        float clampExtension;     // the extension the hand clamped at
        int targetId = -1;
        GripKind kind;
        Vector2 contact;          // where the hand touched the enemy (or the tip at an empty clamp)
        Vector2 targetCenter;     // the enemy's center at the clamp
        Vector2 gripOffset;       // the enemy's center minus the hand's tip at the clamp: the spot the hand holds it by
        Vector2 liftOffset;       // the lift's grip point minus the enemy's center (from the synced contact point and enemy center): it moves with the enemy
        Vector2 liftAnchor;       // the lift's pivot this tick (the enemy's center + liftOffset), every machine
        float ropeLength;         // owner: the fixed distance from the pivot to the player, reeled toward LiftHangPx
        float liftAngle;          // owner: the world angle from the player to the pivot (toward the cursor), eased as the mouse moves
        Vector2 liftWanted;       // owner: where the swing wants the player's center this tick
        int stuckTicks;           // owner: ticks the player has been kept far from where the swing wants him (a wall)
        int liftFacing = 1;       // the side the player faces during the lift (with some hysteresis)
        float poseAim;            // the aim the arm is posed with: the click's until the hold, then it follows the cursor (the player's own frame; synced in ai[0] while holding)
        float holdReach;          // the distance from the player's center to the held enemy's grip point along the arm: the cursor's distance, eased (synced in ai[1] while holding)
        Vector2 lastShake;        // this tick's shake (the held enemy shakes with the arm)
        int holdTicks;            // ticks the hand has held the enemy; the fatigue is holdTicks / MaxHoldTicks
        int blockedTicks;         // owner: ticks the enemy has been kept far from where the hand wants it (a wall in the way)
        float startFatigue;       // the arm's fatigue level when it started (the owner's, from ai[2]); the hold adds to it
        float fatigueShown;       // the fatigue outside a hold: the level the hand let go with, fading (and the start of the refractory's red after a full tire-out)
        bool tiredEnd;            // the hold ended because the arm was tired out (the only end that leaves a refractory)
        bool thrown;              // the hold ended in a throw
        Vector2 throwVelocity;    // the thrown enemy's launch velocity (the owner decides it and sends it)
        float aimSpeed;           // owner: the peak of how fast the arm has been turning toward the cursor lately (radians per tick, fading)
        IThrownNpcTuning throwTune;
        IThrownNpcTuning ThrowTune => throwTune ?? (throwTune = new ZombieArmThrowTune());

        // The hand is shut on the enemy (or on nothing); it opens when it lets go of a held enemy.
        bool HandShut => phase == ArmPhase.Clamp || phase == ArmPhase.Hold || phase == ArmPhase.Lift || (phase == ArmPhase.Retract && kind == GripKind.None);
        bool clampFxPending;      // a clamp arrived from the owner and its effects have not played yet
        Vector2 prevTip;
        Vector2 tip;
        Asset<Texture2D> closedArt;
        bool closedLooked;

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.friendly = false; // the grab never damages (the throw's damage comes in Z4)
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10000; // ended by the AI
        }

        public override bool? CanDamage()
        {
            return false;
        }

        // ---------------------------------------------------------------- start (owner) and helpers

        // True while this player's arm runs (every machine).
        public static bool Active(int owner)
        {
            int type = ModContent.ProjectileType<ZombieArmGrabProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (other.active && other.owner == owner && other.type == type)
                    return true;
            }
            return false;
        }

        // Owner only: starts the arm toward the cursor. Nothing happens while one already runs.
        public static bool TryStart(Player player, IEntitySource source, int damage, float knockback)
        {
            if (Active(player.whoAmI))
                return false;
            float aim = HeldAim.Capture(player);
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<ZombieArmGrabProjectile>(), damage, knockback, player.whoAmI, aim, 0f, player.GetModPlayer<ZombieArmPlayer>().Fatigue);
            return true;
        }

        static float Length(ArmPhase phase)
        {
            switch (phase)
            {
                case ArmPhase.Windup: return Math.Max(1, ZombieArmTuning.WindupTicks);
                case ArmPhase.Lunge: return Math.Max(1, ZombieArmTuning.LungeTicks);
                case ArmPhase.Clamp: return Math.Max(1, ZombieArmTuning.ClampTicks);
                default: return Math.Max(1, ZombieArmTuning.RetractTicks);
            }
        }

        static float LerpAngle(float from, float to, float t)
        {
            return from + MathHelper.WrapAngle(to - from) * t;
        }

        // ---------------------------------------------------------------- AI

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.noItems || owner.CCed || !ReworkToggle.Holds(owner, ItemID.ZombieArm))
            {
                Projectile.Kill();
                return;
            }

            if (ticks == 0)
            {
                poseAim = Projectile.ai[0];
                startFatigue = MathHelper.Clamp(Projectile.ai[2], 0f, 0.999f);
                fatigueShown = startFatigue;
            }
            else if (phase != ArmPhase.Hold && phase != ArmPhase.Lift && !tiredEnd)
                fatigueShown = Math.Max(0f, fatigueShown - 1f / Math.Max(1, ZombieArmTuning.FatigueDecayTicks));   // not holding: the level fades

            // The player faces the side the arm points to (the cursor's side at the click; while holding, the arm follows the cursor): the keys cannot turn him around.
            if (IsOwner)
                owner.ChangeDir(Facing);
            else
                owner.direction = Facing;

            EndHeldBlade(owner);
            Projectile.scale = Tune.SwordScale * owner.GetAdjustedItemScale(owner.HeldItem);

            if (clampFxPending)
            {
                clampFxPending = false;
                ClampFx();
            }

            if (phase == ArmPhase.Hold)
                TickHold(owner);
            else if (phase == ArmPhase.Lift)
                TickLift(owner);

            // The extension and how much the arm is turned toward the aim (0 = the ready pose, 1 = pointing at the aim).
            float t = MathHelper.Clamp(phaseTimer / Length(phase), 0f, 1f);
            float aimBlend;
            switch (phase)
            {
                case ArmPhase.Windup:
                    aimBlend = MathHelper.SmoothStep(0f, 1f, t);
                    extension = -ZombieArmTuning.WindupPullPx * aimBlend;
                    break;
                case ArmPhase.Lunge:
                    aimBlend = 1f;
                    extension = MathHelper.Lerp(-ZombieArmTuning.WindupPullPx, ZombieArmTuning.LungeReachPx, 1f - (float)Math.Pow(1f - t, 3));
                    break;
                case ArmPhase.Clamp:
                    aimBlend = 1f;
                    extension = clampExtension;
                    break;
                case ArmPhase.Hold:
                case ArmPhase.Lift:
                    aimBlend = 1f;   // the extension is worked out in ApplyPose (it needs the hand's place)
                    break;
                default:
                    aimBlend = 1f - MathHelper.SmoothStep(0f, 1f, t);
                    extension = MathHelper.Lerp(clampExtension, 0f, MathHelper.SmoothStep(0f, 1f, t));
                    break;
            }
            ApplyPose(owner, aimBlend);

            if (ticks == 0)
            {
                prevTip = tip;
                ZombieArmFx.Windup(owner.MountedCenter);
            }

            if (IsOwner && (phase == ArmPhase.Lunge || (phase == ArmPhase.Clamp && kind == GripKind.None)))
                TryGrab(owner);   // the grab box is live the whole time the hand is out or shut on nothing, not just where it closes

            if (phase == ArmPhase.Hold)
                HoldEnemy();   // the enemy hangs from the hand; no timer here, TickHold decides when the hand lets go
            else if (phase == ArmPhase.Lift)
                ZombieArmFx.Hold(tip, Fatigue, holdTicks);   // no timer either: TickLift decides when the hand lets go
            else if (Main.myPlayer == Projectile.owner || phase != ArmPhase.Lunge)
                Advance(owner);
            else if (phaseTimer < Length(phase) + 10f)
                phaseTimer++; // another machine's copy waits at the apex for the owner's clamp (a lost one is replaced by an empty clamp)
            else
                SetClamp(ZombieArmTuning.LungeReachPx, -1, GripKind.None, tip, tip);

            prevTip = tip;
            ticks++;
        }

        void Advance(Player owner)
        {
            phaseTimer++;
            if (phaseTimer < Length(phase))
                return;
            phaseTimer = 0f;
            switch (phase)
            {
                case ArmPhase.Windup:
                    phase = ArmPhase.Lunge;
                    ZombieArmFx.Lunge(owner.MountedCenter, Projectile.rotation.ToRotationVector2());
                    break;
                case ArmPhase.Lunge:
                    SetClamp(extension, -1, GripKind.None, tip, tip);   // the apex: the hand shuts on air
                    ClampFx();
                    break;
                case ArmPhase.Clamp:
                    phase = ArmPhase.Retract;
                    break;
                default:
                    Projectile.Kill();
                    break;
            }
        }

        // The held blade is gone for as long as the arm runs (every machine ends its own copy; ZombieArmPlayer does not make a new one meanwhile).
        void EndHeldBlade(Player owner)
        {
            int type = ModContent.ProjectileType<ZombieArmBladeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (other.active && other.owner == owner.whoAmI && other.type == type)
                    other.Kill();
            }
        }

        // Moves the owner's arm and puts the projectile where the arm is; the sprite points along Projectile.rotation.
        void ApplyPose(Player owner, float aimBlend)
        {
            int facing = Facing;
            float readyArm = HeldSwordPose.ToWorld(facing, MathHelper.ToRadians(Tune.ReadyArmDeg));
            float readyBlade = HeldSwordPose.ToWorld(facing, MathHelper.ToRadians(Tune.ReadyArmDeg + Tune.ReadyTiltDeg));
            float worldArm = LerpAngle(readyArm, Aim, aimBlend);
            float worldBlade = LerpAngle(readyBlade, Aim, aimBlend);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Vector2 hand = HeldSwordPose.HandWorld(owner, worldArm);
            float rotation = owner.gravDir == -1f ? -worldBlade : worldBlade;
            Vector2 direction = rotation.ToRotationVector2();
            Projectile.rotation = rotation;
            Projectile.spriteDirection = facing;
            if (phase == ArmPhase.Hold)
            {
                // The hand's tip sits holdReach from the player's CENTER along the arm, whatever the arm's angle (the hand moves on a small circle
                // around the body, so the part of that along the arm is taken off).
                extension = holdReach - TipLength - Vector2.Dot(hand - owner.MountedCenter, direction);
                lastShake = HoldShake();
            }
            else if (phase == ArmPhase.Lift)
            {
                // The hand sits on the grip point (the pivot), however far that is (the arm stretches; LiftSnapPx lets go before it is absurd).
                float reach = Math.Max(Vector2.Distance(owner.MountedCenter, liftAnchor), ZombieArmTuning.LiftMinReachPx);
                extension = reach - TipLength - Vector2.Dot(hand - owner.MountedCenter, direction);
                lastShake = HoldShake();
            }
            Projectile.Center = hand + direction * extension;
            if (phase == ArmPhase.Hold || phase == ArmPhase.Lift)
                Projectile.Center += lastShake;
            tip = Projectile.Center + direction * (Tune.BladeLength * Projectile.scale * ZombieArmTuning.GrabTipFraction);
            owner.heldProj = Projectile.whoAmI; // also ends the projectile when the player swaps items
        }

        // ---------------------------------------------------------------- the clamp

        // Owner only, every tick of the lunge: the first enemy the hand touches (the line the tip travelled this tick, ZombieArmTuning.GrabWidthPx
        // thick) is what it clamps on; a tile stops it too. A movable enemy (Snarable.CanGrip) and an immovable one are told apart here.
        void TryGrab(Player owner)
        {
            // The grab box is the whole arm: a rectangle (a line GrabWidthPx thick) from the player's center to the tip. It is tested every tick of
            // the lunge and for as long as the hand stays shut on nothing, so an enemy that walks into the closed arm is caught too.
            Vector2 origin = owner.MountedCenter;
            NPC best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!Snarable.CanBite(npc) || !SegmentHit.Overlaps(npc.Hitbox, origin, tip, ZombieArmTuning.GrabWidthPx))
                    continue;
                if (ZombieArmTuning.GrabNeedsLineOfSight && !Collision.CanHitLine(origin, 1, 1, npc.Center, 1, 1))
                    continue;   // an enemy behind a wall is not grabbed through it
                float distance = Vector2.DistanceSquared(tip, npc.Center);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = npc;
                }
            }

            if (best != null)
            {
                GripKind grip = Snarable.CanGrip(best, ZombieArmTuning.GripMaxSize) ? GripKind.Movable : GripKind.Immovable;
                SetClamp(extension, best.whoAmI, grip, Contact.EntryPoint(origin, tip, best.Hitbox), best.Center, best.Center - tip);
                ClampFx();
                return;
            }
            if (phase == ArmPhase.Lunge && Collision.SolidCollision(tip - new Vector2(4f), 8, 8))
            {
                SetClamp(extension, -1, GripKind.None, tip, tip);
                ClampFx();
            }
        }

        // The clamp's state (the owner decides it and sends it; the others apply what arrives, see ReceiveExtraAI).
        void SetClamp(float atExtension, int id, GripKind grip, Vector2 point, Vector2 center, Vector2 offset = default)
        {
            phase = grip == GripKind.Movable ? ArmPhase.Hold : grip == GripKind.Immovable ? ArmPhase.Lift : ArmPhase.Clamp;   // a movable enemy is held at once, an immovable one lifts the player, nothing only clamps
            phaseTimer = 0f;
            clampExtension = atExtension;
            targetId = id;
            kind = grip;
            contact = point;
            targetCenter = center;
            gripOffset = offset;
            if (grip == GripKind.Movable)
            {
                holdTicks = 0;
                blockedTicks = 0;
                holdReach = IsOwner ? Vector2.Distance(tip, Owner.MountedCenter) : Projectile.ai[1];   // the owner's value arrives in ai[1] with the clamp
                if (IsOwner)
                    Projectile.ai[1] = holdReach;
            }
            if (grip == GripKind.Immovable)
            {
                holdTicks = 0;
                blockedTicks = 0;
                liftOffset = point - center;   // the grip point relative to the enemy: every machine has both numbers from the clamp
                liftAnchor = center + liftOffset;
                liftFacing = HeldAim.Facing(poseAim);
                ropeLength = IsOwner ? Vector2.Distance(liftAnchor, Owner.Center) : 0f;   // the distance starts as it is at the grab
                stuckTicks = 0;
                if (IsOwner)
                {
                    Vector2 toPivot = liftAnchor - Owner.Center;
                    liftAngle = toPivot.LengthSquared() > 1f ? toPivot.ToRotation() : (Owner.direction >= 0 ? 0f : MathHelper.Pi);
                    liftWanted = Owner.Center;
                }
            }
            if (IsOwner)
                Projectile.netUpdate = true;
        }

        void ClampFx()
        {
            ZombieArmFx.Clamp(contact, kind != GripKind.None, kind == GripKind.Movable);
            if (kind != GripKind.None)
                CameraShake.Punch(contact, ZombieArmTuning.GrabShake, 8, "ZombieArmGrab");
        }

        // ---------------------------------------------------------------- the hold (Z3)

        // From the hand to the far end of the sprite (where the hand grips).
        float TipLength => Tune.BladeLength * Projectile.scale * ZombieArmTuning.GrabTipFraction;

        // The enemy the hand holds, or null (not a held one, gone or dead).
        NPC HeldNpc()
        {
            if (kind != GripKind.Movable || targetId < 0 || targetId >= Main.maxNPCs)
                return null;
            NPC npc = Main.npc[targetId];
            return npc.active && npc.life > 0 ? npc : null;
        }

        // The enemy the lift hangs from (any enemy the hand is shut on), or null (gone or dead).
        NPC GripNpc()
        {
            if (kind == GripKind.None || targetId < 0 || targetId >= Main.maxNPCs)
                return null;
            NPC npc = Main.npc[targetId];
            return npc.active && npc.life > 0 ? npc : null;
        }

        // Every tick of the lift, every machine: the pivot is the grip point on the enemy (moving with it), the arm points at it and the fatigue grows. The owner's
        // client decides when the hand lets go (button released, a tile at the grip point or in the line to it, too far, a wall in the way of the swing) and swings the
        // player around the pivot at a fixed distance toward the mouse (PlayerPull.SetTarget); the others see the player move through vanilla's own sync. The release reaches
        // them as the Retract phase in SendExtraAI; every machine also lets go by itself when the enemy is gone, and the others wait 30 ticks past full fatigue.
        void TickLift(Player owner)
        {
            holdTicks++;
            NPC npc = GripNpc();
            bool gone = npc == null;
            if (!gone)
            {
                liftAnchor = npc.Center + liftOffset;
                Rectangle box = npc.Hitbox;
                box.Inflate(8, 8);
                gone = !box.Contains(liftAnchor.ToPoint());   // the grip point left the enemy (or another enemy took its slot)
            }

            // The arm points at the pivot (every machine builds the same pose from the NPC and the synced offset).
            Vector2 toAnchor = liftAnchor - owner.MountedCenter;
            if (toAnchor.LengthSquared() > 16f)
            {
                poseAim = LerpAngle(poseAim, HeldAim.FromWorld(owner, toAnchor.ToRotation()), ZombieArmTuning.LiftAimEase);
                if (Math.Abs(Math.Cos(poseAim)) > ZombieArmTuning.LiftFlipCos)
                    liftFacing = HeldAim.Facing(poseAim);
            }

            bool tired = holdTicks >= TiredTicks + (IsOwner ? 0 : 30);   // the others wait a little for the owner's word
            bool letGo = false;
            bool broken = false;
            if (IsOwner && !gone)
            {
                letGo = holdTicks > ZombieArmTuning.HoldMinTicks && !owner.controlUseTile;
                bool inTile = Collision.SolidCollision(liftAnchor - new Vector2(2f), 4, 4);   // the grip point is inside a tile: at once
                bool blocked = !Collision.CanHitLine(owner.Center, 1, 1, liftAnchor, 1, 1);    // tiles in the line to it: after the grace
                blockedTicks = blocked ? blockedTicks + 1 : 0;
                bool tooFar = Vector2.DistanceSquared(owner.Center, liftAnchor) > ZombieArmTuning.LiftSnapPx * ZombieArmTuning.LiftSnapPx;
                stuckTicks = Vector2.DistanceSquared(owner.Center, liftWanted) > ZombieArmTuning.LiftStuckPx * ZombieArmTuning.LiftStuckPx ? stuckTicks + 1 : 0;   // a wall holds him back from where the swing wants him
                broken = inTile || blockedTicks > ZombieArmTuning.LiftBlockGraceTicks || tooFar || stuckTicks > ZombieArmTuning.LiftStuckTicks;
            }
            if (tired || gone || letGo || broken)
            {
                EndLift(tired);
                return;
            }

            if (IsOwner)
            {
                // The distance to the pivot is reeled toward the hang length (in or out). The mouse swings the player around the pivot: the angle eases toward the
                // direction from the pivot to the cursor, and he is moved to pivot - direction x distance, so the arm (player to pivot) always points toward the cursor.
                // No i-frames (Z5 decision).
                float hang = ZombieArmTuning.LiftHangPx;
                float reel = ZombieArmTuning.LiftReelSpeedPx;
                ropeLength = ropeLength < hang ? Math.Min(hang, ropeLength + reel) : Math.Max(hang, ropeLength - reel);
                Vector2 cursor = Main.MouseWorld - liftAnchor;
                if (cursor.LengthSquared() > 16f)
                    liftAngle = LerpAngle(liftAngle, cursor.ToRotation(), ZombieArmTuning.LiftAngleEase);
                liftWanted = liftAnchor - liftAngle.ToRotationVector2() * ropeLength;
                PlayerPull.SetTarget(owner, liftWanted, ZombieArmTuning.LiftMaxSpeedPx, ZombieArmTuning.LiftThroughPlatforms);
            }
        }

        // The hand lets go of the pivot: the swing ends (the player keeps his speed), the arm comes back, and OnKill starts the refractory only after a full tire-out.
        void EndLift(bool tiredOut)
        {
            fatigueShown = tiredOut ? 1f : Fatigue;   // a full tire-out leaves the refractory; any other end keeps the level it reached (it fades)
            thrown = false;
            throwVelocity = Vector2.Zero;
            ZombieArmFx.Release(tip, tiredOut);
            PlayerPull.ClearTarget(Owner);
            phase = ArmPhase.Retract;
            phaseTimer = 0f;
            clampExtension = extension;
            tiredEnd = tiredOut;
            if (IsOwner)
                Projectile.netUpdate = true;
        }

        // Every tick of the hold, every machine: the arm follows the cursor and the fatigue grows. The owner's aim and reach travel in ai[0] and ai[1]
        // (the others ease toward them). The hand lets go when the button is released (owner), the arm is tired out, the enemy is gone, or it is
        // stuck behind a wall (owner); the owner's decision reaches the others as the Retract phase in SendExtraAI.
        void TickHold(Player owner)
        {
            holdTicks++;
            if (IsOwner)
            {
                float aimBefore = poseAim;
                poseAim = LerpAngle(poseAim, HeldAim.Capture(owner), ZombieArmTuning.HoldAimEase);
                aimSpeed = Math.Max(Math.Abs(MathHelper.WrapAngle(poseAim - aimBefore)), aimSpeed * ZombieArmTuning.ThrowSpeedMemory);
                float reach = MathHelper.Clamp(Vector2.Distance(Main.MouseWorld, owner.MountedCenter), ZombieArmTuning.HoldMinReachPx, ZombieArmTuning.HoldMaxReachPx);
                holdReach = MathHelper.Lerp(holdReach, reach, ZombieArmTuning.HoldReachEase);
                Projectile.ai[0] = poseAim;
                Projectile.ai[1] = holdReach;
                if (holdTicks % 3 == 0)
                    Projectile.netUpdate = true;
            }
            else
            {
                poseAim = LerpAngle(poseAim, Projectile.ai[0], 0.5f);
                holdReach = MathHelper.Lerp(holdReach, Projectile.ai[1], 0.5f);
            }

            bool tired = holdTicks >= TiredTicks + (IsOwner ? 0 : 30);   // the others wait a little for the owner's word
            bool gone = HeldNpc() == null;
            bool letGo = IsOwner && holdTicks > ZombieArmTuning.HoldMinTicks && !owner.controlUseTile;
            bool wedged = IsOwner && blockedTicks > ZombieArmTuning.HoldBreakTicks;
            if (tired || gone || letGo || wedged)
            {
                // A quick turn of the arm at the moment the button is released throws the enemy (not when the arm is tired out or the enemy is gone).
                Vector2 launch = letGo && !tired && !gone && aimSpeed >= ZombieArmTuning.ThrowMinAimSpeed ? ThrowVelocity(owner) : Vector2.Zero;
                EndHold(tired, launch);
            }
        }

        // The throw's velocity: along the arm, faster the faster the arm was turning.
        Vector2 ThrowVelocity(Player owner)
        {
            float t = MathHelper.Clamp((aimSpeed - ZombieArmTuning.ThrowMinAimSpeed) / Math.Max(0.001f, ZombieArmTuning.ThrowFullAimSpeed - ZombieArmTuning.ThrowMinAimSpeed), 0f, 1f);
            float speed = MathHelper.Lerp(ZombieArmTuning.ThrowSpeedMin, ZombieArmTuning.ThrowSpeedMax, t);
            return HeldAim.ToWorldDirection(owner, poseAim) * speed;
        }

        // The hand lets go: the enemy is thrown (a launch velocity) or dropped, the arm comes back, and OnKill starts the refractory only after a full tire-out.
        void EndHold(bool tiredOut, Vector2 launch = default)
        {
            fatigueShown = tiredOut ? 1f : Fatigue;   // a full tire-out leaves the refractory; any other end keeps the level it reached (it fades)
            thrown = launch != Vector2.Zero;
            throwVelocity = launch;
            NPC npc = HeldNpc();
            if (npc != null)
            {
                CarriedNPC.Release(npc);
                if (thrown)
                    ThrownNPC.Launch(npc, launch, Projectile.owner, Projectile.damage, ThrowTune);
            }
            if (thrown)
            {
                Vector2 where = npc != null ? npc.Center : tip;
                ZombieArmFx.Throw(where, Vector2.Normalize(launch));
                CameraShake.Punch(where, ZombieArmTuning.ThrowShake, 18, "ZombieArmThrow");
            }
            else
                ZombieArmFx.Release(tip, tiredOut);
            phase = ArmPhase.Retract;
            phaseTimer = 0f;
            clampExtension = extension;
            tiredEnd = tiredOut;
            if (IsOwner)
                Projectile.netUpdate = true;
        }

        // Every tick of the hold, every machine: the enemy hangs from the hand where it was gripped (never pushed into tiles) and the hold's small effects play.
        void HoldEnemy()
        {
            NPC npc = HeldNpc();
            if (npc == null)
                return;
            // The grip point is holdReach (+ HoldGripAlongPx) from the player's center along the arm, every tick, whatever the arm's angle; the offset
            // the enemy was caught at melts away (GripPullEase) so it does not jump to it at the grab.
            gripOffset = Vector2.Lerp(gripOffset, Vector2.Zero, ZombieArmTuning.GripPullEase);
            Vector2 wanted = Owner.MountedCenter + Projectile.rotation.ToRotationVector2() * (holdReach + ZombieArmTuning.HoldGripAlongPx) + lastShake + gripOffset;
            Vector2 place = CarriedNPC.ClampToOpenAir(npc.Center, wanted, npc);
            CarriedNPC.Hold(npc, place);
            if (IsOwner)
                blockedTicks = Vector2.Distance(place, wanted) > ZombieArmTuning.HoldBreakPx ? blockedTicks + 1 : 0;
            ZombieArmFx.Hold(tip, Fatigue, holdTicks);
        }

        // The arm's shake: it grows with the square of the fatigue and speeds up. A function of the hold ticks, so every machine draws the same.
        Vector2 HoldShake()
        {
            float fatigue = Fatigue;
            float amount = ZombieArmTuning.HoldShakePx * fatigue * fatigue;
            if (amount < 0.05f)
                return Vector2.Zero;
            float speed = 1.4f + 1.6f * fatigue;
            return new Vector2((float)Math.Sin(holdTicks * speed * 2.1f), (float)Math.Cos(holdTicks * speed * 1.7f + 1f)) * amount;
        }

        public override void OnKill(int timeLeft)
        {
            // Every machine: killed mid-hold (a swapped item, death) lets the enemy go; a hold that happened starts the refractory (the red of the arm).
            PlayerPull.ClearTarget(Owner);   // the lift ends with the arm (the player keeps his speed)
            int refractory = 0;
            if ((kind == GripKind.Movable || kind == GripKind.Immovable) && holdTicks > 0)
            {
                NPC npc = HeldNpc();
                if (npc != null)
                    CarriedNPC.Release(npc);
                if (tiredEnd)
                {
                    // Only a FULL tire-out leaves a refractory (the red arm and no right click); any other end is back to normal at once.
                    refractory = ZombieArmTuning.RefractoryMinTicks + ZombieArmTuning.RefractoryTicksPerFatigue;
                    Owner.GetModPlayer<ZombieArmPlayer>().StartRefractory(refractory, 1f);
                }
            }
            // The fatigue level the arm ends with stays on the player (every machine) and fades there; a full tire-out starts the refractory instead (the level is 0 then).
            Owner.GetModPlayer<ZombieArmPlayer>().Fatigue = refractory > 0 ? 0f : (phase == ArmPhase.Hold || phase == ArmPhase.Lift ? Fatigue : fatigueShown);
            if (Projectile.owner == Main.myPlayer)
                Owner.GetModPlayer<ZombieArmPlayer>().Cooldown = Math.Max(ZombieArmTuning.CooldownTicks, refractory);
        }

        // ---------------------------------------------------------------- sync

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)phase);
            writer.Write(clampExtension);
            writer.Write((short)targetId);
            writer.Write((byte)kind);
            writer.Write(contact.X);
            writer.Write(contact.Y);
            writer.Write(targetCenter.X);
            writer.Write(targetCenter.Y);
            writer.Write(gripOffset.X);
            writer.Write(gripOffset.Y);
            writer.Write((short)holdTicks);
            writer.Write(tiredEnd);
            writer.Write(thrown);
            writer.Write(throwVelocity.X);
            writer.Write(throwVelocity.Y);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            ArmPhase sentPhase = (ArmPhase)reader.ReadByte();
            float atExtension = reader.ReadSingle();
            int id = reader.ReadInt16();
            int grip = reader.ReadByte();
            Vector2 point = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            Vector2 center = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            Vector2 offset = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            int sentHoldTicks = reader.ReadInt16();
            bool sentTired = reader.ReadBoolean();
            bool sentThrown = reader.ReadBoolean();
            Vector2 sentVelocity = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            if (IsOwner)
                return; // the owner knows its own state

            // A clamp is applied once (a movable enemy goes straight into the hold).
            bool grabAfterEmptyClamp = phase == ArmPhase.Clamp && kind == GripKind.None && (GripKind)grip != GripKind.None;   // the box caught something while the hand was shut
            if (sentPhase >= ArmPhase.Clamp && (phase < ArmPhase.Clamp || grabAfterEmptyClamp))
            {
                SetClamp(atExtension, id, (GripKind)grip, point, center, offset);
                clampFxPending = true;
            }
            // The owner's hand let go (button, tired out, wedged): this machine lets go too, with the owner's count for the fatigue.
            if (sentPhase == ArmPhase.Retract && (phase == ArmPhase.Hold || phase == ArmPhase.Lift))
            {
                holdTicks = sentHoldTicks;
                if (phase == ArmPhase.Lift)
                    EndLift(sentTired);
                else
                    EndHold(sentTired, sentThrown ? sentVelocity : Vector2.Zero);
            }
        }

        // ---------------------------------------------------------------- drawing

        Texture2D ClosedArt()
        {
            if (!closedLooked)
            {
                closedLooked = true;
                ModContent.RequestIfExists<Texture2D>(ClosedPath, out closedArt, AssetRequestMode.ImmediateLoad);
            }
            return closedArt != null && closedArt.IsLoaded ? closedArt.Value : null;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (ticks == 0)
                return false; // not posed yet
            Main.instance.LoadItem(ItemID.ZombieArm);
            Texture2D texture = TextureAssets.Item[ItemID.ZombieArm].Value;
            Color color = Color.Lerp(lightColor, Color.White, 0.3f);
            float fatigue = Fatigue;
            if (fatigue > 0.01f)
                color = Color.Lerp(color, ZombieArmTuning.TiredColor, fatigue * ZombieArmTuning.TiredTint);   // redder the more tired
            float scale = Projectile.scale;
            if (HandShut)
            {
                Texture2D closed = ClosedArt();
                if (closed != null)
                    texture = closed;
                else
                {
                    // PLACEHOLDER until ZombieArmClosed.png exists: the open sprite, squeezed a little and greener.
                    color = Color.Lerp(color, new Color(180, 215, 160), 0.4f);
                    scale *= 0.9f;
                }
            }
            HeldSwordPose.Sprite(texture, Projectile.spriteDirection, out Vector2 origin, out float rotationOffset, out SpriteEffects effects);
            Vector2 position = Projectile.Center + HeldSwordPose.GripShift(Projectile.rotation, Tune.GripOffset, Projectile.scale) - Main.screenPosition;
            Main.EntitySpriteDraw(texture, position, null, color, Projectile.rotation + rotationOffset, origin, scale, effects, 0);

            if (ZombieArmTuning.ShowHitboxDebug)
                DrawDebug();
            return false;
        }

        // ZombieArmTuning.ShowHitboxDebug: a magenta line along the tip's path this tick (the hit line) and a cyan dot at the tip.
        void DrawDebug()
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2 origin = Owner.MountedCenter;
            float length = Vector2.Distance(origin, tip);
            int dots = Math.Max(2, (int)(length / 2f));
            for (int i = 0; i <= dots; i++)
            {
                Vector2 point = Vector2.Lerp(origin, tip, i / (float)dots) - Main.screenPosition;
                Main.spriteBatch.Draw(pixel, point, new Rectangle(0, 0, 1, 1), Color.Magenta, 0f, new Vector2(0.5f), new Vector2(2f), SpriteEffects.None, 0f);
            }
            Main.spriteBatch.Draw(pixel, tip - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.Cyan, 0f, new Vector2(0.5f), new Vector2(5f), SpriteEffects.None, 0f);
        }
    }
}