using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ExoticScimitar
{
    /// <summary>Vanilla dust and sounds of the Exotic Scimitar. Every machine calls these for itself; nothing here is synced.</summary>
    public static class ExoticScimitarFx
    {
        public static void PlayArc(Vector2 position, bool down)
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 1f, Pitch = down ? -0.25f : -0.05f, PitchVariance = 0.1f }, position);
        }

        // One whoosh per turn of the spin, each a little higher.
        public static void PlayTurn(Vector2 position, int turn)
        {
            SoundEngine.PlaySound(SoundID.Item7 with { Pitch = -0.1f + 0.2f * turn, Volume = 1f, MaxInstances = 4 }, position);
        }

        public static void Sparkle(Vector2 tip,Vector2 center, Vector2 motion)
        {
            if (Main.dedServ || Main.rand.NextFloat() > ExoticScimitarTuning.DustChance)
                return;
            Vector2 pos = Vector2.Lerp(center, tip, Main.rand.NextFloat(0.5f,1f));
            Dust dust = Dust.NewDustPerfect(pos, DustID.TintableDustLighted, motion * 0.12f, 80, Color.White, Main.rand.NextFloat(0.8f, 1.3f));
            dust.noGravity = true;
        }
    }
}