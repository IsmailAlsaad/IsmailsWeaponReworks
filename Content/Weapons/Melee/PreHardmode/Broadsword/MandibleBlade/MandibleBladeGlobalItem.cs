using IsmailsWeaponReworks.Common.Rework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>
    /// Overhauls the Mandible Blade (vanilla ItemID.AntlionClaw): no swing. It is held toward the cursor, its jaws open by
    /// themselves, and a click snaps them shut. Drops and base stats stay vanilla.
    /// </summary>
    public class MandibleBladeGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.AntlionClaw);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot;
            item.holdStyle = ItemHoldStyleID.None; // the held projectile draws the blade
            item.autoReuse = false;
            item.noMelee = true;
            item.noUseGraphic = true;
            item.UseSound = null;
            item.damage = 43;
        }

        // The item is never "used". This is only asked for a real click (not on the UI).
        public override bool CanUseItem(Item item, Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                player.GetModPlayer<MandibleBladePlayer>().Clicked = true;
            return false;
        }
    }
}