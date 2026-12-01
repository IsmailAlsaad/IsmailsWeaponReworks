using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords
{
    /// <summary>
    /// ShortswordHighlight.png is drawn like the sword sprites: a diagonal streak pointing up-right. A sprite cannot be stretched along a
    /// diagonal, so the first time it is needed the PNG is turned 45 degrees (bilinear, on the premultiplied pixels, so semi-transparent
    /// pixels stay as they are) into a second texture whose streak lies along x. That one is stretched along the stab. Client only.
    /// </summary>
    public class OreShortswordHighlightArt : ModSystem
    {
        Texture2D baked;
        Asset<Texture2D> source;
        bool tried;

        /// <summary>The PNG's diagonal in pixels: the length of its streak (the baked texture's streak is this long).</summary>
        public float SourceDiagonal { get; private set; } = 1f;

        /// <summary>The turned texture, or null while the PNG is missing or not loaded.</summary>
        public Texture2D Horizontal()
        {
            if (baked != null)
                return baked;
            if (Main.dedServ)
                return null;

            if (!tried)
            {
                tried = true;
                ModContent.RequestIfExists(OreShortswordFx.HighlightPath, out source);
            }
            if (source == null || !source.IsLoaded)
                return null;

            Texture2D original = source.Value;
            int w = original.Width;
            int h = original.Height;
            Color[] data = new Color[w * h];
            original.GetData(data);

            SourceDiagonal = (float)Math.Sqrt(w * w + h * h);
            int size = (int)Math.Ceiling(SourceDiagonal) + 2;
            Color[] result = new Color[size * size];
            float cos = (float)Math.Sqrt(0.5);   // 45 degrees clockwise on the screen: the up-right diagonal ends up pointing right
            float sin = cos;
            float middle = size * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f - middle;
                    float py = y + 0.5f - middle;
                    float sx = px * cos + py * sin + w * 0.5f;     // the inverse turn: where this pixel comes from in the PNG
                    float sy = -px * sin + py * cos + h * 0.5f;
                    result[y * size + x] = Sample(data, w, h, sx, sy);
                }
            }

            baked = new Texture2D(Main.graphics.GraphicsDevice, size, size);
            baked.SetData(result);
            return baked;
        }

        static Color Sample(Color[] data, int w, int h, float x, float y)
        {
            float fx = x - 0.5f;
            float fy = y - 0.5f;
            int x0 = (int)Math.Floor(fx);
            int y0 = (int)Math.Floor(fy);
            float tx = fx - x0;
            float ty = fy - y0;
            Vector4 sum = Vector4.Zero;
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < 2; i++)
                {
                    int px = x0 + i;
                    int py = y0 + j;
                    if (px < 0 || py < 0 || px >= w || py >= h)
                        continue;
                    float weight = (i == 0 ? 1f - tx : tx) * (j == 0 ? 1f - ty : ty);
                    sum += data[py * w + px].ToVector4() * weight;
                }
            }
            return new Color(sum);
        }

        public override void Unload()
        {
            Texture2D old = baked;
            baked = null;
            source = null;
            if (old != null)
                Main.QueueMainThreadAction(() => old.Dispose());
        }
    }
}