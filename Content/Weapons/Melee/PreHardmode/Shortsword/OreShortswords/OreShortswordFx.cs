using IsmailsWeaponReworks.Common;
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
        /// The highlight over the sword sprite: the same art layout as the sword sprites, drawn with exactly the sword's pose (SpearPose.DrawSprite),
        /// so it lies directly on top of it, scaled evenly about its middle. strikeTick is 0 on the tick the sword shoots out (full opacity); from
        /// there it grows from HighlightScaleStart to HighlightScaleEnd while fading to nothing over HighlightTicks. A null texture (the PNG is missing) draws nothing.
        /// </summary>
        public static void DrawHighlight(Texture2D art, Vector2 butt, float rotation, int spriteDirection, float swordScale, int strikeTick, int column)
        {
            DrawHighlight(art, butt, rotation, spriteDirection, swordScale, strikeTick, Color.Lerp(Color.White, OreShortswordMetals.Spec(column).Tint, OreShortswordTuning.HighlightTint));
        }

        /// <summary>The same highlight with the tint given (the Gladius has no metal column).</summary>
        public static void DrawHighlight(Texture2D art, Vector2 butt, float rotation, int spriteDirection, float swordScale, int strikeTick, Color tint)
        {
            if (Main.dedServ || art == null || strikeTick < 0)
                return;

            float t = strikeTick / (float)Math.Max(1, OreShortswordTuning.HighlightTicks);
            if (t >= 1f)
                return;

            float opacity = (1f - (float)Math.Pow(t, Math.Max(0.01f, OreShortswordTuning.HighlightFadePower))) * OreShortswordTuning.HighlightOpacity;
            if (opacity <= 0f)
                return;

            float grow = 1f - (1f - t) * (1f - t);   // grows fast, then slows
            float scale = swordScale * MathHelper.Lerp(OreShortswordTuning.HighlightScaleStart, OreShortswordTuning.HighlightScaleEnd, grow);

            // Additive (alpha 0) or a normal alpha blend; the normal one keeps the PNG's semi-transparent pixels semi-transparent.
            Color color = OreShortswordTuning.HighlightAdditive ? new Color(tint.R, tint.G, tint.B, 0) * opacity : tint * opacity;

            // The last argument keeps the middle of the sprite where the sword's middle is, so it grows from the center.
            SpearPose.DrawSprite(art, butt, rotation, spriteDirection, scale, color, 0f, default, swordScale);
        }
    }
}