using IsmailsWeaponReworks.Common.Rework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// Overhauls the vanilla Bone Sword: the item itself swings nothing. While it is held, a BoneSwordBladeProjectile (spawned by BoneSwordPlayer) holds
    /// the sword and swings it while the left button is down: one heavy slow swing while the sword is intact, fast short swings once it is broken (the
    /// intact sword breaks on the first enemy its heavy swing hits). Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class BoneSwordGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.BoneSword);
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

        public override void Unload()
        {
            BoneSwordSprites.Unload();
        }
    }
}