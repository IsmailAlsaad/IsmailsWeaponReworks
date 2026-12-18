using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using IsmailsWeaponReworks.Common.Rework;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// Overhauls the vanilla Flymeal (ItemID.Flymeal): the item itself swings nothing (so vanilla's own melee hit, its 5 second Stinky and its
    /// town NPC rule never run; the held FlymealBladeProjectile redoes all of them). While it is held, the blade (spawned by FlymealPlayer)
    /// swings while the left button is down, exactly like the ore swords. Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class FlymealGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.Flymeal);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the sword
            item.channel = false;
            item.UseSound = null;                 // the projectile plays its own sound
        }

        // The item is never "used": the held blade watches the button itself.
        public override bool CanUseItem(Item item, Player player)
        {
            return false;
        }
    }
}