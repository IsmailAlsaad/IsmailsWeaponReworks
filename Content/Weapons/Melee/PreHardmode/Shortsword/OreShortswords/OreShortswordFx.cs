using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords
{
    /// <summary>The visuals of the ore shortswords that are not shared with the broadswords. Every machine draws its own copy from the same synced stab timeline; nothing here is synced.</summary>
    public static class OreShortswordFx
    {
        public static string HighlightPath => "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Shortsword/OreShortswords/ShortswordHighlight";

        /// <summary>
        /// The highlight over the sword sprite (the PNG points up-right at 45 degrees like the sword sprites; OreShortswordHighlightArt turns it to lie along the stab). strikeTick is 0 on the tick the sword shoots out (full opacity); from there it
        /// stretches along the stab direction and fades to nothing over HighlightTicks. A null texture (the PNG is missing) draws nothing.
        /// </summary>
        public static void DrawHighlight(OreShortswordHighlightArt art, Vector2 butt, Vector2 direction, float shaftLength, float swordScale, int strikeTick, int column)
        {
            if (Main.dedServ || art == null || strikeTick < 0)
                return;

            float t = strikeTick / (float)Math.Max(1, OreShortswordTuning.HighlightTicks);
            if (t >= 1f)
                return;

            float opacity = (1f - (float)Math.Pow(t, Math.Max(0.01f, OreShortswordTuning.HighlightFadePower))) * OreShortswordTuning.HighlightOpacity;
            if (opacity <= 0f)
                return;

            Texture2D texture = art.Horizontal();   // the PNG (drawn like the sword sprite, pointing up-right) turned so its diagonal lies along x; null while the PNG is missing
            if (texture == null)
                return;

            float grow = 1f - (1f - t) * (1f - t);   // stretches fast, then slows
            float startLength = shaftLength * OreShortswordTuning.HighlightLengthStart;
            float length = MathHelper.Lerp(startLength, shaftLength * OreShortswordTuning.HighlightLengthEnd, grow);
            float thickness = MathHelper.Lerp(OreShortswordTuning.HighlightThicknessStart, OreShortswordTuning.HighlightThicknessEnd, grow) * swordScale;

            Vector2 middle = butt + direction * (shaftLength * 0.5f);
            Vector2 center = middle + direction * ((length - startLength) * OreShortswordTuning.HighlightForward);

            Color tint = Color.Lerp(Color.White, OreShortswordMetals.Spec(column).Tint, OreShortswordTuning.HighlightTint);
            // Additive (alpha 0) or a normal alpha blend; the normal one keeps the PNG's semi-transparent pixels semi-transparent.
            Color color = OreShortswordTuning.HighlightAdditive ? new Color(tint.R, tint.G, tint.B, 0) * opacity : tint * opacity;

            SpriteEffects effects = direction.X < 0f ? SpriteEffects.FlipVertically : SpriteEffects.None;   // keeps the art's top side up when stabbing left
            Vector2 scale = new Vector2(length / art.SourceDiagonal, thickness);
            Main.EntitySpriteDraw(texture, center - Main.screenPosition, null, color, direction.ToRotation(), texture.Size() * 0.5f, scale, effects, 0);
        }
    }
}