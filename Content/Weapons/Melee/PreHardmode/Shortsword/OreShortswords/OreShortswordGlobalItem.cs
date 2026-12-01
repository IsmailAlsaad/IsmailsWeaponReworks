using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords
{
    /// <summary>
    /// Overhauls the eight ore shortswords (Copper, Tin, Iron, Lead, Silver, Tungsten, Gold and Platinum; vanilla item types): the item itself
    /// stabs nothing. Left click starts an OreShortswordThrustProjectile (the held sword): a burst of 2 / 3 / 4 / 6 stabs toward the cursor
    /// (copper and tin / iron and lead / silver and tungsten / gold and platinum), each a little off the aim, then a short cooldown. Recipe,
    /// drops and base stats stay vanilla.
    /// </summary>
    public class OreShortswordGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, OreShortswordMetals.ColumnOf(entity.type) >= 0);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<OreShortswordThrustProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the sword
            item.channel = false;
            item.autoReuse = true;                // hold the button to keep stabbing
            item.UseSound = null;                 // the projectile plays its own sounds
        }

        // One burst at a time, and not during the cooldown after it.
        public override bool CanUseItem(Item item, Player player)
        {
            return ThrustPlayer.CanUse(player, item.type, ModContent.ProjectileType<OreShortswordThrustProjectile>());
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Shoot only runs on the attacking player's own client; the projectile is then synced to everyone else. ai[0] = seed (the angle
            // variance every machine derives the same way) + 10000 * the metal's column, ai[1] = 0, ai[2] = the aim in the player's own frame.
            int column = Math.Max(0, OreShortswordMetals.ColumnOf(item.type));
            int seed = Main.rand.Next(10000);
            int stabDamage = Math.Max(1, (int)(damage * OreShortswordTuning.DamageMultiplier));
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, stabDamage, knockback, player.whoAmI, seed + 10000 * column, 0f, HeldAim.Capture(player));
            return false;
        }
    }
}