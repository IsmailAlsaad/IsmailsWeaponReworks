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
        public static void Inhale(bool male, Vector2 mouth)
        {
            if (Main.dedServ)
                return;
            string path = "IsmailsWeaponReworks/Assets/Sounds/Inhale/" + (male ? "Male" : "Female") + "Inhale";
            SoundEngine.PlaySound(new SoundStyle(path, 1, 2) { Volume = BreathingReedTuning.InhaleVolume, MaxInstances = 0 }, mouth);
        }

        public static void Bubbling(Vector2 tip, Vector2 direction)
        {
            if (Main.dedServ || !Main.rand.NextBool(2))
                return;
            //Dust.NewDustPerfect(tip, DustID.BubbleBlock, direction * Main.rand.NextFloat(1f, 3f) + Main.rand.NextVector2Circular(1f, 1f), 100, default, Main.rand.NextFloat(0.6f, 1.1f)).noGravity = true;
        }

        public static void Pop(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item54 with { Volume = 0.4f, PitchVariance = 0.3f, MaxInstances = 5 }, position);
            for (int i = 0; i < 6; i++)
                Dust.NewDustPerfect(position, DustID.BubbleBlock, Main.rand.NextVector2CircularEdge(2f, 2f), 100, default, 0.8f).noGravity = true;
        }

        public static void Blow(Vector2 tip, Vector2 direction)
        {
            if (Main.dedServ)
                return;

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

        public static void Cough(bool male, Vector2 mouth, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            string path = "IsmailsWeaponReworks/Assets/Sounds/Cough/" + (male ? "Male" : "Female") + "Cough";
            SoundEngine.PlaySound(new SoundStyle(path, 1, 2) { Volume = BreathingReedTuning.CoughVolume, MaxInstances = 0 }, mouth);
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = direction.RotatedBy(Main.rand.NextFloat(-0.9f, 0.9f)) * Main.rand.NextFloat(1f, 3.5f);
                Dust.NewDustPerfect(mouth, ModContent.DustType<BreathingReedAirDust>(), velocity, 100, default, Main.rand.NextFloat(0.9f, 1.4f));
            }
        }
    }
}