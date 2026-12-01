using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords
{
    /// <summary>The eight ore shortswords: item type to metal column and back (columns are the ore broadswords' 0..7: copper, tin, iron, lead, silver, tungsten, gold, platinum). The metal's colors are the broadswords' (OreSwordMetals.Spec).</summary>
    public static class OreShortswordMetals
    {
        public const int MetalCount = 8;

        /// <summary>The metal's column (0..7) for a vanilla item, or -1 when the item is not one of the eight ore shortswords.</summary>
        public static int ColumnOf(int itemType)
        {
            switch (itemType)
            {
                case ItemID.CopperShortsword: return 0;
                case ItemID.TinShortsword: return 1;
                case ItemID.IronShortsword: return 2;
                case ItemID.LeadShortsword: return 3;
                case ItemID.SilverShortsword: return 4;
                case ItemID.TungstenShortsword: return 5;
                case ItemID.GoldShortsword: return 6;
                case ItemID.PlatinumShortsword: return 7;
                default: return -1;
            }
        }

        public static int ItemOf(int column)
        {
            switch (column)
            {
                case 1: return ItemID.TinShortsword;
                case 2: return ItemID.IronShortsword;
                case 3: return ItemID.LeadShortsword;
                case 4: return ItemID.SilverShortsword;
                case 5: return ItemID.TungstenShortsword;
                case 6: return ItemID.GoldShortsword;
                case 7: return ItemID.PlatinumShortsword;
                default: return ItemID.CopperShortsword;
            }
        }

        public static OreSpec Spec(int column)
        {
            return OreSwordMetals.Spec(column);
        }
    }
}