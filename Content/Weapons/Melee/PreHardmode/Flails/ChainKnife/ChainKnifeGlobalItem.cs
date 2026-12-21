using IsmailsWeaponReworks.Common.Rework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    // The vanilla item stays; while it is held, ChainKnifeProjectile (spawned by ChainKnifePlayer) is the weapon.
    public class ChainKnifeGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.ChainKnife);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;
            item.noUseGraphic = true;
            item.channel = false;
            item.UseSound = null;
        }

        // The item is never "used": the projectile watches the button itself (from patch K2).
        public override bool CanUseItem(Item item, Player player)
        {
            return false;
        }
    }
}