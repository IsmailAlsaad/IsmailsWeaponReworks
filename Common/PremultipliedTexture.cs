using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// One PNG handed out with PREMULTIPLIED pixels (the game's blending expects a pixel's color to already be multiplied by its alpha). If
    /// the PNG came in with straight alpha (a semi-transparent white pixel still full white), soft pixels draw as solid white; then a
    /// premultiplied copy is made once and used instead (and logged). Loaded with RequestIfExists, so a missing PNG gives null, never a
    /// crash. Client only: create it on first use and call Dispose from the owning ModSystem's Unload. Extracted from the ore shortswords'
    /// highlight when the Ruler needed the same thing.
    /// </summary>
    public class PremultipliedTexture
    {
        readonly string path;
        readonly string logName;
        Texture2D baked;   // only when the PNG had to be premultiplied
        Texture2D result;  // what Texture() hands out
        Asset<Texture2D> source;
        bool tried;

        /// <param name="path">The asset path without ".png" ("IsmailsWeaponReworks/Content/...").</param>
        /// <param name="logName">The name used in the log line (for example "RulerHighlight.png").</param>
        public PremultipliedTexture(string path, string logName)
        {
            this.path = path;
            this.logName = logName;
        }

        /// <summary>The texture with premultiplied pixels, or null while the PNG is missing or not loaded yet.</summary>
        public Texture2D Texture()
        {
            if (result != null)
                return result;
            if (Main.dedServ)
                return null;

            if (!tried)
            {
                tried = true;
                ModContent.RequestIfExists(path, out source);
            }
            if (source == null || !source.IsLoaded)
                return null;

            Texture2D original = source.Value;
            Color[] data = new Color[original.Width * original.Height];
            original.GetData(data);

            // A premultiplied pixel never has a color channel above its alpha; a straight-alpha one (white at half alpha) does.
            bool straight = false;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i].R > data[i].A || data[i].G > data[i].A || data[i].B > data[i].A)
                {
                    straight = true;
                    break;
                }
            }

            if (!straight)
            {
                result = original;
                return result;
            }

            for (int i = 0; i < data.Length; i++)
            {
                Color c = data[i];
                data[i] = new Color((byte)(c.R * c.A / 255), (byte)(c.G * c.A / 255), (byte)(c.B * c.A / 255), c.A);
            }
            baked = new Texture2D(Main.graphics.GraphicsDevice, original.Width, original.Height);
            baked.SetData(data);
            result = baked;
            ModLoader.GetMod("IsmailsWeaponReworks").Logger.Info(logName + " came in with straight alpha: using a premultiplied copy.");
            return result;
        }

        /// <summary>Drops the texture (the baked copy is disposed on the main thread). Call from the owner's Unload.</summary>
        public void Dispose()
        {
            Texture2D old = baked;
            baked = null;
            result = null;
            source = null;
            tried = false;
            if (old != null)
                Main.QueueMainThreadAction(() => old.Dispose());
        }
    }
}