using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// The Bat Bat (vanilla BatBat): the item swings nothing itself. A click starts one heavy swing
    /// (BatBatSwingProjectile: wind-up, hold, slam, recovery); holding the button chains the next one. Stats, price and source stay vanilla.
    /// </summary>
    public class BatBatGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.BatBat);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<BatBatSwingProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the swing projectile does all the hitting
            item.noUseGraphic = true;
            item.channel = false;
            item.autoReuse = true;
            item.UseSound = null;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<BatBatSwingProjectile>()] == 0;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            BatBatSwingProjectile.Spawn(player, source, damage, knockback);
            return false;
        }
    }
}