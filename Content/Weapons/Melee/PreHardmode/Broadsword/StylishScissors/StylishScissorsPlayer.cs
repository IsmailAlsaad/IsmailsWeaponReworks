using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Tune = IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors.StylishScissorsTuning;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// Owner's client only: the hold combo's place in the cycle (the step travels in the snip's spawn packet), the right click (throw, then
    /// recall) and keeping the one-half blade in the hand while the other half is out. All it does is spawn projectiles and flip the half's
    /// state, which sync themselves.
    /// </summary>
    public class StylishScissorsPlayer : ModPlayer
    {
        int step;
        int idleTicks;
        int rightBuffer;   // ticks a right click is still remembered
        bool rightWasDown;

        // The step for the snip being spawned now; moves the cycle on.
        public int TakeStep()
        {
            int current = step;
            step = (step + 1) % (Tune.NormalSnips + 1);
            idleTicks = 0;
            return current;
        }

        // The first live projectile of this type that the player owns, or null.
        public static Projectile Find(int owner, int type)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == owner && projectile.type == type)
                    return projectile;
            }
            return null;
        }

        bool Throwing => Find(Player.whoAmI, ModContent.ProjectileType<StylishScissorsThrowProjectile>())?.ModProjectile is StylishScissorsThrowProjectile arm && !arm.Finished;

        // No snip may start: a half is out, the throw is running, or a right click is waiting for the running snip to end.
        public bool BlocksSnip => rightBuffer > 0 || Throwing || Find(Player.whoAmI, ModContent.ProjectileType<StylishScissorsHalfProjectile>()) != null;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            bool pressed = Player.controlUseTile && !rightWasDown && !Player.mouseInterface && !Player.tileInteractionHappened;
            rightWasDown = Player.controlUseTile;

            if (Player.HeldItem.type != ItemID.StylistKilLaKillScissorsIWish)
                step = 0;
            else if (Player.controlUseItem)
                idleTicks = 0;
            else if (++idleTicks >= Tune.ComboResetTicks)
                step = 0;

            if (Player.dead || Player.noItems || Player.CCed || !ReworkToggle.Holds(Player, ItemID.StylistKilLaKillScissorsIWish))
            {
                rightBuffer = 0;
                return;
            }
            if (pressed)
                rightBuffer = Tune.RightClickBufferTicks;

            Projectile half = Find(Player.whoAmI, ModContent.ProjectileType<StylishScissorsHalfProjectile>());
            bool throwing = Throwing;
            if (rightBuffer > 0)
            {
                if (half != null)
                {
                    (half.ModProjectile as StylishScissorsHalfProjectile)?.Recall();
                    rightBuffer = 0;
                }
                else if (!throwing && !SnipRunning())
                {
                    rightBuffer = 0;
                    Throw();
                    throwing = true;
                }
                else
                    rightBuffer--;
            }

            if (half != null && !throwing && Find(Player.whoAmI, ModContent.ProjectileType<StylishScissorsBladeProjectile>()) == null)
            {
                step = 0;
                Item item = Player.HeldItem;
                Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<StylishScissorsBladeProjectile>(),
                    Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item, item.knockBack), Player.whoAmI);
            }
        }

        bool SnipRunning()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == Player.whoAmI && projectile.ModProjectile is StylishScissorsSnipProjectile running && !running.Finished)
                    return true;
            }
            return false;
        }

        void Throw()
        {
            // A snip that has finished but is still drawn would fight the throw for the arm.
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == Player.whoAmI && projectile.ModProjectile is StylishScissorsSnipProjectile)
                    projectile.Kill();
            }
            Item item = Player.HeldItem;
            Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<StylishScissorsThrowProjectile>(),
                Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item, item.knockBack), Player.whoAmI,
                MathHelper.ToRadians(Tune.ThrowRestArmDeg), HeldAim.Capture(Player));
        }
    }
}
