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
                Dust dust = Dust.NewDustPerfect(position, DustID.GoldFlame, velocity, 80, default, Main.rand.NextFloat(0.9f, 1.4f));
                //Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool() ? DustID.GoldFlame : DustID.Silver, velocity, 80, default, Main.rand.NextFloat(0.9f, 1.4f));
                dust.noGravity = true;
            }
        }

        public static void Fly(Vector2 position, Vector2 velocity)
        {
            if (Main.dedServ || Main.rand.NextFloat() >= FalconBladeTuning.FlyDustChance)
                return;
            //Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(10f, 10f), DustID.GoldFlame, velocity * 0.1f, 100, default, Main.rand.NextFloat(0.6f, 1f));
            //dust.noGravity = true;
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

        // One blade strikes another.
        public static void Knock(Vector2 contact, Vector2 from)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 1f, Pitch = 0.4f, PitchVariance = 0.15f, MaxInstances = 4 }, contact);
            OreSwordFx.PlayHit(contact, 0.7f, 0.5f, 0.1f);
            MetalSparks.Burst(contact, from, FalconBladeTuning.SparkColor);
            CameraShake.Punch(contact, FalconBladeTuning.KnockShake, 8);
        }

        // The tip bites into a block. 'normal' points out of the block.
        public static void Stick(Vector2 contact, Vector2 normal)
        {
            if (Main.dedServ)
                return;
            if (!TileSound.PlayHit((int)(contact.X / 16f), (int)(contact.Y / 16f)))
                SoundEngine.PlaySound(SoundID.Dig, contact);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.8f, Pitch = -0.2f }, contact);
            CameraShake.Punch(contact, FalconBladeTuning.StickShake, 10);
            MetalSparks.Burst(contact + normal * 3f, contact - normal * 16f, FalconBladeTuning.SparkColor, FalconBladeTuning.StickSparkCount);
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = normal * Main.rand.NextFloat(0.5f, 2f) + Main.rand.NextVector2Circular(2f, 2f);
                Dust dust = Dust.NewDustPerfect(contact, DustID.Smoke, velocity, 80, default, 1.1f);
                dust.noGravity = true;
            }
        }

        public static void Rattle(Vector2 contact, float left)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.35f * left, Pitch = 0.5f, MaxInstances = 4 }, contact);
        }

        // A gold mote rising off the fading blade.
        public static void Fade(Vector2 position)
        {
            if (Main.dedServ || Main.rand.NextFloat() >= FalconBladeTuning.FadeDustChance)
                return;
            //Dust dust = Dust.NewDustPerfect(position, DustID.GoldFlame, new Vector2(0f, -Main.rand.NextFloat(0.3f, 1.2f)), 120, default, Main.rand.NextFloat(0.7f, 1.1f));
            //dust.noGravity = true;
        }

        // The blade breaks into pieces (for the third enemy hit, patch F2).
        public static void Shatter(Vector2 position, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Volume = 0.6f, Pitch = 0.3f, PitchVariance = 0.15f, MaxInstances = 4 }, position);
            SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.45f, Pitch = 0.2f, PitchVariance = 0.15f, MaxInstances = 3 }, position);
            MetalSparks.Burst(position, position + direction * 16f, FalconBladeTuning.SparkColor, FalconBladeTuning.ShatterSparkCount);
            CameraShake.Punch(position, FalconBladeTuning.ShatterShake, 8);
            //for (int i = 0; i < FalconBladeTuning.ShatterDustCount; i++)
            //{
            //    Vector2 velocity = Main.rand.NextVector2Circular(4f, 4f) - direction * 1.5f;
            //    Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(12f, 12f), i % 3 == 0 ? DustID.GoldFlame : DustID.Silver, velocity, 60, default, Main.rand.NextFloat(0.8f, 1.4f));
            //    dust.noGravity = i % 3 == 0;
            //}
        }
    }
}