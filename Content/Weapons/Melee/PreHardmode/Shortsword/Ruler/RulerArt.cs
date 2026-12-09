using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Ruler
{
    /// <summary>Hands out the Ruler's art: RulerSections.png (the cap / body / bottom sheet) and RulerHighlight.png (premultiplied). Null while a PNG is missing. Client only.</summary>
    public class RulerArt : ModSystem
    {
        PremultipliedTexture highlight;
        Asset<Texture2D> sections;
        bool triedSections;

        public Texture2D Highlight()
        {
            if (Main.dedServ)
                return null;
            highlight ??= new PremultipliedTexture(RulerFx.HighlightPath, "RulerHighlight.png");
            return highlight.Texture();
        }

        public Texture2D Sections()
        {
            if (Main.dedServ)
                return null;
            if (!triedSections)
            {
                triedSections = true;
                ModContent.RequestIfExists(RulerFx.SectionsPath, out sections);
            }
            return sections != null && sections.IsLoaded ? sections.Value : null;
        }

        public override void Unload()
        {
            highlight?.Dispose();
            highlight = null;
            sections = null;
            triedSections = false;
        }
    }
}