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
    /// Overhauls the vanilla Flymeal (ItemID.Flymeal): the item itself fires and hits nothing (so vanilla's own melee hit, its 5 second Stinky and
    /// its town NPC rule never run; the swing projectile redoes all of them). Left click starts a FlymealSwingProjectile. Recipe, drops and base
    /// stats stay vanilla.
    /// </summary>
    public class FlymealGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.Flymeal);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<FlymealSwingProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the sword
            item.channel = false;
            item.autoReuse = true;                // hold the button to keep swinging
            item.UseSound = null;                 // the projectile plays its own sounds
        }

        // One swing at a time.
        public override bool CanUseItem(Item item, Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<FlymealSwingProjectile>()] <= 0;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Shoot only runs on the attacking player's own client; the projectile is then synced to everyone else.
            FlymealPlayer state = player.GetModPlayer<FlymealPlayer>();
            bool combo = state.LastPhase >= 0 && Main.GameUpdateCount - state.LastEndTick <= (uint)FlymealTuning.ComboTicks;

            // The aim is captured here, once, and travels in the spawn packet (ai[2]) so every machine poses the same swing. It is kept in the
            // player's own frame (mirrored when gravity is flipped), like the arm angles; the whole swing is relative to it.
            Vector2 toMouse = Main.MouseWorld - player.MountedCenter;
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : (player.direction >= 0 ? 0f : MathHelper.Pi);
            if (player.gravDir == -1f)
                aim = -aim;

            // Alternate: a swing right after a down swing goes up; anything else (fresh combo, after an up swing) goes down.
            bool afterDown = combo && state.LastPhase == (int)FlymealSwingProjectile.Phase.SwingDown;
            FlymealSwingProjectile.Phase phase = afterDown ? FlymealSwingProjectile.Phase.SwingUp : FlymealSwingProjectile.Phase.SwingDown;
            float startArm = combo ? state.LastEndArm : MathHelper.ToRadians(FlymealTuning.RestArmDeg); // relative to the aim

            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, damage, knockback, player.whoAmI, (float)phase, startArm, aim);
            return false;
        }
    }
}