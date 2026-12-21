using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    /// <summary>
    /// Spawns the held Chain Knife and delays a weapon switch until the knife is put away. All of it runs on the owner's client only.
    /// The delay: while the knife is out, a switch chosen by the input (number keys, scroll wheel, gamepad) is taken back in
    /// PreUpdateBuffs (after the hotbar input, before the item is used) and remembered. SetControls puts the remembered choice back just
    /// before the next input, so further presses count from it, and choosing the knife again cancels the stow.
    /// </summary>
    public class ChainKnifePlayer : ModPlayer
    {
        int heldSlot = -1;   // the hotbar slot of the knife that is out, -1 = none
        int wanted = -1;     // the slot the player chose, waiting for the stow

        const int MouseSlot = 58; // the item on the cursor: never held back (vanilla's index, it has to be fixed)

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

        public override void SetControls()
        {
            if (Player.whoAmI == Main.myPlayer && heldSlot >= 0 && wanted >= 0 && Player.selectedItem == heldSlot)
                Player.selectedItem = wanted;
        }

        public override void PreUpdateBuffs()
        {
            if (Player.whoAmI != Main.myPlayer || heldSlot < 0)
                return;

            Projectile projectile = FindKnife(Player.whoAmI);
            ChainKnifeProjectile knife = projectile?.ModProjectile as ChainKnifeProjectile;
            int slot = Player.selectedItem;

            // Nothing to hold back: the chain is gone, the knife left its slot, or the player cannot hold it now.
            if (knife == null || slot == MouseSlot || Player.dead || Player.CCed || Player.noItems || Player.mount.Active
                || Player.inventory[heldSlot].type != ItemID.ChainKnife || !ReworkToggle.IsActive(ItemID.ChainKnife))
            {
                Forget();
                return;
            }

            if (slot == heldSlot)
            {
                wanted = -1;
                knife.CancelStow();
                return;
            }

            if (knife.StowDone)
            {
                projectile.Kill();   // put away: the switch goes through
                Forget();
                return;
            }

            wanted = slot;
            Player.selectedItem = heldSlot;
            knife.BeginStow();
        }

        void Forget()
        {
            heldSlot = -1;
            wanted = -1;
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            Item item = Player.HeldItem;
            if (Player.dead || Player.noItems || Player.CCed || Player.mount.Active
                || item.type != ItemID.ChainKnife || !ReworkToggle.IsActive(item.type))
            {
                Forget();
                return;
            }

            if (FindKnife(Player.whoAmI) == null)
                Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.MountedCenter, Vector2.Zero,
                    ModContent.ProjectileType<ChainKnifeProjectile>(), Player.GetWeaponDamage(item),
                    Player.GetWeaponKnockback(item, item.knockBack), Player.whoAmI);

            heldSlot = Player.selectedItem == MouseSlot ? -1 : Player.selectedItem;
        }
    }
}