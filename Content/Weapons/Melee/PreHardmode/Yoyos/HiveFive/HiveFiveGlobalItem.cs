using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Yoyos.HiveFive
{
    /// <summary>
    /// The Hive-Five rework (vanilla ItemID.HiveFive): everything shared is in YoyoGlobalItem, this only names the item. Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class HiveFiveGlobalItem : YoyoGlobalItem
    {
        protected override int YoyoItemType => ItemID.HiveFive;
        public override void SetDefaults(Item item)
        {
            base.SetDefaults(item);
            item.damage = 16;
        }
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            tooltips.RemoveAll(line => line.Mod == "Terraria" && line.Name.StartsWith("Tooltip"));
            tooltips.Add(new TooltipLine(Mod, "HiveFive1", "Left click to perform Around the World"));
            tooltips.Add(new TooltipLine(Mod, "HiveFive2", "Hold right click to charge the yoyo with a Sleeper hold"));
            //tooltips.Add(new TooltipLine(Mod, "HiveFive3", "A charged Around the World spins longer, sends out bees and gives Honey for every enemy hit"));
        }
    }
}
