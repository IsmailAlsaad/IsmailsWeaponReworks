using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ExoticScimitar
{
    /// <summary>
    /// The Exotic Scimitar (vanilla DyeTradersScimitar): the item swings nothing itself. A click starts an up swing
    /// (ExoticScimitarSwingProjectile), which chains into the down swing while the button is held. Stats, price and source stay vanilla.
    /// </summary>
    public class ExoticScimitarGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.DyeTradersScimitar);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<ExoticScimitarSwingProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;
            item.noUseGraphic = true;
            item.channel = false;
            item.autoReuse = true;
            item.UseSound = null;
            item.damage = 15;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<ExoticScimitarSwingProjectile>()] == 0;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            ExoticScimitarSwingProjectile.Spawn(player, source, false, damage, knockback);
            return false;
        }
    }
}