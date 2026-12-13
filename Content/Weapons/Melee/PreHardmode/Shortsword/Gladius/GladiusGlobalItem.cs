using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>
    /// Overhauls the vanilla Gladius exactly like the ore shortswords: the item stabs nothing itself. Left click starts a GladiusThrustProjectile
    /// (the held sword): a burst of stabs toward the cursor, each a little off the aim, then a short cooldown. Every 10th stab that hits calls
    /// up a GladiusJavelinProjectile from the ground under the enemy (see GladiusPlayer). Recipe, drops and base stats stay vanilla.
    /// </summary>
    public class GladiusGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.Gladius);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<GladiusThrustProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the sword
            item.channel = false;
            item.autoReuse = true;                // hold the button to keep stabbing
            item.UseSound = null;                 // the projectile plays its own sounds
            item.damage = 11;
        }

        // One burst at a time, and not during the cooldown after it.
        public override bool CanUseItem(Item item, Player player)
        {
            return ThrustPlayer.CanUse(player, item.type, ModContent.ProjectileType<GladiusThrustProjectile>());
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Shoot only runs on the attacking player's own client; the projectile is then synced to everyone else. ai[0] = seed (the angle
            // variance every machine derives the same way), ai[1] = 0, ai[2] = the aim in the player's own frame.
            int seed = Main.rand.Next(10000);
            int stabDamage = System.Math.Max(1, (int)(damage * OreShortswordTuning.DamageMultiplier));
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, stabDamage, knockback, player.whoAmI, seed, 0f, HeldAim.Capture(player));
            return false;
        }
    }
}