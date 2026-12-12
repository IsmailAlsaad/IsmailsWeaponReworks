using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>Every dust and sound of the Falcon Blade (vanilla, plus the ore swords' metal hit). Every machine calls these; nothing is synced.</summary>
    public static class FalconBladeFx
    {
        public static void PlaySwing(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.8f, Pitch = 0.1f, PitchVariance = 0.1f }, position);
        }

        // The copy leaves the sword.
        public static void Throw(Vector2 position, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item39 with { Volume = 0.8f, Pitch = -0.1f, PitchVariance = 0.15f, MaxInstances = 4 }, position);
            for (int i = 0; i < FalconBladeTuning.ReleaseDustCount; i++)
            {
                Vector2 velocity = direction.RotatedByRandom(0.5f) * Main.rand.NextFloat(1.5f, 7f);
                Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool() ? DustID.GoldFlame : DustID.Silver, velocity, 80, default, Main.rand.NextFloat(0.9f, 1.4f));
                dust.noGravity = true;
            }
        }

        public static void Fly(Vector2 position, Vector2 velocity)
        {
            if (Main.dedServ || Main.rand.NextFloat() >= FalconBladeTuning.FlyDustChance)
                return;
            Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(10f, 10f), DustID.GoldFlame, velocity * 0.1f, 100, default, Main.rand.NextFloat(0.6f, 1f));
            dust.noGravity = true;
        }

        // One per turn while the blade tumbles.
        public static void Whoosh(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.5f, Pitch = 0.2f, PitchVariance = 0.1f, MaxInstances = 3 }, position);
        }

        public static void Hit(Vector2 contact, Vector2 from)
        {
            if (Main.dedServ)
                return;
            MetalSparks.Burst(contact, from, FalconBladeTuning.SparkColor);
            OreSwordFx.PlayHit(contact, 0.6f, 0.25f, 0.15f);
            CameraShake.Punch(contact, FalconBladeTuning.ThrownHitShake, 8);
        }

        // The blade breaks into pieces.
        public static void Shatter(Vector2 position, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Volume = 0.6f, Pitch = 0.3f, PitchVariance = 0.15f, MaxInstances = 4 }, position);
            SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.45f, Pitch = 0.2f, PitchVariance = 0.15f, MaxInstances = 3 }, position);
            MetalSparks.Burst(position, position + direction * 16f, FalconBladeTuning.SparkColor, FalconBladeTuning.ShatterSparkCount);
            CameraShake.Punch(position, FalconBladeTuning.ShatterShake, 8);
            for (int i = 0; i < FalconBladeTuning.ShatterDustCount; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(4f, 4f) - direction * 1.5f;
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(12f, 12f), i % 3 == 0 ? DustID.GoldFlame : DustID.Silver, velocity, 60, default, Main.rand.NextFloat(0.8f, 1.4f));
                dust.noGravity = i % 3 == 0;
            }
        }
    }
}