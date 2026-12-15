using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>Vanilla dust and sounds of the Tentacle Spike. Every machine calls these for itself; nothing here is synced.</summary>
    public static class TentacleSpikeFx
    {
        public static void PlayGrow(Vector2 position)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.35f, Pitch = 0.4f, PitchVariance = 0.15f }, position);
        }

        public static void PlayShrink(Vector2 position)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.25f, Pitch = -0.1f, PitchVariance = 0.15f }, position);
        }

        public static void PlaySwing(Vector2 position, bool down)
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = down ? -0.55f : -0.35f, PitchVariance = 0.1f }, position);
            SoundEngine.PlaySound(SoundID.Item152 with { Volume = 0.45f, Pitch = -0.4f }, position);
        }

        // Slime flung off a point of the tentacle.
        public static void Drip(Vector2 position, Vector2 motion)
        {
            if (Main.dedServ || !Main.rand.NextBool(2))
                return;
            Dust dust = Dust.NewDustPerfect(position, DustID.Demonite, motion * 0.15f, 80, default, Main.rand.NextFloat(0.8f, 1.3f));
            dust.noGravity = Main.rand.NextBool();
        }

        public static void Hit(Vector2 contact, Vector2 away, bool playSound)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 12; i++)
            {
                Vector2 velocity = away.RotatedByRandom(0.9) * Main.rand.NextFloat(2f, 6f);
                Dust dust = Dust.NewDustPerfect(contact, Main.rand.NextBool(3) ? DustID.CorruptGibs : DustID.Demonite, velocity, 60, default, Main.rand.NextFloat(1f, 1.5f));
                dust.noGravity = i % 3 != 0;
            }
            if (playSound)
                SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = TentacleSpikeTuning.HitSoundVolume, Pitch = -0.45f, PitchVariance = 0.15f, MaxInstances = 3 }, contact);
            CameraShake.Punch(contact, TentacleSpikeTuning.HitShake, 9);
        }
    }
}