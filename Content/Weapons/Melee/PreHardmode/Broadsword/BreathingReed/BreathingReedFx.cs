using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>The Breathing Reed's sounds and dust. Visual only, never synced.</summary>
    public static class BreathingReedFx
    {
        public static void Blow(Vector2 tip, Vector2 direction, int tick)
        {
            if (Main.dedServ)
                return;
            if (tick % Math.Max(1, BreathingReedTuning.BlowSoundTicks) == 0)
                SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.6f, Pitch = 0.2f, PitchVariance = 0.2f, MaxInstances = 3 }, tip);

            float spread = MathHelper.ToRadians(BreathingReedTuning.AirDustSpreadDeg);
            for (int i = 0; i < BreathingReedTuning.AirDustPerTick; i++)
            {
                Vector2 velocity = direction.RotatedBy(Main.rand.NextFloat(-spread, spread)) * BreathingReedTuning.AirDustSpeed * Main.rand.NextFloat(0.6f, 1.1f);
                float offset = Main.rand.NextFloat(5f, 7f);
                Dust.NewDustPerfect(tip - Vector2.Normalize(velocity) * offset, ModContent.DustType<BreathingReedAirDust>(), velocity, 120, default, Main.rand.NextFloat(0.7f, 1.7f));
            }
        }

        public static void Muffled(Vector2 tip, int tick)
        {
            if (Main.dedServ || tick % 14 != 0)
                return;
            SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.25f, Pitch = -0.7f }, tip);
            for (int i = 0; i < 3; i++)
                Dust.NewDustPerfect(tip, DustID.Smoke, Main.rand.NextVector2Circular(1f, 1f), 150, default, 0.9f).noGravity = true;
        }

        public static void Cough(Vector2 mouth, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Drown with { Volume = 0.8f, Pitch = 0.35f }, mouth);
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = direction.RotatedBy(Main.rand.NextFloat(-0.9f, 0.9f)) * Main.rand.NextFloat(1f, 3.5f);
                Dust.NewDustPerfect(mouth, ModContent.DustType<BreathingReedAirDust>(), velocity, 100, default, Main.rand.NextFloat(0.9f, 1.4f));
            }
        }
    }
}