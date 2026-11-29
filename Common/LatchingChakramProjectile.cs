using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>The numbers every latching chakram needs (ticks: 60 = 1 second). A weapon forwards its own Tuning class to this, like IChargedBladeTuning.</summary>
    public interface IChakramTuning
    {
        int HitCooldownTicks { get; }           // the same enemy can be hit again after this long (in flight)
        float ThrowSpeed { get; }
        float BrakeDistance { get; }
        float BrakeMinSpeed { get; }
        float ReturnAcceleration { get; }
        float ReturnDrag { get; }
        float ReturnMaxSpeed { get; }
        float CatchDistance { get; }
        int FlightMaxTicks { get; }             // safety net: a chakram that never gets back is removed
        float SpinSpeed { get; }
        int BurstFirstDelayTicks { get; }       // the ring it spits while it flies: first one after this many ticks, then every BurstIntervalTicks
        int BurstIntervalTicks { get; }
        int LatchTicks { get; }
        int ShredIntervalTicks { get; }
        float ShredDamageMultiplier { get; }
        float LatchSpinMaxMultiplier { get; }
        int ExplosionCount { get; }             // size of one explosion ring (the second ring is turned half a step)
        int ExplosionSecondDelayTicks { get; }
        int AfterimageTicks { get; }
        Color GlowColor { get; }
    }

    /// <summary>
    /// A chakram that flies out to a fixed range (or until a block) and back to the player in a smooth force-based arc, spitting a ring of things
    /// every BurstIntervalTicks. The first enemy it hits in flight makes it latch on: it sticks to the enemy at the point where it touched it, spins and
    /// shreds it, and when the latch ends (or the enemy dies) it explodes into two rings. What a ring IS (stingers, candies) and every dust and sound
    /// belong to the weapon: it overrides SpawnRing and the Fx hooks. Moved here from the Thorn Chakram when the Fruitcake Chakram needed the same thing.
    /// ai[0] = phase (0 outbound, 1 returning, 2 latched, 3 spent).
    /// ai[1] = outbound/returning: range in pixels; latched: index of the enemy it sits on, plus (distance of the contact point from the enemy's center) / 1024 as the fraction.
    /// ai[2] = outbound/returning: distance flown (every machine adds its own, only the owner decides the turn); latched: angle of the contact point seen from the enemy's center.
    /// localAI[1] = spin direction, localAI[2] = age in ticks. The latch timer is the field latchTicks.
    /// MULTIPLAYER: the owner's client decides the throw, the turn, a block hit, every ring spawn (normal spawned projectiles, synced by
    /// tModLoader), the latch (OnHitNPC only runs there) and the explosion. The phase, the enemy and the side are synced through netUpdate;
    /// every machine then follows the enemy on its own copy and runs the same spin, dust and sound. The explosion flags the chakram Spent
    /// (synced) and every machine shows it and removes its own copy a few ticks later. Other machines' hit sparks come from RemoteHitTracker.
    /// </summary>
    public abstract class LatchingChakramProjectile : ModProjectile
    {
        protected abstract IChakramTuning Tune { get; }

        /// <summary>The weapon's own art, or null to use the vanilla texture.</summary>
        protected abstract Asset<Texture2D> Art { get; }

        /// <summary>
        /// Owner's client only: spawn one ring around the chakram. explosion = false is a ring spat in flight, true is one of the two rings of the final
        /// explosion. angleOffset turns the ring (the second explosion ring is turned half a step). ignoreNpc is the enemy that was just shredded (-1 = none):
        /// the rings of the explosion must never hurt it. Use RingDirection for the direction of ring member i.
        /// </summary>
        protected abstract void SpawnRing(bool explosion, float angleOffset, int ignoreNpc);

        /// <summary>The light it gives off (RGB, 0 to 1): in flight, or latched with t = 0 at the start of the latch up to 1 at its end.</summary>
        protected abstract Vector3 LightColor(bool latched, float t);

        protected abstract void FxTrail(Vector2 center, Vector2 velocity, float scale);
        protected abstract void FxCatch(Vector2 position);
        protected abstract void FxLatch(Vector2 position);
        protected abstract void FxShred(Vector2 center, int count);
        protected abstract void FxShredSound(Vector2 position, float spinT);
        protected abstract void FxExplosion(Vector2 center);
        protected abstract void FxBlockHit(Vector2 position);
        protected abstract void FxHit(Vector2 position);

        /// <summary>Every machine, on the tick a ring is spat in flight (the owner spawns it right after). Nothing by default.</summary>
        protected virtual void FxBurstTick(Vector2 center)
        {
        }

        /// <summary>Direction of member i of a ring of 'count': equally spaced, turning with the chakram.</summary>
        protected Vector2 RingDirection(int i, int count, float angleOffset)
        {
            return (Projectile.rotation + angleOffset + MathHelper.TwoPi * i / count).ToRotationVector2();
        }

        enum Phase { Outbound = 0, Returning = 1, Latched = 2, Spent = 3 }

        Phase CurrentPhase => (Phase)(int)Projectile.ai[0];
        bool InFlight => CurrentPhase == Phase.Outbound || CurrentPhase == Phase.Returning;

        Vector2 sweepStart;          // center at the start of this tick, for swept hit tests
        RemoteHitTracker hitTracker; // other machines only
        int latchTicks;              // ticks since the latch began on this machine (the owner's copy decides when it ends)
        int spentTicks;              // ticks since this machine saw the explosion (times the second ring)
        AfterimageTrail afterimages; // visual only, never synced
        bool latchEffectPlayed;      // visual only

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = Tune.HitCooldownTicks;
        }

        // A spent chakram is only waiting for every machine to remove its copy.
        public override bool? CanDamage()
        {
            return CurrentPhase == Phase.Spent ? false : (bool?)null;
        }

        // While it shreds, every hit is a small one and does not knock the enemy off the chakram.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (CurrentPhase == Phase.Latched)
            {
                modifiers.SourceDamage *= Tune.ShredDamageMultiplier;
                modifiers.DisableKnockback();
            }
        }

        // Swept while it flies, so a fast chakram cannot skip over an enemy; while latched the plain hitbox is used.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (CurrentPhase == Phase.Latched)
                return null;
            Vector2 half = Projectile.Size * 0.5f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft() - half, targetHitbox.Size() + Projectile.Size, sweepStart, Projectile.Center);
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            bool isOwner = Projectile.owner == Main.myPlayer;
            Phase phase = CurrentPhase;

            if (phase == Phase.Spent)
            {
                // The first ring was spawned by Explode. Every machine counts its own ticks: the owner spawns the second ring (turned half
                // a step) when the delay is up, everyone shows the explosion again, and then every machine removes its own copy.
                if (spentTicks == 0)
                    FxExplosion(Projectile.Center);
                if (spentTicks == Tune.ExplosionSecondDelayTicks)
                {
                    if (isOwner)
                        SpawnRing(true, MathHelper.Pi / Math.Max(1, Tune.ExplosionCount), (int)Projectile.ai[1]);
                    FxExplosion(Projectile.Center);
                }
                if (++spentTicks > Tune.ExplosionSecondDelayTicks)
                    Projectile.Kill(); // every machine removes its own copy
                return;
            }

            if (!isOwner)
                RemoteHitSparks(phase); // needs last tick's sweepStart, so it runs first
            sweepStart = Projectile.Center;
            Projectile.tileCollide = phase == Phase.Outbound; // only the way out stops at blocks
            Projectile.timeLeft = Math.Max(Projectile.timeLeft, 60);

            if (++Projectile.localAI[2] > Tune.FlightMaxTicks)
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.localAI[1] == 0f)
                Projectile.localAI[1] = Projectile.velocity.X >= 0f ? 1f : -1f;

            if (phase == Phase.Latched)
            {
                AiLatched(isOwner);
                return;
            }

            Projectile.rotation += Tune.SpinSpeed * Projectile.localAI[1];
            Lighting.AddLight(Projectile.Center, LightColor(false, 0f));
            if (Main.rand.NextBool(3))
                FxTrail(Projectile.Center, Projectile.velocity, 1f);

            if (phase == Phase.Outbound)
            {
                if (BoomerangFlight.StepOutbound(Projectile, Projectile.ai[1], Tune.ThrowSpeed, Tune.BrakeDistance, Tune.BrakeMinSpeed) && isOwner)
                    BeginReturn();
            }
            else if (BoomerangFlight.StepForceReturn(Projectile, owner, Tune.ReturnAcceleration, Tune.ReturnMaxSpeed, Tune.ReturnDrag, Tune.CatchDistance))
            {
                FxCatch(Projectile.Center); // every machine catches its own copy
                Projectile.Kill();
                return;
            }

            AiBursts(isOwner);
        }

        // Owner only.
        void BeginReturn()
        {
            Projectile.ai[0] = (float)Phase.Returning;
            Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length); // enemies can be hit again on the way back
            Projectile.netUpdate = true;
        }

        // Latched: it sits on the enemy (on the side it came from), spinning faster and faster, shredding it every ShredIntervalTicks.
        // When the time is up, or the enemy is gone, the owner's client makes it explode.
        void AiLatched(bool isOwner)
        {
            Projectile.tileCollide = false;
            Projectile.velocity = Vector2.Zero;

            latchTicks++;
            float t = MathHelper.Clamp(latchTicks / (float)Tune.LatchTicks, 0f, 1f);
            Projectile.localNPCHitCooldown = (int)MathHelper.Lerp(Tune.ShredIntervalTicks, Tune.ShredIntervalTicks * 3f, t);
            Projectile.rotation += Tune.SpinSpeed * MathHelper.Lerp(Tune.LatchSpinMaxMultiplier, 0f, t) * Projectile.localAI[1];
            Lighting.AddLight(Projectile.Center, LightColor(true, t));

            if (!latchEffectPlayed)
            {
                latchEffectPlayed = true;
                FxLatch(Projectile.Center);
            }

            int index = (int)Projectile.ai[1];
            NPC npc = index >= 0 && index < Main.maxNPCs ? Main.npc[index] : null;
            if (npc == null || !npc.active)
            {
                if (isOwner)
                    Explode(); // the enemy died (or vanished): no reason to wait
                return;
            }

            Projectile.Center = npc.Center + LatchOffsetVector();

            if (latchTicks % Tune.ShredIntervalTicks == 0)
            {
                FxShred(Projectile.Center, 3 + (int)(4f * t));
                FxShredSound(Projectile.Center, t);
            }

            if (isOwner && latchTicks >= Tune.LatchTicks)
                Explode();
        }

        // Where it sits on the enemy, relative to the enemy's center: the point where it touched it (see OnHitNPC for the encoding).
        Vector2 LatchOffsetVector()
        {
            float length = (Projectile.ai[1] - (int)Projectile.ai[1]) * 1024f;
            return Projectile.ai[2].ToRotationVector2() * length;
        }

        // Every machine counts the interval and shows its tick; only the owner's client spawns the ring.
        void AiBursts(bool isOwner)
        {
            int age = (int)Projectile.localAI[2];
            if (age < Tune.BurstFirstDelayTicks || (age - Tune.BurstFirstDelayTicks) % Tune.BurstIntervalTicks != 0)
                return;
            FxBurstTick(Projectile.Center);
            if (isOwner)
                SpawnRing(false, 0f, -1);
        }

        // Owner's client: the latch is over. The chakram is flagged Spent (synced) instead of being killed on the spot, so every machine
        // shows the explosion and removes its own copy a few ticks later.
        void Explode()
        {
            if (CurrentPhase == Phase.Spent)
                return;
            SpawnRing(true, 0f, (int)Projectile.ai[1]); // never hurts the enemy it just shredded
            Projectile.ai[0] = (float)Phase.Spent;
            Projectile.velocity = Vector2.Zero;
            Projectile.netUpdate = true;
        }

        // A block ends the way out and turns it back.
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.owner == Main.myPlayer && CurrentPhase == Phase.Outbound)
            {
                FxBlockHit(Projectile.Center);
                BeginReturn();
            }
            return false; // never die on a tile
        }

        // Owner's client only. The first enemy it hits in flight makes it latch on. It must not be moved or killed here: the new phase
        // is flagged (synced) and every machine then follows the enemy itself.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;

            if (InFlight)
            {
                // It latches on where it touched the enemy. The offset from the enemy's center is synced as ai[1] = enemy index + length / 1024
                // (the fraction) and ai[2] = angle, so every machine puts the chakram at the same spot of the enemy.
                Vector2 offset = Contact.EntryPoint(sweepStart, Projectile.Center, target.Hitbox) - target.Center;
                float length = Math.Min(offset.Length(), 1000f);
                Projectile.ai[0] = (float)Phase.Latched;
                Projectile.ai[1] = target.whoAmI + length / 1024f;
                Projectile.ai[2] = length > 0.01f ? offset.ToRotation() : 0f;
                Projectile.localNPCHitCooldown = Tune.ShredIntervalTicks;
                Projectile.localNPCImmunity[target.whoAmI] = Tune.ShredIntervalTicks;
                Projectile.netUpdate = true;
            }
            FxHit(target.Center);
        }

        void RemoteHitSparks(Phase phase)
        {
            if (Main.dedServ || sweepStart == Vector2.Zero)
                return;
            hitTracker ??= new RemoteHitTracker();
            // While latched the segment id changes every shred interval, so each shred sparks once, like the owner's hits.
            int segment = phase == Phase.Latched ? 10 + latchTicks / Math.Max(1, Tune.ShredIntervalTicks) : (int)phase;
            hitTracker.Update(Projectile, segment, npc => FxHit(npc.Center));
        }

        // One afterimage per tick while it flies (visual only, never synced). OnKill hands the trail to DetachedTrails, so the
        // leftovers fade out on their own when the chakram is caught, explodes or dies.
        public override void PostAI()
        {
            if (Main.dedServ || !Projectile.active)
                return;
            afterimages ??= AfterimageTrail.Sprite(Art?.Value ?? TextureAssets.Projectile[Type].Value, Tune.AfterimageTicks, 0.7f);
            afterimages.Tick();
            if (InFlight)
                afterimages.Add(Projectile.Center, Projectile.rotation, 1f, Tune.GlowColor * 0.45f);
        }

        public override void OnKill(int timeLeft)
        {
            DetachedTrails.Hand(afterimages);
            afterimages = null;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (CurrentPhase == Phase.Spent)
                return false;

            Texture2D texture = Art?.Value ?? TextureAssets.Projectile[Type].Value;
            Vector2 origin = texture.Size() * 0.5f;
            Color glow = Tune.GlowColor;
            bool latched = CurrentPhase == Phase.Latched;
            float t = latched ? MathHelper.Clamp(latchTicks / (float)Tune.LatchTicks, 0f, 1f) : 0f;

            afterimages?.Draw();

            // Spin blur: faint copies trailing behind in rotation, longer the faster it spins.
            float spinStep = Tune.SpinSpeed * MathHelper.Lerp(1f, Tune.LatchSpinMaxMultiplier, t) * Projectile.localAI[1];
            Vector2 position = Projectile.Center - Main.screenPosition;
            for (int i = 3; i >= 1; i--)
                Main.EntitySpriteDraw(texture, position, null, glow * (0.18f + 0.1f * t), Projectile.rotation - spinStep * i * 0.6f, origin, 1f, SpriteEffects.None, 0);

            Main.EntitySpriteDraw(texture, position, null, glow * (0.4f + 0.3f * t), Projectile.rotation, origin, latched ? 1.2f + 0.2f * t : 1.15f, SpriteEffects.None, 0); // halo
            Main.EntitySpriteDraw(texture, position, null, Color.Lerp(lightColor, Color.White, 0.5f), Projectile.rotation, origin, 1f, SpriteEffects.None, 0);
            return false;
        }
    }
}