using IsmailsWeaponReworks.Common.Rework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>
    /// Overhauls the vanilla Zombie Arm (ItemID.ZombieArm): the item itself swings nothing. While it is held, a ZombieArmBladeProjectile
    /// (spawned by ZombieArmPlayer) holds the arm for as long as it is in the hand and swings it while the left button is down: exactly the ore
    /// broadswords' swing and idle pose, with a faint sickly-green trail and a small flare on every hit. The right click (the grabbing arm)
    /// comes in the next patches. Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class ZombieArmGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.ZombieArm);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the arm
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