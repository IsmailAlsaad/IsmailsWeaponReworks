using System.Collections.Generic;
using IsmailsWeaponReworks.Common.Rework;
using IsmailsWeaponReworks.Common.Umbrella;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Umbrella
{
    /// <summary>
    /// Overhauls the Umbrella (vanilla ItemID.Umbrella): no stab. It is held closed toward the cursor (UmbrellaHeldProjectile) and
    /// holding left click opens it (UmbrellaPlayer), without an item use animation. Shop and base stats stay vanilla.
    /// </summary>
    public class UmbrellaGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.Umbrella);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot;
            item.holdStyle = ItemHoldStyleID.None; // the held projectile draws the umbrella
            item.autoReuse = false;
            item.noMelee = true;
            item.noUseGraphic = true;
            item.UseSound = null;
        }

        // The item is never "used". This is only asked for a real click (not on the UI), so it is where opening starts.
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
                line.Text = Mod.GetLocalization("Umbrella.Tooltip",
                    () => "Hold to open: aim it up to fall slowly\nThe opening canopy knocks enemies away and deflects projectiles").Value;
        }
    }
}