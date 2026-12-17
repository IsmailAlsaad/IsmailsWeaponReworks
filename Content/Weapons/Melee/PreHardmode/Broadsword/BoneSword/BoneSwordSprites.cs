using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// Ismail's Bone Sword art: IntactBoneSword.png (50 x 50) and BrokenBoneSwordHandle.png (50 x 50), both with the hilt in the bottom-left corner
    /// and the tip in the top-right one like a vanilla sword sprite, so the same hand and the same blade length fit both. Null until the file exists:
    /// the vanilla Bone Sword sprite is used then. Visual only, nothing synced.
    /// </summary>
    public static class BoneSwordSprites
    {
        public static string Folder => "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/BoneSword/";

        static Asset<Texture2D> intact;
        static Asset<Texture2D> handle;
        static bool triedIntact;
        static bool triedHandle;
        static Asset<Texture2D> edge;
        static bool triedEdge;

        public static Texture2D Intact
        {
            get
            {
                if (Main.dedServ)
                    return null;
                if (!triedIntact)
                {
                    triedIntact = true;
                    ModContent.RequestIfExists<Texture2D>(Folder + "IntactBoneSword", out intact, AssetRequestMode.ImmediateLoad);
                }
                return intact != null && intact.IsLoaded ? intact.Value : null;
            }
        }

        public static Texture2D Handle
        {
            get
            {
                if (Main.dedServ)
                    return null;
                if (!triedHandle)
                {
                    triedHandle = true;
                    ModContent.RequestIfExists<Texture2D>(Folder + "BrokenBoneSwordHandle", out handle, AssetRequestMode.ImmediateLoad);
                }
                return handle != null && handle.IsLoaded ? handle.Value : null;
            }
        }

        // BrokenBoneSwordEdge.png (24 x 24, the snapped-off edge), null until the file exists.
        public static Texture2D Edge
        {
            get
            {
                if (Main.dedServ)
                    return null;
                if (!triedEdge)
                {
                    triedEdge = true;
                    ModContent.RequestIfExists<Texture2D>(Folder + "BrokenBoneSwordEdge", out edge, AssetRequestMode.ImmediateLoad);
                }
                return edge != null && edge.IsLoaded ? edge.Value : null;
            }
        }

        // Called from BoneSwordGlobalItem.Unload so a reload never keeps a texture of the unloaded mod.
        public static void Unload()
        {
            intact = null;
            handle = null;
            triedIntact = false;
            triedHandle = false;
            edge = null;
            triedEdge = false;
        }
    }
}