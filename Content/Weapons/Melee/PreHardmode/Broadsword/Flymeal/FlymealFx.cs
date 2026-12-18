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
            Dust smoke = Dust.NewDustPerfect(position, DustID.Smoke, velocity, 130, FlymealTuning.SmokeColor, scale);
            smoke.noGravity = true;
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