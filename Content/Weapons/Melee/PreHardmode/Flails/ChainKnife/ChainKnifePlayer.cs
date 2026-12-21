using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    /// <summary>Spawns the held Chain Knife (owner's client only). Switching weapons is instant: the projectile ends itself.</summary>
    public class ChainKnifePlayer : ModPlayer
    {
        public static Projectile FindKnife(int owner)
        {
            int type = ModContent.ProjectileType<ChainKnifeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == owner && projectile.type == type)
                    return projectile;
            }
            return null;
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            Item item = Player.HeldItem;
            if (Player.dead || Player.noItems || Player.CCed || Player.mount.Active
                || item.type != ItemID.ChainKnife || !ReworkToggle.IsActive(item.type))
                return;

            if (FindKnife(Player.whoAmI) == null)
                Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.MountedCenter, Vector2.Zero,
                    ModContent.ProjectileType<ChainKnifeProjectile>(), Player.GetWeaponDamage(item),
                    Player.GetWeaponKnockback(item, item.knockBack), Player.whoAmI);
        }
    }
}