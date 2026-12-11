using System;
using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>
    /// The owner's side of the Mandible Blade: keeps the held blade alive, charges it and snaps it.
    /// MULTIPLAYER: owner only; the state and aim travel in the projectile's ai values.
    /// </summary>
    public class MandibleBladePlayer : ModPlayer
    {
        // Owner's client only.
        public bool Clicked;    // set by the GlobalItem on a real click
        bool heldBefore;
        int clock;              // ticks in the current state
        float sentAim;
        int sinceSync;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            // Only a fresh press snaps: a button held through the charge does nothing.
            bool press = Clicked && !heldBefore;
            Clicked = false;
            heldBefore = Player.controlUseItem;

            if (!ReworkToggle.Holds(Player, ItemID.AntlionClaw) || Player.dead || Player.CCed || Player.noItems)
            {
                clock = 0;
                return;
            }

            int type = ModContent.ProjectileType<MandibleBladeProjectile>();
            Projectile projectile = Find(type);
            if (projectile == null)
            {
                clock = 0;
                Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), Player.MountedCenter, Vector2.Zero, type,
                    Player.GetWeaponDamage(Player.HeldItem), Player.GetWeaponKnockback(Player.HeldItem), Player.whoAmI,
                    MandibleBladeProjectile.Charging, HeldAim.Capture(Player));
                return;
            }

            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            int state = (int)projectile.ai[0];
            int next = state;
            clock++;

            if (state == MandibleBladeProjectile.Charging && clock >= tune.ChargeTicks)
                next = MandibleBladeProjectile.Loaded;
            else if (state == MandibleBladeProjectile.Loaded && press)
                next = MandibleBladeProjectile.Snapping;
            else if (state == MandibleBladeProjectile.Snapping && clock >= Math.Max(1, tune.SnapTicks))
                next = MandibleBladeProjectile.Shut;
            else if (state == MandibleBladeProjectile.Shut && clock >= tune.ShutTicks)
                next = MandibleBladeProjectile.Charging;

            if (next != state)
                clock = 0;

            // The aim is locked from the snap until the jaws start to open again.
            bool locked = next == MandibleBladeProjectile.Snapping || next == MandibleBladeProjectile.Shut;
            float aim = locked ? projectile.ai[1] : HeldAim.Capture(Player);

            projectile.ai[0] = next;
            projectile.ai[1] = aim;
            sinceSync++;

            if (next != state || (sinceSync >= 3 && Math.Abs(MathHelper.WrapAngle(aim - sentAim)) > 0.03f))
            {
                projectile.netUpdate = true;
                sentAim = aim;
                sinceSync = 0;
            }
        }

        Projectile Find(int type)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (p.active && p.owner == Player.whoAmI && p.type == type)
                    return p;
            }
            return null;
        }

        public override void UpdateDead()
        {
            Clicked = false;
            clock = 0;
        }
    }
}