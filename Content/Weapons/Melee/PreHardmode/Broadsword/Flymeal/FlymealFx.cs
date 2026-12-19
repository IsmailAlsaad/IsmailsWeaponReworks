using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// Every dust and sound of the Flymeal rework (vanilla dust and sounds only). Every machine calls these for the same event; all of it is
    /// visual, nothing here is synced.
    /// </summary>
    public static class FlymealFx
    {
        public static void PlaySwing(Vector2 position, bool up)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.8f, Pitch = up ? 0.1f : -0.1f, PitchVariance = 0.1f }, position);
        }

        // The Whoopie Cushion fart (SoundID.Item16), as vanilla's Flymeal plays on a hit.
        public static void PlayHit(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item16 with { Volume = 0.8f, PitchVariance = 0.25f }, position);
        }

        static void Spark(Vector2 position, Vector2 velocity, float scale, int type)
        {
            Dust dust = Dust.NewDustPerfect(position, type, velocity, 0, default, scale);
            dust.noGravity = true;
        }

        static void Smoke(Vector2 position, Vector2 velocity, float scale)
        {
            Dust smoke = Dust.NewDustPerfect(position, Main.rand.NextBool() ? DustID.Smoke : DustID.FartInAJar, velocity, 130, FlymealTuning.SmokeColor, scale);
            smoke.noGravity = true;
        }

        // Wisps of green fumes that come off the blade and float upward (the held Flymeal, every tick; a stronger stream while it cuts).
        public static void EdgeStink(Vector2 hand, Vector2 tip, bool striking)
        {
            if (Main.dedServ)
                return;
            float chance = FlymealTuning.EdgeStinkChance * (striking ? FlymealTuning.EdgeStinkStrikeBoost : 1f);
            if (Main.rand.NextFloat() >= chance)
                return;
            Vector2 position = hand + (tip - hand) * Main.rand.NextFloat(FlymealTuning.EdgeStinkFrom, 1f)
                + Main.rand.NextVector2Circular(FlymealTuning.EdgeStinkSpread, FlymealTuning.EdgeStinkSpread);
            Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.25f, 0.25f), -Main.rand.NextFloat(FlymealTuning.EdgeStinkRiseMin, FlymealTuning.EdgeStinkRiseMax));
            Smoke(position, velocity, Main.rand.NextFloat(FlymealTuning.EdgeStinkScaleMin, FlymealTuning.EdgeStinkScaleMax));
            if (Main.rand.NextBool(4))
                Spark(position, velocity * 0.8f, Main.rand.NextFloat(0.6f, 0.9f), DustID.GreenTorch);
        }

        // A new stinkbug arrives (it floats down from above the enemy and fades in, so no burst: it does not pop out of anything): a faint wisp
        // and a quiet, high fart.
        public static void BugSpawn(Vector2 position)
        {
            if (Main.dedServ)
                return;
            Smoke(position, new Vector2(0f, 0.3f), Main.rand.NextFloat(0.6f, 0.9f));
            SoundEngine.PlaySound(SoundID.Item16 with { Volume = 0.25f, Pitch = 0.6f, PitchVariance = 0.2f }, position);
        }

        // A stinkbug jabs its enemy: a green spark at the point of contact and (not every time) a tiny sting sound.
        public static void Sting(Vector2 position)
        {
            if (Main.dedServ)
                return;
            Spark(position, Main.rand.NextVector2Circular(2f, 2f), Main.rand.NextFloat(0.7f, 1f), DustID.GreenTorch);
            if (Main.rand.NextFloat() < 0.6f)
                SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.25f, Pitch = 0.3f, PitchVariance = 0.2f }, position);
        }

        // A stinkbug starts to fly off: a few wisps.
        public static void BugLeave(Vector2 position)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 3; i++)
                Smoke(position + Main.rand.NextVector2Circular(4f, 4f), Main.rand.NextVector2Circular(0.8f, 0.8f) + new Vector2(0f, -0.5f), Main.rand.NextFloat(0.8f, 1.2f));
        }

        // A hovering stinkbug lets off a single wisp.
        public static void BugFume(Vector2 position)
        {
            if (Main.dedServ)
                return;
            Smoke(position, new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), -Main.rand.NextFloat(0.3f, 0.7f)), Main.rand.NextFloat(0.6f, 0.9f));
        }

        // The fart cloud appears (every machine): a ring of green and yellow dust, smoke clouds tinted yellow-green (the Clubberfish pop's shared
        // CloudGore) and a big fart.
        public static void CloudPop(Vector2 center)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item16 with { Volume = 1f, Pitch = -0.5f, PitchVariance = 0.1f }, center);
            SoundEngine.PlaySound(SoundID.Item16 with { Volume = 0.6f, Pitch = -0.1f, PitchVariance = 0.15f }, center);
            int ring = System.Math.Max(1, FlymealTuning.CloudRingCount);
            for (int i = 0; i < ring; i++)
            {
                Vector2 velocity = (MathHelper.TwoPi * i / ring).ToRotationVector2() * Main.rand.NextFloat(1.5f, 5f);
                Dust dust = Dust.NewDustPerfect(center, i % 2 == 0 ? DustID.GreenTorch : DustID.YellowTorch, velocity, 60, default, Main.rand.NextFloat(1.2f, 2f));
                dust.noGravity = true;
            }
            for (int i = 0; i < FlymealTuning.CloudGoreCount; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(1f, 1f) * Main.rand.NextFloat() * FlymealTuning.CloudGoreSpeed + new Vector2(0f, -FlymealTuning.CloudGoreUpward);
                float radius = FlymealTuning.CloudGoreSpawnRadius;
                Vector2 spot = center + new Vector2(-8f, -8f) + Main.rand.NextVector2Circular(radius, radius);
                float scale = Main.rand.NextFloat(FlymealTuning.CloudGoreScaleMin, FlymealTuning.CloudGoreScaleMax);
                Gore gore = Gore.NewGorePerfect(new Terraria.DataStructures.EntitySource_Misc("FlymealCloud"), spot, velocity, CloudGoreType(), scale);
                gore.alpha = FlymealTuning.CloudGoreStartAlpha;
                gore.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            }
        }

        // One of the three vanilla chimney smoke looks (see FlymealCloudGore).
        static int CloudGoreType()
        {
            switch (Main.rand.Next(3))
            {
                case 0: return Terraria.ModLoader.ModContent.GoreType<FlymealCloudGore1>();
                case 1: return Terraria.ModLoader.ModContent.GoreType<FlymealCloudGore2>();
                default: return Terraria.ModLoader.ModContent.GoreType<FlymealCloudGore3>();
            }
        }

        // The lingering cloud: called every tick for the projectile's life. 'life' runs 0 (just appeared) to 1 (gone); it thins out as it ages.
        public static void CloudTick(Vector2 center, float radius, float life)
        {
            if (Main.dedServ)
                return;
            int count = life < 0.5f ? 3 : 1;
            for (int i = 0; i < count; i++)
            {
                if (Main.rand.NextFloat() < life)
                    continue;
                Vector2 spot = center + Main.rand.NextVector2Circular(radius * 0.8f, radius * 0.8f);
                Dust dust = Dust.NewDustPerfect(spot, Main.rand.NextBool() ? DustID.GreenTorch : DustID.YellowTorch, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(-1.2f, -0.2f)), 70, default, Main.rand.NextFloat(1.1f, 1.8f));
                dust.noGravity = true;
            }
            if (Main.rand.NextBool(3))
                Smoke(center + Main.rand.NextVector2Circular(radius * 0.7f, radius * 0.7f), new Vector2(0f, -0.5f), Main.rand.NextFloat(1f, 1.6f));
        }

        // Green flecks off the blade tip while it strikes.
        public static void SlashDust(Vector2 tip)
        {
            if (Main.dedServ)
                return;
            Spark(tip, Main.rand.NextVector2Circular(1.5f, 1.5f), Main.rand.NextFloat(0.9f, 1.3f), DustID.GreenTorch);
            if (Main.rand.NextBool(3))
                Smoke(tip, new Vector2(0f, -0.4f), Main.rand.NextFloat(0.8f, 1.2f));
        }

        // A hit: a puff of green fumes and sparks.
        public static void HitSpark(Vector2 position)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 6; i++)
                Spark(position, Main.rand.NextVector2Circular(3.5f, 3.5f), Main.rand.NextFloat(1f, 1.5f), DustID.GreenTorch);
            for (int i = 0; i < 4; i++)
                Smoke(position + Main.rand.NextVector2Circular(8f, 8f), Main.rand.NextVector2Circular(1.2f, 1.2f) + new Vector2(0f, -0.6f), Main.rand.NextFloat(1.1f, 1.7f));
        }
    }
}