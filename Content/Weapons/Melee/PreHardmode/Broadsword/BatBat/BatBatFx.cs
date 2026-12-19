using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>Vanilla dust and sounds of the Bat Bat. Every machine calls these for itself; nothing here is synced.</summary>
    public static class BatBatFx
    {
        // The start of the wind-up: the club spreads like a wing.
        public static void PlayWindUp(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item32 with { Volume = BatBatTuning.FlapSoundVolume, Pitch = -0.4f, PitchVariance = 0.1f }, position);
        }

        // The slam starts: a heavy low whoosh.
        public static void PlaySlam(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = BatBatTuning.SlamSoundVolume, Pitch = -0.7f, PitchVariance = 0.1f }, position);
            SoundEngine.PlaySound(SoundID.Item152 with { Volume = BatBatTuning.SlamSoundVolume * 0.8f, Pitch = -0.5f }, position);
        }

        // An enemy was hit: blood and dark smoke thrown away from the player, a thump and a small shake.
        public static void Hit(Vector2 contact, Vector2 away, bool playSound)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 12; i++)
            {
                Vector2 velocity = away.RotatedByRandom(0.9) * Main.rand.NextFloat(2f, 7f);
                Dust dust = Dust.NewDustPerfect(contact, DustID.Blood, velocity, 0, default, Main.rand.NextFloat(1f, 1.6f));
                dust.noGravity = i % 3 != 0;
            }
            for (int i = 0; i < 5; i++)
            {
                Vector2 velocity = away.RotatedByRandom(0.7) * Main.rand.NextFloat(1f, 3.5f);
                Dust smoke = Dust.NewDustPerfect(contact, DustID.Smoke, velocity, 120, new Color(90, 70, 110), Main.rand.NextFloat(1f, 1.7f));
                smoke.noGravity = true;
            }
            if (playSound)
                SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = BatBatTuning.HitSoundVolume, Pitch = -0.5f, PitchVariance = 0.15f, MaxInstances = 3 }, contact);
            CameraShake.Punch(contact, BatBatTuning.HitShake, 10);
        }
    }
}