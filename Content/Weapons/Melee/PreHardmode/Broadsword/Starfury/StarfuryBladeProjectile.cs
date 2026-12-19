using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Starfury
{
    /// <summary>
    /// The held Starfury: the shared charged blade (Common/ChargedBlade/ChargedBladeProjectile) used like the ore broadswords use it (the same swing,
    /// wind-up, chain and idle pose; StarfuryBladeTune keeps the Starfury's own swing speed, size and trail), plus the Starfury's own parts:
    /// CHARGE: the first enemy a swing hits adds a hit (StarfuryPlayer.ChargeHits); the blade's charge is hits / MaxHits (it syncs through the shared
    /// blade), it strengthens the trail and the halo, and every machine plays the charge effects when the drawn charge rises.
    /// BATTING: a swing that touches a falling star bats it (owner's client, in the damaging ticks).
    /// THE CALL (right click, a fresh press once the strike is over): the shared blade hands the arm over (CustomPoseActive / CustomPose): it lifts until
    /// the sword points straight up, a burst marks the moment, and on that tick the owner spawns a StarfuryStarProjectile at the blade tip, which
    /// hops to a point in front of the player and spends the charge. One projectile lives for as long as the sword is held (StarfuryBladePlayer
    /// spawns it); it replaces the old StarfurySwingProjectile and StarfuryIdleProjectile. The sprite is drawn under the hand (SpriteBehindHand).
    /// MULTIPLAYER: the owner's client decides everything (the click, the hits, the batting, the call, the star spawn). The shared blade syncs the
    /// swing and the charge; a call serial (one byte, SendExtraAI) tells the other machines to start the same call pose and effects; the star is a
    /// normal spawned (and therefore synced) projectile. No custom packets.
    /// </summary>
    public class StarfuryBladeProjectile : ChargedBladeProjectile
    {
        // The vanilla item sprite is the projectile sprite (no art needed).
        public override string Texture => "Terraria/Images/Item_" + ItemID.Starfury;

        IChargedBladeTuning tune;
        protected override IChargedBladeTuning Tune => tune ?? (tune = new StarfuryBladeTune());
        protected override int ItemType => ItemID.Starfury;
        protected override bool SpriteBehindHand => true;

        Player Me => Main.player[Projectile.owner];
        bool IsMine => Projectile.owner == Main.myPlayer;
        int Facing => Me.direction >= 0 ? 1 : -1;

        bool swungUp;          // only picks the pitch of the swing sound
        // The call (per machine; the serial is what travels).
        bool calling;
        int callTicks;         // the tick of the call the pose was last asked for
        bool callPosed;        // the pose ran this tick: TickVisuals plays the call effects for it
        float callFlash;       // 1 right after the star is called, fades to 0
        int callSerial;        // owner: changes with every call
        int seenSerial;        // other machines: the last serial they started a call for
        bool callSynced;       // the first packet only tells where the serial is (a late joiner must not replay an old call)
        bool rightWasDown;     // owner: the right button on the previous tick (a call needs a fresh press)
        int callBuffer;        // owner: ticks a right click during a strike is still remembered
        int shownHits = -1;    // the charge hits the effects last saw (-1 = not seen yet)

        // ---- charge ----

        protected override float OwnerCharge(Player owner)
        {
            return MathHelper.Clamp(owner.GetModPlayer<StarfuryPlayer>().ChargeHits / (float)Math.Max(1, StarfuryTuning.MaxHits), 0f, 1f);
        }

        // Owner's client, the first hit of every swing.
        protected override void AddOwnerCharge(Player owner, float amount)
        {
            owner.GetModPlayer<StarfuryPlayer>().AddHit();
        }

        protected override ChargedBladeTrailStyle CreateTrailStyle() { return new StarfurySweepTrailStyle(); }
        protected override bool StabAvailable(Player owner) { return false; }
        protected override void OnStabImpacted(Player owner) { }

        // ---- sounds, dust and sparks ----

        protected override void FxPlaySwing(Vector2 position, float charge)
        {
            swungUp = !swungUp;
            StarfuryFx.PlaySwing(position, swungUp);
        }

        protected override void FxSwingDust(Vector2 tip, Vector2 motion, float charge)
        {
            StarfuryFx.SlashDust(Me.Center, tip);
        }

        protected override Vector3 SwingLight(float charge) { return new Vector3(0.9f, 0.75f, 0.35f); }

        protected override void FxHitSpark(Vector2 position, float charge)
        {
            StarfuryFx.HitSpark(position);
        }

        protected override void FxChargeHit(Vector2 tip) { }     // the charge effects run on every machine from TickVisuals
        protected override void FxCharged(Vector2 hand, Vector2 tip) { }
        protected override void FxPlayStabWindup(Vector2 position) { }
        protected override void FxStabImpact(Vector2 chest) { }
        protected override void FxSparkle(Vector2 hand, Vector2 tip) { }

        // ---- sync: the call serial rides behind the shared blade's own data ----

        public override void OnSpawn(IEntitySource source)
        {
            rightWasDown = Main.player[Projectile.owner].controlUseTile; // a button already held when the blade forms is not a fresh press
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write((byte)(callSerial & 255));
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            int serial = reader.ReadByte();
            if (!callSynced)
            {
                callSynced = true;
                seenSerial = serial;
            }
            else if (serial != seenSerial)
            {
                seenSerial = serial;
                StartCall();
            }
        }

        public override void AI()
        {
            if (IsMine)
                TryStartCall();
            base.AI();
        }

        // ---- the call (right click) ----

        protected override bool CustomPoseActive => calling;

        void StartCall()
        {
            calling = true;
            callTicks = 0;
            callFlash = 0f;
        }

        // Owner only: a fresh right press (not over the inventory, not on a chest or a door) once the strike is over starts the call, unless
        // the star cap is reached or the cooldown has not run out. A press during a strike is remembered a few ticks.
        void TryStartCall()
        {
            Player owner = Me;
            bool rightDown = owner.controlUseTile && !owner.mouseInterface && !owner.tileInteractionHappened;
            bool pressed = rightDown && !rightWasDown;
            rightWasDown = rightDown;
            if (pressed)
                callBuffer = Tune.StabBufferTicks;
            else if (callBuffer > 0)
                callBuffer--;
            if (callBuffer <= 0 || calling)
                return;
            if (InStrikePhase && StrikeProgress < 1f)
                return; // the strike finishes first

            StarfuryPlayer state = owner.GetModPlayer<StarfuryPlayer>();
            bool tooMany = owner.ownedProjectileCounts[ModContent.ProjectileType<StarfuryStarProjectile>()] >= StarfuryTuning.MaxStars;
            bool cooling = Main.GameUpdateCount - state.LastCallTick < (uint)StarfuryTuning.CallCooldownTicks;
            callBuffer = 0;
            if (tooMany || cooling)
                return;

            state.LastCallTick = Main.GameUpdateCount;
            callSerial = (callSerial + 1) & 255;
            Projectile.netUpdate = true;
            owner.ChangeDir(Main.MouseWorld.X >= owner.Center.X ? 1 : -1); // the call faces the cursor's side
            StartCall();
        }

        // The arm lifts from where it was to the raised pose with a cubic ease-out and kicks up a little when the star is born.
        protected override void CustomPose(Player owner, int customTicks, float startArm, float startTilt, out float worldArm, out float worldBlade)
        {
            callTicks = customTicks;
            callPosed = true;
            float lift = MathHelper.Clamp(customTicks / (float)Math.Max(1, StarfuryTuning.CallLiftTicks), 0f, 1f);
            float eased = 1f - (float)Math.Pow(1f - lift, 3);
            float arm = MathHelper.Lerp(startArm, MathHelper.ToRadians(StarfuryTuning.CallArmDeg), eased) - MathHelper.ToRadians(StarfuryTuning.CallKickDeg) * callFlash;
            float tilt = MathHelper.Lerp(startTilt, MathHelper.ToRadians(StarfuryTuning.CallTiltDeg), eased);
            worldArm = HeldSwordPose.ToWorld(Facing, arm);
            worldBlade = HeldSwordPose.ToWorld(Facing, arm + tilt);
            if (customTicks + 1 >= StarfuryTuning.CallTicks)
                calling = false; // the next tick is the ready pose, easing from here
        }

        // Every machine, every tick (not on a dedicated server), after the pose is set: the charge effects and the call effects.
        protected override void TickVisuals(ChargedBladePose pose)
        {
            callFlash = Math.Max(0f, callFlash - 1f / Math.Max(1, StarfuryTuning.FlashTicks));

            // The drawn charge rose by a hit (or a level): the same effects on every machine.
            int hits = (int)Math.Round(pose.Charge * Math.Max(1, StarfuryTuning.MaxHits));
            if (shownHits < 0)
                shownHits = hits;
            if (hits > shownHits)
            {
                int level = StarfuryTuning.LevelOf(hits);
                StarfuryFx.ChargeHit(pose.Tip, level);
                if (level > StarfuryTuning.LevelOf(shownHits))
                {
                    StarfuryFx.ChargeUp(pose.Tip, level);
                    StarfuryFx.PlayChargeUp(pose.Tip, level);
                }
            }
            shownHits = hits;
            if (pose.Charge > 0.02f && Main.rand.NextFloat() < 0.15f + 0.5f * pose.Charge)
                StarfuryFx.ChargeSparkle(pose.Hand, pose.Tip, StarfuryTuning.LevelOf(hits));

            if (callPosed)
            {
                callPosed = false;
                CallEffects(pose, hits);
            }
        }

        void CallEffects(ChargedBladePose pose, int hits)
        {
            int t = callTicks;
            if (t < StarfuryTuning.CallSpawnTick && t % 2 == 0)
                StarfuryFx.CallGather(pose.Tip);

            if (t == StarfuryTuning.CallSpawnTick)
            {
                callFlash = 1f;
                StarfuryFx.CallBurst(pose.Tip);
                StarfuryFx.PlayCall(pose.Tip);
                if (hits > 0)
                    StarfuryFx.ChargeRelease(pose.Tip, StarfuryTuning.LevelOf(hits));
                if (IsMine)
                    SpawnStar(pose.Tip);
            }
            else if (t > StarfuryTuning.CallSpawnTick && Main.rand.NextBool(3))
            {
                StarfuryFx.BladeSparkle(pose.Hand, pose.Tip);
            }
            if (t >= StarfuryTuning.CallSpawnTick)
                Lighting.AddLight(pose.Tip, 0.5f + 0.6f * callFlash, 0.4f + 0.5f * callFlash, 0.15f + 0.3f * callFlash);
        }

        // Owner only. The star is born at the blade tip (the sword points straight up) and hops on a small parabola to a point just in front
        // of the player, on the side they face (StarfuryStarProjectile.SolveToss); after that it keeps falling. Its generation is the sword's
        // charge level, and tossing it spends the whole charge.
        void SpawnStar(Vector2 tip)
        {
            StarfuryPlayer state = Me.GetModPlayer<StarfuryPlayer>();
            int level = StarfuryTuning.LevelOf(state.ChargeHits);
            state.ChargeHits = 0;
            Vector2 velocity = StarfuryStarProjectile.SolveToss(tip, Me, Facing);
            StarfuryStarProjectile.Spawn(Projectile.GetSource_FromThis(), tip, velocity, level, StarfuryStarProjectile.Mode.Toss,
                StarfuryTuning.CallBlockGraceTicks, Projectile.damage, Projectile.knockBack, Projectile.owner);
        }

        // ---- batting ----

        // Owner's client, every tick of the damaging part of a swing: a star that is falling (called or bounced, not already launched) and that the blade touches is batted.
        protected override void OnOwnerDamagingTick()
        {
            int starType = ModContent.ProjectileType<StarfuryStarProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (!other.active || other.owner != Projectile.owner || other.type != starType)
                    continue;
                StarfuryStarProjectile star = (StarfuryStarProjectile)other.ModProjectile;
                if (!star.CanBeBatted)
                    continue;
                Rectangle box = other.Hitbox;
                box.Inflate((int)StarfuryTuning.BatPadding, (int)StarfuryTuning.BatPadding);
                if (BladeTouchesBox(box, Tune.HitWidth * Projectile.scale))
                    Bat(other, star);
            }
        }

        // The hit star launches toward the bat direction as the next generation (one star: no copy).
        void Bat(Projectile starProjectile, StarfuryStarProjectile star)
        {
            star.Launch(BatDirection(starProjectile), star.Generation + 1, Projectile.damage, Projectile.knockBack);
        }

        // The enemy a bat sends the star at, or -1: the closest boss within BatTargetRange if there is one (bosses have priority),
        // otherwise the closest enemy. Only enemies a star can be sent at count.
        int ClosestEnemy(Projectile star)
        {
            int best = -1;
            float bestDistance = StarfuryTuning.BatTargetRange;
            int bestBoss = -1;
            float bestBossDistance = StarfuryTuning.BatTargetRange;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly || npc.dontTakeDamage || !npc.CanBeChasedBy(star))
                    continue;
                float distance = Vector2.Distance(Me.Center, npc.Center);
                if (distance < bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
                if (npc.boss && distance < bestBossDistance)
                {
                    bestBoss = i;
                    bestBossDistance = distance;
                }
            }
            return StarfuryTuning.BatPrefersBosses && bestBoss >= 0 ? bestBoss : best;
        }

        // A bat sends the star in a straight line at the enemy closest to the player; with none in range the old rule decides.
        Vector2 BatDirection(Projectile star)
        {
            int enemy = ClosestEnemy(star);
            if (enemy < 0)
                return LaunchDirection(star);
            return (Main.npc[enemy].Center - star.Center).SafeNormalize(LaunchDirection(star));
        }

        // The fallback when no enemy is in range: toward the cursor when the player faces the cursor's side; otherwise the star reflects off
        // the blade, by the angle it was hit at.
        Vector2 LaunchDirection(Projectile star)
        {
            Vector2 fallback = Vector2.UnitX * Facing;
            bool cursorOnFacingSide = (Main.MouseWorld.X >= Me.Center.X ? 1 : -1) == Facing;
            if (cursorOnFacingSide)
                return (Main.MouseWorld - star.Center).SafeNormalize(fallback);

            Vector2 velocity = star.velocity;
            if (velocity.LengthSquared() < 0.25f)
                return (star.Center - Me.Center).SafeNormalize(fallback); // a star hanging still: push it away from the player
            Vector2 blade = Projectile.rotation.ToRotationVector2();
            Vector2 normal = new Vector2(-blade.Y, blade.X);
            Vector2 reflected = velocity - 2f * Vector2.Dot(velocity, normal) * normal;
            return reflected.SafeNormalize(fallback);
        }

        // ---- drawing: the glow and the charge halo under the sword (which the shared blade draws under the hand) ----

        protected override void QueueBehindHandGlow(ref PlayerDrawSet drawInfo, Texture2D texture, ChargedBladePose pose)
        {
            Vector2 position = pose.SpritePosition - Main.screenPosition;
            bool flipped = (pose.Effects & SpriteEffects.FlipHorizontally) != 0;

            // The charge: a halo in the color of the star the sword will toss, stronger with every hit and pulsing. It is drawn around the CENTER of the
            // blade sprite (not the hilt), so it swells outward evenly instead of stretching toward the tip.
            if (pose.Charge > 0.02f)
            {
                int hits = (int)Math.Round(pose.Charge * Math.Max(1, StarfuryTuning.MaxHits));
                Color chargeColor = StarfuryTuning.GenerationColor(StarfuryTuning.LevelOf(hits));
                float pulse = 0.8f + 0.2f * (float)Math.Sin(pose.Ticks * 0.4f);
                Vector2 hiltToCenter = new Vector2(flipped ? -texture.Width * 0.5f : texture.Width * 0.5f, -texture.Height * 0.5f);
                Vector2 centerPosition = position + (hiltToCenter * pose.Scale).RotatedBy(pose.SpriteRotation);
                Vector2 centerOrigin = texture.Size() * 0.5f;
                drawInfo.DrawDataCache.Add(new DrawData(texture, centerPosition, null, chargeColor * (0.6f * pose.Charge * pulse), pose.SpriteRotation, centerOrigin,
                    pose.Scale * (1.35f + 0.15f * pose.Charge), pose.Effects, 0));
                drawInfo.DrawDataCache.Add(new DrawData(texture, centerPosition, null, chargeColor * (0.5f * pose.Charge * pulse), pose.SpriteRotation, centerOrigin,
                    pose.Scale * 1.15f, pose.Effects, 0));
            }

            // Glow: steady while the sword is out, flaring when the star is called.
            float glow = 0.25f + callFlash;
            drawInfo.DrawDataCache.Add(new DrawData(texture, position, null, StarfuryTuning.PinkColor * (0.5f * glow), pose.SpriteRotation, pose.SpriteOrigin,
                pose.Scale * (1.2f + 0.2f * callFlash), pose.Effects, 0));
            drawInfo.DrawDataCache.Add(new DrawData(texture, position, null, StarfuryTuning.GoldColor * (0.6f * glow), pose.SpriteRotation, pose.SpriteOrigin,
                pose.Scale * (1.08f + 0.1f * callFlash), pose.Effects, 0));
        }
    }
}
