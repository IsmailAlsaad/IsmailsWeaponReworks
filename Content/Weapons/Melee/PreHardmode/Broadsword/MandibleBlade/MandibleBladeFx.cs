using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>Sounds and particles of the Mandible Blade. Local only, every machine plays its own.</summary>
    public static class MandibleBladeFx
    {
        public static void Creak(Vector2 at, float charge)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.35f + 0.3f * charge, Pitch = -0.4f + 1f * charge, MaxInstances = 3 }, at);
        }

        public static void Sand(Vector2 tip)
        {
            if (Main.dedServ)
                return;
            Dust dust = Dust.NewDustPerfect(tip + Main.rand.NextVector2Circular(3f, 3f), DustID.Sand,
                new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(0.2f, 1f)));
            dust.scale = Main.rand.NextFloat(0.7f, 1.1f);
        }

        public static void Loaded(Vector2 hinge, Vector2 topTip, Vector2 bottomTip)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Unlock with { Volume = 0.8f, Pitch = 0.3f }, hinge);
            Glint(topTip);
            Glint(bottomTip);
        }

        static void Glint(Vector2 at)
        {
            // A small four pointed star.
            for (int arm = 0; arm < 4; arm++)
            {
                Vector2 direction = (arm * MathHelper.PiOver2).ToRotationVector2();
                for (int i = 1; i <= 3; i++)
                {
                    Dust dust = Dust.NewDustPerfect(at, DustID.GoldFlame, direction * i * 0.7f);
                    dust.noGravity = true;
                    dust.scale = 1.3f - i * 0.2f;
                }
            }
        }

        public static void SnapStart(Vector2 hinge)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.9f, Pitch = 0.5f }, hinge);
        }

        public static void Clack(Vector2 tip, Vector2 ownerCenter)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = 1f, Pitch = -0.2f }, tip);
            SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.5f, Pitch = 0.4f }, tip);
            MetalSparks.Burst(tip, ownerCenter, new Color(235, 200, 130));
            for (int i = 0; i < 10; i++)
            {
                Dust dust = Dust.NewDustPerfect(tip, DustID.Sand, Main.rand.NextVector2Circular(3f, 3f));
                dust.scale = Main.rand.NextFloat(0.8f, 1.3f);
            }
        }
    }
}