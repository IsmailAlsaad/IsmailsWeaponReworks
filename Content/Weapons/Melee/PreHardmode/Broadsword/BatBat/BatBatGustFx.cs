using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>Vanilla dust, sounds and gore plus Common/Sparks of the Bat Bat's gust. Every machine calls these for itself; nothing here is synced.</summary>
    public static class BatBatGustFx
    {
        // The gust is born (every machine): a heavy whoosh, a short camera shake and a burst of tinted clouds thrown along the aim.
        public static void Born(Vector2 center, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = BatBatTuning.GustSoundVolume, Pitch = -0.6f, PitchVariance = 0.1f }, center);
            SoundEngine.PlaySound(SoundID.Item32 with { Volume = BatBatTuning.GustSoundVolume * 0.6f, Pitch = -0.2f, PitchVariance = 0.1f }, center);
            CameraShake.Punch(center, BatBatTuning.GustShake, BatBatTuning.GustShakeFrames, "BatBatGustPunch");

            Vector2 side = new Vector2(-direction.Y, direction.X);
            for (int i = 0; i < BatBatTuning.CloudBurstCount; i++)
            {
                float across = Main.rand.NextFloat(-1f, 1f);
                Vector2 spot = center + side * (across * BatBatTuning.CloudBurstSpreadPx) + direction * Main.rand.NextFloat(-10f, 20f);
                Vector2 velocity = direction.RotatedBy(across * 0.5f) * (Main.rand.NextFloat(0.4f, 1f) * BatBatTuning.CloudBurstSpeed);
                Cloud(spot, velocity);
            }
        }

        // One wind streak on the arc, running ahead along the aim.
        public static void Streak(Vector2 point, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            Vector2 velocity = direction.RotatedByRandom(MathHelper.ToRadians(BatBatTuning.StreakSpreadDeg)) * Main.rand.NextFloat(BatBatTuning.StreakSpeedMin, BatBatTuning.StreakSpeedMax);
            Sparks.Spawn<BatBatGustStreakStyle>(point, velocity, BatBatTuning.StreakColor);
        }

        // Vanilla smoke (tinted) and cloud dust on the arc, drifting along the aim and a little outward.
        public static void Puff(Vector2 point, Vector2 outward, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            Vector2 velocity = direction * Main.rand.NextFloat(1f, 3f) + outward * Main.rand.NextFloat(0.3f, 1.2f);
            Dust smoke = Dust.NewDustPerfect(point, DustID.Smoke, velocity, 120, BatBatTuning.GustSmokeColor, Main.rand.NextFloat(1f, 1.7f));
            smoke.noGravity = true;
            if (Main.rand.NextBool(2))
            {
                Dust cloud = Dust.NewDustPerfect(point, DustID.UnholyWater, velocity * 0.7f, 100, default, Main.rand.NextFloat(0.9f, 1.5f));
                cloud.noGravity = true;
            }
        }

        // One tinted cloud (BatBatCloudGore1-3, the shared Common/CloudGore).
        public static void Cloud(Vector2 spot, Vector2 velocity)
        {
            if (Main.dedServ)
                return;
            float scale = Main.rand.NextFloat(BatBatTuning.CloudScaleMin, BatBatTuning.CloudScaleMax);
            Gore gore = Gore.NewGorePerfect(new EntitySource_Misc("BatBatGust"), spot + new Vector2(-8f, -8f), velocity, CloudGoreType(), scale);
            gore.alpha = Main.rand.Next(BatBatTuning.CloudStartAlphaMin, System.Math.Max(BatBatTuning.CloudStartAlphaMin + 1, BatBatTuning.CloudStartAlphaMax));
            gore.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
        }

        // An enemy is caught by the gust: smoke and a few clouds thrown on along the aim.
        public static void Hit(Vector2 contact, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 8; i++)
            {
                Vector2 velocity = direction.RotatedByRandom(0.8) * Main.rand.NextFloat(2f, 6f);
                Dust smoke = Dust.NewDustPerfect(contact, DustID.Smoke, velocity, 110, BatBatTuning.GustSmokeColor, Main.rand.NextFloat(1f, 1.8f));
                smoke.noGravity = true;
            }
            for (int i = 0; i < 3; i++)
                Cloud(contact, direction.RotatedByRandom(0.6) * Main.rand.NextFloat(1.5f, 4f));
        }

        // One of the three vanilla chimney smoke looks (see BatBatCloudGore).
        static int CloudGoreType()
        {
            switch (Main.rand.Next(3))
            {
                case 0: return ModContent.GoreType<BatBatCloudGore1>();
                case 1: return ModContent.GoreType<BatBatCloudGore2>();
                default: return ModContent.GoreType<BatBatCloudGore3>();
            }
        }
    }
}