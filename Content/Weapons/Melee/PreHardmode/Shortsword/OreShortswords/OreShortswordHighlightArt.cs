using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords
{
    /// <summary>
    /// Hands out ShortswordHighlight.png, making sure its pixels are PREMULTIPLIED (the game's blending expects a pixel's color to already be
    /// multiplied by its alpha). If the PNG came in with straight alpha (a semi-transparent white pixel still full white), soft pixels draw
    /// as solid white; then a premultiplied copy is made once and used instead (and logged). Client only.
    /// </summary>
    public class OreShortswordHighlightArt : ModSystem
    {
        PremultipliedTexture art;   // created on first use (client only); the premultiply check lives in Common/PremultipliedTexture

        /// <summary>The highlight texture with premultiplied pixels, or null while the PNG is missing or not loaded.</summary>
        public Texture2D Texture()
        {
            if (Main.dedServ)
                return null;
            art ??= new PremultipliedTexture(OreShortswordFx.HighlightPath, "ShortswordHighlight.png");
            return art.Texture();
        }

        public override void Unload()
        {
            art?.Dispose();
            art = null;
        }
    }
}