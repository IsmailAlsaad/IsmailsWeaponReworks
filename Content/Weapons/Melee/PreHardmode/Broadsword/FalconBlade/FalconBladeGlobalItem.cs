using IsmailsWeaponReworks.Common.Rework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>
    /// The Falcon Blade rework: the item itself swings nothing. While it is held a FalconBladeSwingProjectile (spawned by FalconBladePlayer)
    /// holds and swings it, and every swing throws a copy of the blade. Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class FalconBladeGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.FalconBlade);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;
            item.noUseGraphic = true;
            item.channel = false;
            item.UseSound = null;
        }

        // The item is never "used": the held blade watches the button itself.
        public override bool CanUseItem(Item item, Player player)
        {
            return false;
        }
    }
}