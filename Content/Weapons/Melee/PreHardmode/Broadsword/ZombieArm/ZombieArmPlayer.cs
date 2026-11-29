using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>
    /// Keeps the held blade alive: whenever the Zombie Arm is held (and its rework is on) and no ZombieArmBladeProjectile exists, the owner's
    /// client spawns one. The blade removes itself when another item is held. Nothing here is synced: the projectile is a normal owner-spawned
    /// projectile.
    /// </summary>
    public class ZombieArmPlayer : ModPlayer
    {
        public int Cooldown;      // owner: ticks until the next right click may start the arm (set when the arm ends)
        bool rightWasDown;        // owner: the right button on the previous tick (the arm needs a fresh press)

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            bool pressed = Player.controlUseTile && !rightWasDown;
            rightWasDown = Player.controlUseTile;
            if (Cooldown > 0)
                Cooldown--;

            if (Player.dead || Player.noItems || Player.CCed)
                return;
            Item item = Player.HeldItem;
            if (!ReworkToggle.Holds(Player, ItemID.ZombieArm))
                return;

            if (pressed && Cooldown <= 0 && !Player.mouseInterface && !Player.tileInteractionHappened)
                ZombieArmGrabProjectile.TryStart(Player, Player.GetSource_ItemUse(item), Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item, item.knockBack));

            if (ZombieArmGrabProjectile.Active(Player.whoAmI))
                return; // the arm poses the player and draws itself while it runs

            int type = ModContent.ProjectileType<ZombieArmBladeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == type)
                    return;
            }
            Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.MountedCenter, Vector2.Zero, type,
                Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item, item.knockBack), Player.whoAmI);
        }
    }
}