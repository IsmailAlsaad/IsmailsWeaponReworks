using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>
    /// The Tentacle Spike (vanilla TentacleSpike): the item swings nothing itself. A click starts one whole cycle
    /// (TentacleSpikeSwingProjectile: grow, down swing, up swing, shrink, pause). Stats, price and source stay vanilla.
    /// </summary>
    public class TentacleSpikeGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.TentacleSpike);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<TentacleSpikeSwingProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // also stops the vanilla spike embedding
            item.noUseGraphic = true;
            item.channel = false;
            item.autoReuse = true;
            item.UseSound = null;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<TentacleSpikeSwingProjectile>()] == 0;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            TentacleSpikeSwingProjectile.Spawn(player, source, damage, knockback);
            return false;
        }
    }
}