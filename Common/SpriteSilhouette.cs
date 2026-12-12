using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// A flat copy of a sprite: every pixel white, keeping the sprite's alpha (premultiplied, like the game's own textures). Tint it with a color to get a
    /// solid outline (draw it shifted around the sprite) or a hit-flash (draw it on top). Made once per source texture and kept until the mod unloads.
    /// Client only, call it from drawing code (it reads the pixels on first use).
    /// </summary>
    public class SpriteSilhouette : ModSystem
    {
        readonly Dictionary<Texture2D, Texture2D> cache = new Dictionary<Texture2D, Texture2D>();

        /// <summary>The silhouette of 'source', or null on a server or for a missing texture.</summary>
        public static Texture2D Of(Texture2D source)
        {
            if (Main.dedServ || source == null || source.IsDisposed)
                return null;

            SpriteSilhouette system = ModContent.GetInstance<SpriteSilhouette>();
            if (system.cache.TryGetValue(source, out Texture2D result) && !result.IsDisposed)
                return result;

            Color[] data = new Color[source.Width * source.Height];
            source.GetData(data);
            for (int i = 0; i < data.Length; i++)
            {
                byte a = data[i].A;
                data[i] = new Color(a, a, a, a);
            }
            result = new Texture2D(Main.graphics.GraphicsDevice, source.Width, source.Height);
            result.SetData(data);
            system.cache[source] = result;
            return result;
        }

        public override void Unload()
        {
            foreach (Texture2D texture in cache.Values)
            {
                Texture2D old = texture;
                Main.QueueMainThreadAction(() => old.Dispose());
            }
            cache.Clear();
        }

        public override void OnWorldUnload()
        {
            foreach (Texture2D texture in cache.Values)
            {
                Texture2D old = texture;
                Main.QueueMainThreadAction(() => old.Dispose());
            }
            cache.Clear();
        }
    }
}