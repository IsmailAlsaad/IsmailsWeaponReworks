using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Ruler
{
    /// <summary>
    /// Overhauls the Ruler (vanilla ItemID.Ruler, a shortsword sold by the Goblin Tinkerer): left click starts a RulerThrustProjectile, the
    /// ore shortswords' stab burst with a ruler that gets one section longer every RulerTuning.HitsPerSection hits and breaks
    /// BreakSections off into fragments when the player is hurt (RulerPlayer). Recipe, shop and base stats stay vanilla.
    /// </summary>
    public class RulerGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.Ruler);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<RulerThrustProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the ruler
            item.channel = false;
            item.autoReuse = true;                // hold the button to keep stabbing
            item.UseSound = null;                 // the projectile plays its own sounds
        }

        // One burst at a time, and not during the cooldown after it.
        public override bool CanUseItem(Item item, Player player)
        {
            return ThrustPlayer.CanUse(player, item.type, ModContent.ProjectileType<RulerThrustProjectile>());
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Shoot only runs on the attacking player's own client; the projectile is then synced to everyone else. ai[0] = seed (the angle
            // variance) + 10000 * the ruler's section count, ai[1] = 0, ai[2] = the aim in the player's own frame.
            int sections = player.GetModPlayer<RulerPlayer>().Sections;
            int seed = Main.rand.Next(10000);
            int stabDamage = Math.Max(1, (int)(damage * RulerTuning.DamageMultiplier));
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, stabDamage, knockback, player.whoAmI, seed + 10000 * sections, 0f, HeldAim.Capture(player));
            return false;
        }
    }
}