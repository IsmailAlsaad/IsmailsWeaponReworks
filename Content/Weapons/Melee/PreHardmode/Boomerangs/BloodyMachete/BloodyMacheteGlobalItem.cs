using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.BloodyMachete
{
    /// <summary>
    /// The Bloody Machete rework: left click throws it on an arc through the cursor (BloodyMacheteThrowProjectile is the arm,
    /// BloodyMacheteProjectile the blade). One machete out at a time; holding the button throws again after the catch.
    /// </summary>
    public class BloodyMacheteGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.BloodyMachete);
        }

        public override void SetDefaults(Item item)
        {
            item.shoot = ModContent.ProjectileType<BloodyMacheteThrowProjectile>();
            item.shootSpeed = 1f;
            item.useStyle = ItemUseStyleID.Shoot;
            item.noMelee = true;
            item.noUseGraphic = true;
            item.autoReuse = true;
            item.channel = false;
            item.UseSound = null;
            item.damage = 12;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<BloodyMacheteThrowProjectile>()] == 0
                && player.ownedProjectileCounts[ModContent.ProjectileType<BloodyMacheteProjectile>()] == 0;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Runs on the attacking player's client only. The aim is captured once, in the player's own frame (mirrored with flipped gravity).
            Vector2 toMouse = Main.MouseWorld - player.MountedCenter;
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : (player.direction >= 0 ? 0f : MathHelper.Pi);
            if (player.gravDir == -1f)
                aim = -aim;
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, damage, knockback, player.whoAmI,
                MathHelper.ToRadians(BloodyMacheteTuning.ThrowRestArmDeg), aim);
            return false;
        }
    }
}
