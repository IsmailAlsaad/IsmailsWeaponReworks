using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using IsmailsWeaponReworks.Common.Rework;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Starfury
{
    /// <summary>
    /// Overhauls the vanilla Starfury: the item itself fires nothing. While it is held, a StarfuryBladeProjectile (spawned by StarfuryBladePlayer)
    /// swings the sword like the ore broadswords at the Starfury's own swing speed (left click), and right click puts the same blade in its call
    /// pose, which sends a star hopping from the blade tip to a point in front of the player; the sword's charge (from blade hits) sets its tier.
    /// Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class StarfuryGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.Starfury);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the sword
            item.channel = false;
            item.autoReuse = true;                // hold the button to keep swinging
            item.UseSound = null;                 // the projectile plays its own sounds
            item.damage = 14;
        }

        // The item is never "used": the held blade (StarfuryBladeProjectile) watches both buttons itself (left swings, right calls a star).
        public override bool CanUseItem(Item item, Player player)
        {
            return false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            tooltips.RemoveAll(line => line.Mod == "Terraria" && line.Name.StartsWith("Tooltip"));
            tooltips.Add(new TooltipLine(Mod, "Starfury1", "Right click to call a star"));
            tooltips.Add(new TooltipLine(Mod, "Starfury2", "Hit a star with a swing to bat it"));
            //tooltips.Add(new TooltipLine(Mod, "Starfury3", $"Each swing that hits an enemy charges the sword ({StarfuryTuning.HitsPerLevel} hits per level); tossing a star spends the charge on a higher tier star"));
        }
    }
}