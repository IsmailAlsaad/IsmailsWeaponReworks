using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.ThornChakram
{
    /// <summary>
    /// The thrown Thorn Chakram: out to a fixed range (or until a block), then back to the player in a smooth force-based arc, spitting a
    /// ring of 8 stingers from its outer circle every BurstIntervalTicks. The first enemy it hits makes it latch on: it sticks to the enemy,
    /// spins faster and faster and shreds it, and when the latch ends (or the enemy dies) it explodes into two rings of 8 piercing stingers.
    /// The flight, the latch and the explosion are LatchingChakramProjectile (Common/); this class is what is special about the Thorn Chakram:
    /// the stingers (ThornChakramStingerProjectile), its art, its dust and its sounds. The ai layout is described in the base class.
    /// MULTIPLAYER: see the base class; the stingers are normal projectiles spawned by the owner's client.
    /// </summary>
    public class ThornChakramProjectile : LatchingChakramProjectile
    {
        // Vanilla art until a ThornChakramProjectile.png exists next to this file.
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ThornChakram;

        static Asset<Texture2D> art;

        readonly ThornChakramTune tune = new ThornChakramTune();

        protected override IChakramTuning Tune => tune;

        protected override Asset<Texture2D> Art => art;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            ModContent.RequestIfExists<Texture2D>("IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Boomerangs/ThornChakram/ThornChakramProjectile", out art);
        }

        public override void Unload()
        {
            art = null;
        }

        // Owner's client: a ring of stingers around the circle. A ring spat in flight starts on the outer circle and flies straight outward; the ring turns
        // with the chakram, so the stingers leave from where its blades are. The explosion's rings start in the middle, pierce and skip the shredded enemy.
        protected override void SpawnRing(bool explosion, float angleOffset, int ignoreNpc)
        {
            int count = explosion ? ThornChakramTuning.ExplosionCount : ThornChakramTuning.BurstCount;
            float radius = explosion ? 0f : ThornChakramTuning.BurstRadius;
            float speed = explosion ? ThornChakramTuning.ExplosionSpeed : ThornChakramTuning.BurstSpeed;
            int lifeTicks = explosion ? ThornChakramTuning.ExplosionStingerLifeTicks : ThornChakramTuning.BurstStingerLifeTicks;
            float damageMultiplier = explosion ? ThornChakramTuning.ExplosionDamageMultiplier : ThornChakramTuning.BurstDamageMultiplier;
            bool piercing = explosion;

            int damage = Math.Max(1, (int)(Projectile.damage * damageMultiplier));
            int type = ModContent.ProjectileType<ThornChakramStingerProjectile>();
            for (int i = 0; i < count; i++)
            {
                Vector2 direction = RingDirection(i, count, angleOffset);
                // ai[0]: 1 = piercing, ai[1]: life in ticks, ai[2]: 2 * (index of the one enemy it must not hurt + 1) + 1 if this one plays the burst sound (one per ring)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + direction * radius, direction * speed, type, damage, Projectile.knockBack,
                    Projectile.owner, piercing ? 1f : 0f, lifeTicks, (i == 0 ? 1f : 0f) + 2f * (ignoreNpc + 1));
            }
        }

        protected override Vector3 LightColor(bool latched, float t)
        {
            return latched ? new Vector3(0.15f + 0.2f * t, 0.45f + 0.2f * t, 0.15f) : new Vector3(0.1f, 0.35f, 0.1f);
        }

        protected override void FxTrail(Vector2 center, Vector2 velocity, float scale)
        {
            ThornChakramFx.Trail(center, velocity, scale);
        }

        protected override void FxCatch(Vector2 position)
        {
            ThornChakramFx.Catch(position);
        }

        protected override void FxLatch(Vector2 position)
        {
            ThornChakramFx.PlayLatch(position);
            ThornChakramFx.Puff(position, 10, 3.5f, 1.2f);
        }

        protected override void FxShred(Vector2 center, int count)
        {
            ThornChakramFx.Shred(center, count);
        }

        protected override void FxShredSound(Vector2 position, float spinT)
        {
            ThornChakramFx.PlayShred(position, spinT);
        }

        protected override void FxExplosion(Vector2 center)
        {
            ThornChakramFx.PlayExplosion(center);
            ThornChakramFx.Puff(center, 28, 6f, 1.5f);
            ThornChakramFx.Ring(center, 24, 12f, 6f);
            ThornChakramFx.Ring(center, 16, 30f, 3f);
        }

        protected override void FxBlockHit(Vector2 position)
        {
            ThornChakramFx.Puff(position, 6, 3f, 1f);
        }

        protected override void FxHit(Vector2 position)
        {
            ThornChakramFx.Shred(position, 2);
        }
    }
}
