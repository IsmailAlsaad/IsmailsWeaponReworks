using System.Collections.Generic;
using IsmailsWeaponReworks.Common.Rework;
using IsmailsWeaponReworks.Common.Umbrella;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.TragicUmbrella
{
    /// <summary>The Tragic Umbrella (vanilla ItemID.TragicUmbrella): the Umbrella's rework, but a deflect sends back a tombstone.</summary>
    public class TragicUmbrellaGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.TragicUmbrella);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot;
            item.holdStyle = ItemHoldStyleID.None;
            item.autoReuse = false;
            item.noMelee = true;
            item.noUseGraphic = true;
            item.UseSound = null;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                player.GetModPlayer<UmbrellaPlayer>().OpenHeld = true;
            return false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            TooltipLine line = tooltips.Find(t => t.Mod == "Terraria" && t.Name == "Tooltip0");
            if (line != null)
                line.Text = Mod.GetLocalization("TragicUmbrella.Tooltip",
                    () => "Hold open to slow fall\nDeflects projectiles as tombstones").Value;
        }
    }
}