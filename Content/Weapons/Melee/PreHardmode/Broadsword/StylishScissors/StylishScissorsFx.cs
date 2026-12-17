using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// Every dust, sound and debug drawing of the Stylish Scissors (vanilla dust; Ismail's sounds in Assets/Sounds/Scissors/: ScissorsSnap1-3 and
    /// ScissorSwingHit1-3, no extension), so a later juice pass edits one file. Every machine calls these for the same event; all of it is
    /// visual or audio, nothing here is synced. A missing sound file falls back to a vanilla sound (the hit sound to silence: the enemy already
    /// plays its own).
    /// </summary>
    public static class StylishScissorsFx
    {
        public static string SoundFolder => "IsmailsWeaponReworks/Assets/Sounds/Scissors/";

        // ---- sounds ----

        public static void PlayLunge(Vector2 position)
        {
            if (Main.dedServ)
                return;
            //SoundEngine.PlaySound(SoundID.Item1 with { Volume = StylishScissorsTuning.LungeSoundVolume, Pitch = 0.5f, PitchVariance = 0.1f }, position);
        }

        public static void PlaySnap(Vector2 position, float pitch)
        {
            if (Main.dedServ)
                return;
            if (ModContent.HasAsset(SoundFolder + "ScissorsSnap1"))
                SoundEngine.PlaySound(new SoundStyle(SoundFolder + "ScissorsSnap", 1, 3) { Volume = StylishScissorsTuning.SnapSoundVolume, Pitch = MathHelper.Clamp(pitch, -1f, 1f), PitchVariance = 0.1f, MaxInstances = 3 }, position);
            else
                SoundEngine.PlaySound(SoundID.Item1 with { Volume = StylishScissorsTuning.SnapSoundVolume, Pitch = MathHelper.Clamp(0.6f + pitch, -1f, 1f), PitchVariance = 0.1f }, position);
        }

        public static void PlayHit(Vector2 position)
        {
            if (Main.dedServ)
                return;
            if (ModContent.HasAsset(SoundFolder + "ScissorSwingHit1"))
                SoundEngine.PlaySound(new SoundStyle(SoundFolder + "ScissorSwingHit", 1, 3) { Volume = StylishScissorsTuning.HitSoundVolume, PitchVariance = 0.1f, MaxInstances = 3 }, position);
            for (int i = 0; i < 3; i++)
            {
                Dust.NewDustPerfect(position, DustID.Blood, Main.rand.NextVector2Circular(3f,3f), 0, default, 1.1f);
            }
        }

        // ---- the thrown half ----

        public static void PlayThrow(Vector2 position)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.9f, Pitch = 0.2f, PitchVariance = 0.1f }, position);
        }

        public static void Whoosh(Vector2 position)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.45f, Pitch = 0.3f, PitchVariance = 0.15f }, position);
        }

        public static void PullOut(Vector2 position)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.7f, Pitch = 0.5f }, position);
        }

        // 'side' is the way it was going into the wall (+1 right, -1 left).
        public static void Bounce(Vector2 contact, int side)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.8f, Pitch = 0.1f }, contact);
            MetalSparks.Burst(contact, contact + new Vector2(side * 8f, 4f), Color.White);
        }

        public static void Implant(Vector2 ground)
        {
            if (Main.dedServ)
                return;
            if (!TileSound.PlayHit((int)(ground.X / 16f), (int)(ground.Y / 16f)))
                SoundEngine.PlaySound(SoundID.Dig, ground);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.8f }, ground);
            CameraShake.Punch(ground, StylishScissorsTuning.ImpactShake, 10);
            MetalSparks.Burst(ground, ground + new Vector2(0f, 8f), Color.White);
        }

        // 'left' goes from 1 to 0.
        public static void Rattle(Vector2 ground, float left)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.35f * left, Pitch = 0.6f, MaxInstances = 4 }, ground);
            //MetalSparks.Burst(ground, ground + new Vector2(0f, 8f), Color.White, 2);
        }

        // ---- in an enemy ----

        // 'outward' points from the enemy back along the scissors.
        public static void Stick(Vector2 contact, Vector2 outward)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.8f, Pitch = -0.2f }, contact);
            Blood(contact, outward, 0.9f, 1f, 4f, 12);
        }

        public static void Drip(Vector2 contact)
        {
            if (Main.dedServ)
                return;
            Dust.NewDustPerfect(contact, DustID.Blood, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), 1f), 0, default, 1.1f);
        }

        public static void Bleed(Vector2 contact)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.NPCHit13 with { Volume = StylishScissorsTuning.BleedSoundVolume, Pitch = StylishScissorsTuning.BleedSoundPitch, PitchVariance = 0.2f, MaxInstances = 3 }, contact);
        }

        // The tear-out: looks and sound only.
        public static void TearOut(Vector2 contact, Vector2 outward)
        {
            if (Main.dedServ)
                return;
            PlaySnap(contact, -0.2f);
            if (ModContent.HasAsset(SoundFolder + "ScissorSwingHit1"))
                SoundEngine.PlaySound(new SoundStyle(SoundFolder + "ScissorSwingHit", 1, 3) { Volume = StylishScissorsTuning.HitSoundVolume, PitchVariance = 0.1f, MaxInstances = 3 }, contact);
            SoundEngine.PlaySound(SoundID.NPCDeath1 with { Volume = 0.7f, Pitch = 0.5f , PitchVariance = 0.3f}, contact);
            Blood(contact, outward, 0.7f, 3f, 11f, 10);
            Blood(contact, outward, MathHelper.Pi, 1f, 6f, 5);
            CameraShake.Punch(contact, StylishScissorsTuning.TearShake, 14);
        }

        static void Blood(Vector2 position, Vector2 direction, float spread, float minSpeed, float maxSpeed, int count)
        {
            for (int i = 0; i < count; i++)
                Dust.NewDustPerfect(position, DustID.Blood, direction.RotatedByRandom(spread) * Main.rand.NextFloat(minSpeed, maxSpeed), 0, default, Main.rand.NextFloat(1.1f, 1.8f));
        }

        // ---- dust ----

        // The scissors come out: a couple of glints at the screw.
        public static void Unsheathe(Vector2 screw, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            //for (int i = 0; i < 4; i++)
            //{
            //    Dust dust = Dust.NewDustPerfect(screw, DustID.Silver, direction.RotatedByRandom(0.8f) * Main.rand.NextFloat(0.5f, 2.5f), 0, default, Main.rand.NextFloat(0.8f, 1.2f));
            //    dust.noGravity = true;
            //}
        }

        // The snip: where the two tips meet, a fan of glints along the blades.
        public static void SnipGlint(Vector2 meeting, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 2; i++)
            {
                Dust dust = Dust.NewDustPerfect(meeting + Main.rand.NextVector2Circular(4f, 4f) + Vector2.Normalize(direction) * -18f, DustID.Silver, direction.RotatedByRandom(0.7f) * Main.rand.NextFloat(1.5f, 5f), 0, default, Main.rand.NextFloat(1f, 1f));
                dust.noGravity = true;
            }
        }

        // ---- debug ----

        // A line of 2 x 2 magenta squares (debug only: never a trail).
        public static void DrawDebugLine(Vector2 from, Vector2 to, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2 delta = to - from;
            float length = delta.Length();
            int steps = (int)(length / 3f) + 1;
            for (int i = 0; i <= steps; i++)
            {
                Vector2 point = Vector2.Lerp(from, to, i / (float)steps) - Main.screenPosition;
                Main.spriteBatch.Draw(pixel, point, new Rectangle(0, 0, 1, 1), color, 0f, new Vector2(0.5f), new Vector2(2f), SpriteEffects.None, 0f);
            }
        }
    }
}