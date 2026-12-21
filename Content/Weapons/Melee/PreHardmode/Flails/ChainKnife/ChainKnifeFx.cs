using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    /// <summary>The metal sparks, smaller and shorter lived, for the head scraping over tiles.</summary>
    public class ChainKnifeScrapeSparkStyle : MetalSparkStyle
    {
        public override float Length => ChainKnifeTuning.ScrapeSparkLength;
        public override int LifeTicks => ChainKnifeTuning.ScrapeSparkLifeTicks;
    }

    public static class ChainKnifeFx
    {
        public static void DrawOut(Vector2 hand)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.45f, Pitch = 0.5f, PitchVariance = 0.1f }, hand);
            Glint(hand, 4);
        }

        // The head sliding on a tile: little hot sparks thrown back from the contact, away from the surface.
        public static void Scrape(Vector2 contact, Vector2 slide, Vector2 normal, int count)
        {
            if (Main.dedServ)
                return;
            Vector2 back = -slide.SafeNormalize(Vector2.UnitX) - normal * 0.6f;
            Sparks.Burst<ChainKnifeScrapeSparkStyle>(contact, back, MathHelper.ToRadians(ChainKnifeTuning.ScrapeSparkSpreadDegrees), count,
                ChainKnifeTuning.ScrapeSparkMinSpeed, ChainKnifeTuning.ScrapeSparkMaxSpeed, ChainKnifeTuning.ScrapeSparkColor);
        }

        public static void ScrapeSound(Vector2 contact, float speed)
        {
            if (Main.dedServ)
                return;
            float strength = MathHelper.Clamp(speed / 8f, 0.25f, 1f);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.22f * strength, Pitch = 0.6f, PitchVariance = 0.3f }, contact);
        }

        public static void Clink(Vector2 head, float speed)
        {
            if (Main.dedServ)
                return;
            float strength = MathHelper.Clamp(speed / 10f, 0.2f, 1f);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.5f * strength, Pitch = 0.3f, PitchVariance = 0.2f }, head);
            for (int i = 0; i < 2 + (int)(5 * strength); i++)
            {
                Dust dust = Dust.NewDustPerfect(head, DustID.Torch, Main.rand.NextVector2Circular(2.5f, 2.5f) * strength, 0, default, 0.9f);
                dust.noGravity = false;
            }
        }

        public static void Glint(Vector2 position, int count)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(3f, 3f), DustID.SilverFlame, Main.rand.NextVector2Circular(0.8f, 0.8f), 120, default, 0.7f);
                dust.noGravity = true;
            }
        }
    }
}