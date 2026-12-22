using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// Overhauls the vanilla Stylish Scissors: the item itself swings nothing and throws nothing. Left click starts a
    /// StylishScissorsSnipProjectile (the held pair of blades): they come out open, lunge along the aim and snip shut. Recipe, drops and base
    /// stats stay vanilla. The vanilla throw on release is gone (the right click throw comes in a later patch).
    /// </summary>
    public class StylishScissorsGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.StylistKilLaKillScissorsIWish);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<StylishScissorsSnipProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot; // the held projectile moves the arm itself
            item.noMelee = true;                  // the projectile is the weapon
            item.noUseGraphic = true;             // the projectile draws the scissors
            item.channel = false;
            item.autoReuse = true;                // hold the button to keep snipping
            item.UseSound = null;                 // the projectile plays its own sounds
        }

        // One snip at a time. A snip whose timeline is over (it only stays drawn for a tick so the scissors never vanish between two snips)
        // no longer counts, so the next one can start on the very next tick.
        public override bool CanUseItem(Item item, Player player)
        {
            if (player.GetModPlayer<StylishScissorsPlayer>().BlocksSnip)
                return false; // the one-half blade watches the left button itself
            int type = ModContent.ProjectileType<StylishScissorsSnipProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == player.whoAmI && projectile.type == type && !(projectile.ModProjectile is StylishScissorsSnipProjectile snip && snip.Finished))
                    return false;
            }
            return true;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Shoot only runs on the attacking player's own client; the projectile is then synced to everyone else. The aim is captured here,
            // once, and travels in the spawn packet (ai[2]) so every machine poses the same snip (in the player's own frame, mirrored when
            // gravity is flipped). The timeline speed (melee attack speed) travels in the spawn velocity's X: the projectile never moves by its
            // velocity, reads it back on its first tick on every machine and clears it.
            float aim = HeldAim.Capture(player);
            float speed = MathHelper.Clamp(1f + (player.GetTotalAttackSpeed(DamageClass.Melee) - 1f) * StylishScissorsTuning.AttackSpeedInfluence, StylishScissorsTuning.SpeedScaleMin, StylishScissorsTuning.SpeedScaleMax);

            // ai[0] = the combo step (see StylishScissorsPlayer), ai[1] = unused, ai[2] = the aim angle.
            int step = player.GetModPlayer<StylishScissorsPlayer>().TakeStep();
            Projectile.NewProjectile(source, player.MountedCenter, new Vector2(speed, 0f), type, damage, knockback, player.whoAmI, step, 0f, aim);
            return false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(Mod, "Scissors1", "Right click to throw and retract"));
            //tooltips.Add(new TooltipLine(Mod, "Phaseblade2", "Click again to call it back: it flies to your hand, hurting enemies on the way"));
        }
    }
}