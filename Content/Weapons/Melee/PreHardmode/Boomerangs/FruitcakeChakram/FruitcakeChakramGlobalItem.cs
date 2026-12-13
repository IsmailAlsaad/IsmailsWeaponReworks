using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using IsmailsWeaponReworks.Common.Rework;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.FruitcakeChakram
{
    /// <summary>
    /// Overhauls the vanilla Fruitcake Chakram: it throws FruitcakeChakramProjectile, which flies and returns like the Thorn Chakram, spitting rings of candies
    /// (the Candy Cane Sword's, drawn as random fruits) while it spins, latches onto the first enemy it hits, shreds it, then explodes into two rings of
    /// candies. Only one can be in the air. Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class FruitcakeChakramGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.FruitcakeChakram);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<FruitcakeChakramProjectile>();
            item.shootSpeed = FruitcakeChakramTuning.ThrowSpeed;
            item.autoReuse = true;
            item.damage = 10;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<FruitcakeChakramProjectile>()] <= 0;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Shoot only runs on the throwing player's own client; the projectile is then synced to everyone else.
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, FruitcakeChakramTuning.ThrowRange);
            return false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            //tooltips.Add(new TooltipLine(Mod, "FruitcakeChakram1", "Spits rings of candy while it spins"));
            //tooltips.Add(new TooltipLine(Mod, "FruitcakeChakram2", "Latches onto the first enemy it hits, shreds it, then explodes into candy"));
        }
    }
}