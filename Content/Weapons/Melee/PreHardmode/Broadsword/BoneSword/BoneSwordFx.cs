using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// Every dust and sound of the Bone Sword (vanilla dust and sounds), so a later juice pass edits one file. Every machine calls these for the same
    /// event; all of it is visual or audio, nothing here is synced. Ismail's sounds go in Assets/Sounds/BoneSword/ (BoneBreak, BoneRattle, BonePickup,
    /// BoneRegrow, no extension); a missing file falls back to a vanilla sound.
    /// </summary>
    public static class BoneSwordFx
    {
        public static string SoundFolder => "IsmailsWeaponReworks/Assets/Sounds/BoneSword/";

        // ---- sounds ----

        public static void PlaySwing(Vector2 position, bool broken)
        {
            if (Main.dedServ)
                return;
            float volume = broken ? BoneSwordTuning.BrokenSwingSoundVolume : BoneSwordTuning.HeavySwingSoundVolume;
            float pitch = broken ? BoneSwordTuning.BrokenSwingSoundPitch : BoneSwordTuning.HeavySwingSoundPitch;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = volume, Pitch = pitch, PitchVariance = 0.1f }, position);
        }

        // ---- dust ----

        // The heavy strike sheds a few bone-white motes off the tip.
        public static void SwingDust(Vector2 tip, Vector2 motion)
        {
            if (Main.dedServ || Main.rand.NextFloat() >= BoneSwordTuning.SwingDustChance)
                return;
            Dust dust = Dust.NewDustPerfect(tip, DustID.Bone, motion * 0.25f + Main.rand.NextVector2Circular(1f, 1f), 0, default, Main.rand.NextFloat(0.8f, 1.2f));
            dust.noGravity = true;
        }

        // A few bone chips where the blade touched the enemy.
        public static void HitSpark(Vector2 position)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < BoneSwordTuning.HitSparkCount; i++)
            {
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(6f, 6f), DustID.Bone, Main.rand.NextVector2Circular(2.5f, 2.5f), 0, default, Main.rand.NextFloat(0.8f, 1.2f));
                dust.noGravity = true;
            }
        }

        // The sword snaps in half at 'position' (on the blade), the swing running along 'direction'.
        public static void Break(Vector2 position, Vector2 direction)
        {
            if (Main.dedServ)
                return;

            for (int i = 0; i < BoneSwordTuning.BreakDustCount; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(BoneSwordTuning.BreakDustSpeed, BoneSwordTuning.BreakDustSpeed) + direction * Main.rand.NextFloat(0f, 2f);
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(6f, 6f), DustID.Bone, velocity, 0, default, Main.rand.NextFloat(1f, 1.6f));
                dust.noGravity = Main.rand.NextBool(2);
            }
            for (int i = 0; i < BoneSwordTuning.BreakChipCount; i++)
            {
                Dust chip = Dust.NewDustPerfect(position, DustID.WhiteTorch, Main.rand.NextVector2Circular(3.5f, 3.5f), 0, default, Main.rand.NextFloat(0.8f, 1.2f));
                chip.noGravity = true;
            }
            CameraShake.Punch(position, BoneSwordTuning.BreakShake, BoneSwordTuning.BreakShakeFrames);

            if (ModContent.HasAsset(SoundFolder + "BoneBreak"))
            {
                SoundEngine.PlaySound(new SoundStyle(SoundFolder + "BoneBreak",1,2) { Volume = BoneSwordTuning.BreakSoundVolume, PitchVariance = 0.1f, MaxInstances = 3 }, position);
            }
            else
            {
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = BoneSwordTuning.BreakSoundVolume, Pitch = -0.5f }, position);
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = 0.6f * BoneSwordTuning.BreakSoundVolume, Pitch = 0.3f }, position);
            }
        }
    }
}