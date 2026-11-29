using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.CandyCaneSword;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.FruitcakeChakram
{
    /// <summary>All dust and sound for the Fruitcake Chakram (vanilla dust and sounds only), in the four candy colors. No camera shake.</summary>
    public static class FruitcakeChakramFx
    {
        static int CandyDust()
        {
            return CandyKinds.DustOf((CandyKind)Main.rand.Next(4));
        }

        public static void Puff(Vector2 center, int count, float speed, float scale)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustPerfect(center, CandyDust(), Main.rand.NextVector2Circular(speed, speed), 0, default, scale * Main.rand.NextFloat(0.8f, 1.3f));
                dust.noGravity = true;
            }
        }

        public static void Ring(Vector2 center, int count, float radius, float outwardSpeed)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < count; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / count).ToRotationVector2();
                Dust dust = Dust.NewDustPerfect(center + direction * radius, CandyDust(), direction * outwardSpeed, 0, default, 1.2f);
                dust.noGravity = true;
            }
        }

        // A single sparkle left behind a moving thing.
        public static void Trail(Vector2 center, Vector2 velocity, float scale)
        {
            if (Main.dedServ)
                return;
            Dust dust = Dust.NewDustPerfect(center, CandyDust(), velocity * -0.1f + Main.rand.NextVector2Circular(1f, 1f), 0, default, scale);
            dust.noGravity = true;
        }

        // The shredding: candy-colored bits flying off the enemy.
        public static void Shred(Vector2 center, int count)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < count; i++)
            {
                int type = Main.rand.NextBool(3) ? DustID.WhiteTorch : CandyDust();
                Dust dust = Dust.NewDustPerfect(center, type, Main.rand.NextVector2Circular(5f, 5f), 0, default, Main.rand.NextFloat(0.9f, 1.4f));
                dust.noGravity = Main.rand.NextBool(2);
            }
        }

        public static void Catch(Vector2 position)
        {
            Puff(position, 6, 2.5f, 1f);
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item25 with { Volume = 0.4f, Pitch = -0.2f, MaxInstances = 2 }, position);
        }

        // A ring of candies leaves the chakram (every machine, on the same tick as the owner's spawn).
        public static void PlayBurst(Vector2 position)
        {
            if (Main.dedServ)
                return;
            Ring(position, FruitcakeChakramTuning.RingDustCount, 14f, 2.5f);
            SoundEngine.PlaySound(SoundID.Item25 with { Volume = FruitcakeChakramTuning.RingSoundVolume, Pitch = 0.5f, PitchVariance = 0.2f, MaxInstances = 2 }, position);
        }

        public static void PlayLatch(Vector2 position)
        {
            if (Main.dedServ)
                return;
        }

        // spinT: 0 at the start of the latch, 1 at the end.
        public static void PlayShred(Vector2 position, float spinT)
        {
            if (Main.dedServ)
                return;
        }

        public static void PlayExplosion(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = 0.2f, PitchVariance = 0.2f }, position);
        }
    }
}