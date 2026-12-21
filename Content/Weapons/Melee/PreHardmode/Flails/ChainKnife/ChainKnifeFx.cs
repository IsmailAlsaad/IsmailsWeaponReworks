using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    public static class ChainKnifeFx
    {
        public static void DrawOut(Vector2 hand)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.45f, Pitch = 0.5f, PitchVariance = 0.1f }, hand);
            Glint(hand, 4);
        }

        public static void Stow(Vector2 hand)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.35f, Pitch = -0.1f, PitchVariance = 0.1f }, hand);
        }

        public static void Stowed(Vector2 hand)
        {
            if (Main.dedServ)
                return;
            Glint(hand, 3);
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