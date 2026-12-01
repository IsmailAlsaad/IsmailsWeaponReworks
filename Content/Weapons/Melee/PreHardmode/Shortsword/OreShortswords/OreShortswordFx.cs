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
        /// The highlight over the sword sprite, additive. strikeTick is 0 on the tick the sword shoots out (full opacity); from there it
        /// stretches along the stab direction and fades to nothing over HighlightTicks. A null texture (the PNG is missing) draws nothing.
        /// </summary>
        public static void DrawHighlight(Texture2D art, Vector2 butt, Vector2 direction, float shaftLength, float swordScale, int strikeTick, int column)
        {
            if (Main.dedServ || art == null || strikeTick < 0)
                return;

            float t = strikeTick / (float)Math.Max(1, OreShortswordTuning.HighlightTicks);
            if (t >= 1f)
                return;

            float opacity = (1f - (float)Math.Pow(t, Math.Max(0.01f, OreShortswordTuning.HighlightFadePower))) * OreShortswordTuning.HighlightOpacity;
            if (opacity <= 0f)
                return;

            float grow = 1f - (1f - t) * (1f - t);   // stretches fast, then slows
            float startLength = shaftLength * OreShortswordTuning.HighlightLengthStart;
            float length = MathHelper.Lerp(startLength, shaftLength * OreShortswordTuning.HighlightLengthEnd, grow);
            float thickness = MathHelper.Lerp(OreShortswordTuning.HighlightThicknessStart, OreShortswordTuning.HighlightThicknessEnd, grow) * swordScale;

            Vector2 middle = butt + direction * (shaftLength * 0.5f);
            Vector2 center = middle + direction * ((length - startLength) * OreShortswordTuning.HighlightForward);

            Color tint = Color.Lerp(Color.White, OreShortswordMetals.Spec(column).Tint, OreShortswordTuning.HighlightTint);
            Color color = new Color(tint.R, tint.G, tint.B, 0) * opacity;   // alpha 0 = additive

            SpriteEffects effects = direction.X < 0f ? SpriteEffects.FlipVertically : SpriteEffects.None;   // keeps the art's top side up when stabbing left
            Vector2 scale = new Vector2(length / art.Width, thickness / art.Height);
            Main.EntitySpriteDraw(art, center - Main.screenPosition, null, color, direction.ToRotation(), art.Size() * 0.5f, scale, effects, 0);
        }
    }
}