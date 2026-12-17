using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// The two half sprites for the throw, the thrown half and the one-half swing. The screw is the centre of each canvas. Until both files
    /// exist, every user gets the vanilla sprite.
    /// </summary>
    public class StylishScissorsArt : ModSystem
    {
        static Asset<Texture2D> upper;
        static Asset<Texture2D> lower;

        public static bool Ready => upper?.IsLoaded == true && lower?.IsLoaded == true;

        public static Asset<Texture2D> Half(bool upperHalf)
        {
            if (Ready)
                return upperHalf ? upper : lower;
            Main.instance.LoadItem(ItemID.StylistKilLaKillScissorsIWish);
            return TextureAssets.Item[ItemID.StylistKilLaKillScissorsIWish];
        }

        public override void Load()
        {
            if (Main.dedServ)
                return;
            string folder = "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/StylishScissors/StylishScissors_";
            ModContent.RequestIfExists<Texture2D>(folder + "UpperHalf", out upper);
            ModContent.RequestIfExists<Texture2D>(folder + "LowerHalf", out lower);
        }

        public override void Unload()
        {
            upper = null;
            lower = null;
        }
    }
}
