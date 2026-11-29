using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.CandyCaneSword;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.FruitcakeChakram
{
    /// <summary>
    /// The thrown Fruitcake Chakram: exactly the Thorn Chakram (LatchingChakramProjectile in Common/: fixed range, force-based return, latches onto the first
    /// enemy it hits, shreds it, explodes), but the rings it spits and the two rings of its explosion are the Candy Cane Sword's candies. Each candy gets
    /// a random kind from CandyKinds.Pick (so it behaves as a red, green, blue or yellow candy) and a random vanilla fruit as its sprite (FruitSprites).
    /// A candy does not hurt an enemy by itself: a red one goes off, a blue one sticks and ticks, green and yellow are picked up (see CandyProjectile).
    /// MULTIPLAYER: the owner's client rolls kind and fruit and spawns the candies (normal projectiles, kind and fruit in the spawn ai); everything else is the
    /// base class and CandyProjectile as they are. No custom packets.
    /// </summary>
    public class FruitcakeChakramProjectile : LatchingChakramProjectile
    {
        // Vanilla art until a FruitcakeChakramProjectile.png exists next to this file.
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FruitcakeChakram;

        static Asset<Texture2D> art;

        readonly FruitcakeChakramTune tune = new FruitcakeChakramTune();

        protected override IChakramTuning Tune => tune;

        protected override Asset<Texture2D> Art => art;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            ModContent.RequestIfExists<Texture2D>("IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Boomerangs/FruitcakeChakram/FruitcakeChakramProjectile", out art);
        }

        public override void Unload()
        {
            art = null;
        }

        // Owner's client: a ring of candies. A ring spat in flight starts on the outer circle and leaves outward; the explosion's rings start in the middle and
        // never hurt the enemy that was shredded (the red and blue candies of those rings ignore it for their whole life). After the launch a candy is an
        // ordinary candy: gravity, bounces, lifetime, pickup.
        protected override void SpawnRing(bool explosion, float angleOffset, int ignoreNpc)
        {
            int count = explosion ? FruitcakeChakramTuning.ExplosionCount : FruitcakeChakramTuning.BurstCount;
            float radius = explosion ? 0f : FruitcakeChakramTuning.BurstRadius;
            float speed = explosion ? FruitcakeChakramTuning.ExplosionSpeed : FruitcakeChakramTuning.BurstSpeed;
            float damageMultiplier = explosion ? FruitcakeChakramTuning.ExplosionDamageMultiplier : FruitcakeChakramTuning.BurstDamageMultiplier;

            Player owner = Main.player[Projectile.owner];
            int damage = Math.Max(1, (int)(Projectile.damage * damageMultiplier));
            CandyProjectile.EnforceFruitCap(owner, count, FruitcakeChakramTuning.MaxFruits); // at most MaxFruits fruit candies: the oldest fruit candies break to make room
            CandyProjectile.EnforceCap(owner, count); // and the overall candy cap (shared with the Candy Cane Sword)

            int pickups = 0;
            for (int i = 0; i < count; i++)
            {
                Vector2 direction = RingDirection(i, count, angleOffset);
                CandyKind kind = RollKind(owner, ref pickups);
                CandyProjectile.SpawnFruit(Projectile.GetSource_FromThis(), owner, Projectile.Center + direction * radius, direction * speed, damage, kind,
                    FruitSprites.RandomIndex(), ignoreNpc, FruitcakeChakramTuning.SourceIgnoreTicks);
            }
        }

        // A random candy kind, but a ring holds at most MaxPickupsPerRing green / yellow ones: the rest become red or blue.
        static CandyKind RollKind(Player owner, ref int pickups)
        {
            CandyKind kind = CandyKinds.Pick(owner);
            if (!CandyKinds.IsPickup(kind))
                return kind;
            if (pickups < FruitcakeChakramTuning.MaxPickupsPerRing)
            {
                pickups++;
                return kind;
            }
            return CandyCaneSwordTuning.BlueEnabled && Main.rand.NextBool() ? CandyKind.Blue : CandyKind.Red;
        }

        protected override Vector3 LightColor(bool latched, float t)
        {
            return latched ? new Vector3(0.45f + 0.2f * t, 0.2f, 0.15f) : new Vector3(0.4f, 0.18f, 0.12f);
        }

        protected override void FxTrail(Vector2 center, Vector2 velocity, float scale)
        {
            FruitcakeChakramFx.Trail(center, velocity, scale);
        }

        protected override void FxCatch(Vector2 position)
        {
            FruitcakeChakramFx.Catch(position);
        }

        protected override void FxLatch(Vector2 position)
        {
            FruitcakeChakramFx.PlayLatch(position);
            FruitcakeChakramFx.Puff(position, 10, 3.5f, 1.2f);
        }

        protected override void FxShred(Vector2 center, int count)
        {
            FruitcakeChakramFx.Shred(center, count);
        }

        protected override void FxShredSound(Vector2 position, float spinT)
        {
            FruitcakeChakramFx.PlayShred(position, spinT);
        }

        protected override void FxExplosion(Vector2 center)
        {
            FruitcakeChakramFx.PlayExplosion(center);
            FruitcakeChakramFx.Puff(center, 28, 6f, 1.5f);
            FruitcakeChakramFx.Ring(center, 24, 12f, 6f);
            FruitcakeChakramFx.Ring(center, 16, 30f, 3f);
        }

        protected override void FxBlockHit(Vector2 position)
        {
            FruitcakeChakramFx.Puff(position, 6, 3f, 1f);
        }

        protected override void FxHit(Vector2 position)
        {
            FruitcakeChakramFx.Shred(position, 2);
        }

        // The candy rings are spat on this tick (the owner spawns them right after): a dust ring and a chime on every machine.
        protected override void FxBurstTick(Vector2 center)
        {
            FruitcakeChakramFx.PlayBurst(center);
        }
    }
}