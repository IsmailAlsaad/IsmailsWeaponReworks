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
            //for (int i = 0; i < BoneSwordTuning.HitSparkCount; i++)
            //{
            //    Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(6f, 6f), DustID.Bone, Main.rand.NextVector2Circular(2.5f, 2.5f), 0, default, Main.rand.NextFloat(0.8f, 1.2f));
            //    dust.noGravity = true;
            //}
        }

        // A bone speck off the tumbling edge.
        public static void EdgeTrail(Vector2 position, Vector2 velocity)
        {
            if (Main.dedServ)
                return;
            Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(4f, 4f), DustID.Bone, -velocity * 0.1f + Main.rand.NextVector2Circular(0.6f, 0.6f), 0, default, Main.rand.NextFloat(0.6f, 1f));
            dust.noGravity = true;
        }

        // The edge drives its tip into the floor at 'point': a puff of dirt and bone, and a thud.
        public static void EdgeLand(Vector2 point)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < BoneSwordTuning.EdgeLandDust; i++)
            {
                int type = DustID.Bone;// i % 2 == 0 ? DustID.Bone : DustID.Dirt;
                Dust dust = Dust.NewDustPerfect(point + new Vector2(Main.rand.NextFloat(-5f, 5f), -2f), type, new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), -Main.rand.NextFloat(0.5f, 3f)), 0, default, Main.rand.NextFloat(0.8f, 1.3f));
                dust.noGravity = false;
            }
            SoundEngine.PlaySound(SoundID.Dig with { Volume = BoneSwordTuning.EdgeLandSoundVolume, Pitch = -0.3f, PitchVariance = 0.1f, MaxInstances = 3 }, point);
        }

        // The stuck edge rattles ('strength' 0..1: the first rattle is full, the echo softer). Ismail's BoneRattle file when it exists, otherwise a vanilla bone hit.
        public static void EdgeRattle(Vector2 point, float strength)
        {
            if (Main.dedServ)
                return;
            float volume = BoneSwordTuning.EdgeRattleSoundVolume * strength;
            if (ModContent.HasAsset(SoundFolder + "BoneRattle"))
                SoundEngine.PlaySound(new SoundStyle(SoundFolder + "BoneRattle") { Volume = volume, PitchVariance = 0.1f, MaxInstances = 3 }, point);
            else
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = volume, Pitch = 0.6f, PitchVariance = 0.15f, MaxInstances = 3 }, point);
        }

        // A little dust shaken loose while the edge rattles.
        public static void EdgeRattleDust(Vector2 point)
        {
            if (Main.dedServ)
                return;
            Dust dust = Dust.NewDustPerfect(point + new Vector2(Main.rand.NextFloat(-4f, 4f), -1f), DustID.Bone, new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(0.3f, 1.5f)), 0, default, Main.rand.NextFloat(0.6f, 0.9f));
            dust.noGravity = false;
        }

        // The edge is gone.
        public static void EdgeFade(Vector2 point)
        {
            if (Main.dedServ)
                return;
            //for (int i = 0; i < 5; i++)
            //{
            //    Dust dust = Dust.NewDustPerfect(point + Main.rand.NextVector2Circular(5f, 5f), i % 2 == 0 ? DustID.Bone : DustID.Smoke, Main.rand.NextVector2Circular(1.2f, 1.2f), i % 2 == 0 ? 0 : 120, default, Main.rand.NextFloat(0.7f, 1f));
            //    dust.noGravity = true;
            //}
        }

        // A bone spurts out of an enemy (every machine, on the bone's first tick).
        public static void BoneSpawn(Vector2 position)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < BoneSwordTuning.BoneSpawnDustCount; i++)
            {
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(4f, 4f), DustID.Bone, Main.rand.NextVector2Circular(2f, 2f), 0, default, Main.rand.NextFloat(0.8f, 1.1f));
                dust.noGravity = true;
            }
            SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = BoneSwordTuning.BoneSpawnSoundVolume, Pitch = 0.5f, PitchVariance = 0.2f, MaxInstances = 2 }, position);
        }

        // The owner picked a bone up (every machine sees the bone vanish). Ismail's BonePickup1-3 when they exist, otherwise a vanilla grab.
        public static void BonePickup(Vector2 position)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < BoneSwordTuning.BonePickupDustCount; i++)
            {
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(4f, 4f), i % 3 == 0 ? DustID.WhiteTorch : DustID.Bone, Main.rand.NextVector2Circular(3.5f, 3.5f), 0, default, Main.rand.NextFloat(0.9f, 1.3f));
                dust.noGravity = true;
            }
            //if (ModContent.HasAsset(SoundFolder + "BonePickup1"))
            //    SoundEngine.PlaySound(new SoundStyle(SoundFolder + "BonePickup", 1, 3) { Volume = BoneSwordTuning.BonePickupSoundVolume, PitchVariance = 0.1f, MaxInstances = 3 }, position);
            //else
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = BoneSwordTuning.BonePickupSoundVolume, Pitch = 0f, PitchVariance = 0.1f, MaxInstances = 3 }, position);
        }

        // A bone runs out of time (or the oldest is pushed out): it crumbles.
        public static void BoneBreak(Vector2 position)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < BoneSwordTuning.BoneBreakDustCount; i++)
            {
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(4f, 4f), DustID.Bone, Main.rand.NextVector2Circular(2.5f, 2.5f), 0, default, Main.rand.NextFloat(0.7f, 1.1f));
                dust.noGravity = Main.rand.NextBool();
            }
            SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = BoneSwordTuning.BoneBreakSoundVolume, Pitch = 0.2f, PitchVariance = 0.2f, MaxInstances = 3 }, position);
        }

        // The edge grows back (every machine, when the synced state turns intact): sparkle along the blade from the hand to the tip, a burst at the tip,
        // Ismail's SwordRegrow1-2 when they exist. The blade's glow is the caller's (BoneSwordBladeProjectile.TickVisuals).
        public static void Regrow(Vector2 hand, Vector2 tip)
        {
            if (Main.dedServ)
                return;
            Vector2 along = (tip - hand).SafeNormalize(Vector2.UnitX);
            for (int i = 0; i < BoneSwordTuning.RegrowDustCount; i++)
            {
                Vector2 point = Vector2.Lerp(hand, tip, Main.rand.NextFloat()) + Main.rand.NextVector2Circular(3f, 3f);
                Vector2 side = along.RotatedBy(MathHelper.PiOver2 * (Main.rand.NextBool() ? 1f : -1f)) * Main.rand.NextFloat(0.5f, 2.5f);
                Dust dust = Dust.NewDustPerfect(point, i % 3 == 0 ? DustID.WhiteTorch : DustID.Bone, side + along * Main.rand.NextFloat(0f, 1.5f), 0, default, Main.rand.NextFloat(1f, 1.5f));
                dust.noGravity = true;
            }
            for (int i = 0; i < BoneSwordTuning.RegrowBurstCount; i++)
            {
                Dust flash = Dust.NewDustPerfect(tip, DustID.WhiteTorch, Main.rand.NextVector2Circular(4.5f, 4.5f), 0, default, Main.rand.NextFloat(1.2f, 1.8f));
                flash.noGravity = true;
            }
            if (ModContent.HasAsset(SoundFolder + "SwordRegrow1"))
                SoundEngine.PlaySound(new SoundStyle(SoundFolder + "SwordRegrow", 1, 2) { Volume = BoneSwordTuning.RegrowSoundVolume, PitchVariance = 0.1f, MaxInstances = 2 }, tip);
            else
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = BoneSwordTuning.RegrowSoundVolume, Pitch = 0.2f, MaxInstances = 2 }, tip);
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

            if (ModContent.HasAsset(SoundFolder + "BoneBreak1"))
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