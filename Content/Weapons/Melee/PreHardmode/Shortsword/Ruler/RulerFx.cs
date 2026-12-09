using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Ruler
{
    /// <summary>
    /// The Ruler's look and sounds: the ruler drawn from its three sections, the tip highlight, and the dust and sounds of growing, breaking
    /// and the fragments. Every machine runs these for itself from synced state (the section count in the thrust projectile's ai[0], the
    /// fragments' spawn); nothing here is synced.
    /// </summary>
    public static class RulerFx
    {
        public static string Folder => "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Shortsword/Ruler/";
        public static string SectionsPath => Folder + "RulerSections";
        public static string HighlightPath => Folder + "RulerHighlight";
        public static string FragmentPath => Folder + "RulerFragment";

        /// <summary>The ruler's length from the bottom end to the tip, in pixels at scale 1.</summary>
        public static float LengthOf(int sections)
        {
            return RulerTuning.BottomHeight + RulerTuning.BodyHeight * Math.Max(0, sections) + RulerTuning.CapHeight;
        }

        /// <summary>The middle of body section 'index' (0 = the one next to the bottom), in pixels from the bottom end at scale 1.</summary>
        public static float BodyCenter(int index)
        {
            return RulerTuning.BottomHeight + RulerTuning.BodyHeight * (index + 0.5f);
        }

        /// <summary>
        /// Draws the ruler: 1 bottom at 'butt', 'sections' body sections, 1 cap at the tip, along 'direction'. The sheet is drawn with its top
        /// toward the tip; facing left mirrors it across its long side, like the item sprites. 'flash' (0..1) whitens the newest body section.
        /// A null sheet (RulerSections.png missing) draws plain colored bars instead.
        /// </summary>
        public static void DrawRuler(Texture2D sheet, Vector2 butt, Vector2 direction, int spriteDirection, float scale, int sections, Color color, float flash)
        {
            if (Main.dedServ)
                return;

            float rotation = direction.ToRotation() + MathHelper.PiOver2;   // the sheet's up points along the ruler
            SpriteEffects effects = spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            int w = RulerTuning.ArtWidth;
            int cap = RulerTuning.CapHeight;
            int body = RulerTuning.BodyHeight;
            int bottom = RulerTuning.BottomHeight;

            Rectangle capSource = new Rectangle(0, 0, w, cap);
            Rectangle bodySource = new Rectangle(0, cap, w, body);
            Rectangle bottomSource = new Rectangle(0, cap + body, w, bottom);

            Part(sheet, bottomSource, butt + direction * (bottom * 0.5f * scale), rotation, effects, scale, sheet != null ? color : Tint(RulerTuning.FallbackEnd, color));
            for (int i = 0; i < sections; i++)
                Part(sheet, bodySource, butt + direction * (BodyCenter(i) * scale), rotation, effects, scale, sheet != null ? color : Tint(RulerTuning.FallbackBody, color));
            Part(sheet, capSource, butt + direction * ((LengthOf(sections) - cap * 0.5f) * scale), rotation, effects, scale, sheet != null ? color : Tint(RulerTuning.FallbackEnd, color));

            if (flash > 0f && sections > 0)
            {
                Color white = new Color(255, 255, 255, 0) * (flash * RulerTuning.GrowFlashOpacity);   // additive
                Part(sheet, bodySource, butt + direction * (BodyCenter(sections - 1) * scale), rotation, effects, scale, white);
            }
        }

        // The lit color with the fallback bar's own color.
        static Color Tint(Color own, Color light)
        {
            return new Color(own.R * light.R / 255, own.G * light.G / 255, own.B * light.B / 255, light.A);
        }

        // One section, centered on 'center'. Without the sheet: a plain bar of the section's size.
        static void Part(Texture2D sheet, Rectangle source, Vector2 center, float rotation, SpriteEffects effects, float scale, Color color)
        {
            Vector2 position = center - Main.screenPosition;
            if (sheet != null)
            {
                Main.EntitySpriteDraw(sheet, position, source, color, rotation, source.Size() * 0.5f, scale, effects, 0);
                return;
            }
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, position, new Rectangle(0, 0, 1, 1), color, rotation, new Vector2(0.5f), new Vector2(source.Width, source.Height) * scale, SpriteEffects.None, 0);
        }

        /// <summary>
        /// The highlight at the tip: full on the tick the ruler shoots out (strikeTick 0), then it grows evenly about its middle while it fades
        /// to nothing over HighlightTicks. The art points HighlightArtAngleDeg (90 = up); it is turned to point along the ruler and mirrored
        /// with it. A null texture (the PNG is missing) draws nothing.
        /// </summary>
        public static void DrawHighlight(Texture2D art, Vector2 tip, Vector2 direction, int spriteDirection, float scale, int strikeTick)
        {
            if (Main.dedServ || art == null || strikeTick < 0)
                return;

            float t = strikeTick / (float)Math.Max(1, RulerTuning.HighlightTicks);
            if (t >= 1f)
                return;

            float opacity = (1f - (float)Math.Pow(t, Math.Max(0.01f, RulerTuning.HighlightFadePower))) * RulerTuning.HighlightOpacity;
            if (opacity <= 0f)
                return;

            float grow = 1f - (1f - t) * (1f - t);   // grows fast, then slows
            float size = scale * MathHelper.Lerp(RulerTuning.HighlightScaleStart, RulerTuning.HighlightScaleEnd, grow);

            bool flip = spriteDirection < 0;
            float artAngle = MathHelper.ToRadians(flip ? 180f - RulerTuning.HighlightArtAngleDeg : RulerTuning.HighlightArtAngleDeg);   // a mirrored picture points the mirrored way
            float rotation = direction.ToRotation() + artAngle;

            Color tint = RulerTuning.HighlightColor;
            Color color = RulerTuning.HighlightAdditive ? new Color(tint.R, tint.G, tint.B, 0) * opacity : tint * opacity;
            Vector2 center = tip + direction * (RulerTuning.HighlightOffset * scale);
            Main.EntitySpriteDraw(art, center - Main.screenPosition, null, color, rotation, art.Size() * 0.5f, size, flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        }

        /// <summary>A new section: a click that gets higher with the length, gold sparkles and a few chips at the new tip.</summary>
        public static void Grow(Vector2 tip, Vector2 direction, int sections)
        {
            if (Main.dedServ)
                return;

            Vector2 Pose = tip - Vector2.Normalize(direction) * 5f;
            SoundEngine.PlaySound(RulerTuning.GrowSound with { Volume = RulerTuning.GrowSoundVolume, Pitch = MathHelper.Clamp(RulerTuning.GrowPitchStart + RulerTuning.GrowPitchStep * sections, -1f, 1f) }, tip);
            for (int i = 0; i < RulerTuning.GrowSparkles; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(2.5f, 2.5f) + direction * 1.5f;
                Dust dust = Dust.NewDustPerfect(Pose, RulerTuning.SparkleDust, velocity, 0, default, Main.rand.NextFloat(0.8f, 1.2f));
                dust.noGravity = true;
            }
            for (int i = 0; i < RulerTuning.GrowChips; i++)
                Dust.NewDustPerfect(Pose, RulerTuning.ChipDust, Main.rand.NextVector2Circular(2f, 2f) - Vector2.UnitY, 0, default, 0.9f);
        }

        /// <summary>Sections snapped off (the first fragment's first tick): a crack and a burst of chips.</summary>
        public static void Break(Vector2 at)
        {
            if (Main.dedServ)
                return;

            SoundEngine.PlaySound(RulerTuning.BreakSound with { Volume = RulerTuning.BreakSoundVolume, Pitch = RulerTuning.BreakSoundPitch, PitchVariance = 0.1f }, at);
            Chips(at, RulerTuning.BreakChips, 4f);
        }

        public static void FragmentLand(Vector2 at, float speed)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = MathHelper.Clamp(0.15f + speed * 0.05f, 0.15f, 0.5f), Pitch = 0.3f, PitchVariance = 0.2f }, at);
            Chips(at, 2, 1.5f);
        }

        public static void FragmentHit(Vector2 at)
        {
            if (Main.dedServ)
                return;
            Chips(at, RulerTuning.FragmentHitChips, 2.5f);
        }

        public static void FragmentBreak(Vector2 at)
        {
            if (Main.dedServ)
                return;
            //SoundEngine.PlaySound(RulerTuning.FragmentBreakSound with { Volume = RulerTuning.FragmentBreakSoundVolume, Pitch = RulerTuning.FragmentBreakSoundPitch, PitchVariance = 0.15f }, at);
            SoundEngine.PlaySound(SoundID.Tink with { Pitch = 0.3f, PitchVariance = 0.2f }, at);

            Chips(at, RulerTuning.FragmentBreakChips, 2.5f);
        }

        static void Chips(Vector2 at, int count, float speed)
        {
            for (int i = 0; i < count; i++)
                Dust.NewDustPerfect(at, RulerTuning.ChipDust, Main.rand.NextVector2Circular(speed, speed), 0, default, Main.rand.NextFloat(0.8f, 1.1f));
        }
    }
}