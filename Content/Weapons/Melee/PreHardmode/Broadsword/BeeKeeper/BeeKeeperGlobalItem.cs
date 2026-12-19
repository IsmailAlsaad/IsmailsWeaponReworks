using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using IsmailsWeaponReworks.Common.Rework;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BeeKeeper
{
    /// <summary>
    /// Overhauls the vanilla Bee Keeper (ItemID.BeeKeeper): the item itself fires and hits nothing (so the vanilla bees on hit never happen).
    /// While it is held, a BeeKeeperBladeProjectile (spawned by BeeKeeperBladePlayer) swings the sword like the ore broadswords, at the Bee Keeper's
    /// own swing speed. The passive swarm of bees lives in BeeKeeperPlayer. Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class BeeKeeperGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.BeeKeeper);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the sword
            item.channel = false;
            item.autoReuse = true;                // hold the button to keep swinging
            item.UseSound = null;                 // the projectile plays its own sounds
            item.damage = 20;
        }

        // The item is never "used": the held blade (BeeKeeperBladeProjectile) watches the button itself.
        public override bool CanUseItem(Item item, Player player)
        {
            return false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {

            tooltips.RemoveAll(line => line.Mod == "Terraria" && line.Name.StartsWith("Tooltip"));
                tooltips.Add(new TooltipLine(Mod, "BeeKeeper1", "Your bees will feed you honey after hitting an enemy"));
            //    tooltips.Add(new TooltipLine(Mod, "BeeKeeper3", "Hits send bees that latch on, sting and poison: the more hits, the more bees"));
            //    tooltips.Add(new TooltipLine(Mod, "BeeKeeper4", "Bees that gathered honey bring it back: a little health and the Honey buff"));
        }
    }
}