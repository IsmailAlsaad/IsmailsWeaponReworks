using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>
    /// Hands out the Gladius's PNGs (premultiplied, null while a file is missing so nothing crashes before Ismail's art exists):
    /// GladiusHighlight (over the sword), GladiusJavelin (optional: the vanilla Bone Javelin is used until it exists),
    /// GladiusJavelinHighlight (over the javelin) and GladiusJavelinCloth (10x10). Client only.
    /// </summary>
    public class GladiusArt : ModSystem
    {
        public static string Folder => "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Shortsword/Gladius/";

        PremultipliedTexture highlight;
        PremultipliedTexture javelin;
        PremultipliedTexture javelinHighlight;
        PremultipliedTexture cloth;

        public Texture2D Highlight() => (highlight ??= new PremultipliedTexture(Folder + "GladiusHighlight", "GladiusHighlight.png")).Texture();
        public Texture2D Javelin() => (javelin ??= new PremultipliedTexture(Folder + "GladiusJavelin", "GladiusJavelin.png")).Texture();
        public Texture2D JavelinHighlight() => (javelinHighlight ??= new PremultipliedTexture(Folder + "GladiusJavelinHighlight", "GladiusJavelinHighlight.png")).Texture();
        public Texture2D Cloth() => (cloth ??= new PremultipliedTexture(Folder + "GladiusJavelinCloth", "GladiusJavelinCloth.png")).Texture();

        public override void Unload()
        {
            highlight?.Dispose();
            javelin?.Dispose();
            javelinHighlight?.Dispose();
            cloth?.Dispose();
            highlight = null;
            javelin = null;
            javelinHighlight = null;
            cloth = null;
        }
    }
}