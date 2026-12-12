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
        Vector2 kick;           // the push from the last snap (recoil and tile launch), fading over RecoilTicks
        int kickTicks;
        int kickTotal;
        bool bitten;            // this snap already recoiled
        bool immuneGiven;       // this snap already gave its i-frames

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            if (kickTicks > 0)
            {
                // Dragged the way a grappling hook drags: no fall damage, vanilla collision still stops it at blocks.
                PlayerPull.DragPlayer(Player, kick * (kickTicks / (float)Math.Max(1, kickTotal)), 0);
                kickTicks--;
            }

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
            else if (state == MandibleBladeProjectile.Loaded && (press || Touched((MandibleBladeProjectile)projectile.ModProjectile)))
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

        // A blade touching an enemy (or, with TileTouchSnaps, a tile) fires the snap by itself.
        static bool Touched(MandibleBladeProjectile blade)
        {
            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            return (tune.TouchSnaps && blade.TouchesEnemy()) || (tune.TileTouchSnaps && blade.TouchesTile());
        }

        // The projectile calls this when a snap starts (owner only): the recoil and the i-frames may happen once again.
        public void BeginSnap()
        {
            bitten = false;
            immuneGiven = false;
        }

        // An enemy was bitten: the recoil happens once per snap, however many enemies were in the jaws (owner only).
        public void Bitten(Vector2 recoil)
        {
            if (bitten)
                return;
            bitten = true;
            Kick(recoil);
        }

        // Pushes the player (owner only). Pushes in the same snap add up, capped; the first one of a snap also gives the i-frames.
        public void Kick(Vector2 velocity)
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            kick = kickTicks > 0 ? kick + velocity : velocity;
            float max = Math.Max(tune.TileLaunchSpeed, tune.RecoilSpeed) * 1.4f;
            if (kick.Length() > max)
                kick = Vector2.Normalize(kick) * max;
            kickTotal = Math.Max(1, tune.RecoilTicks);
            kickTicks = kickTotal;
            if (!immuneGiven)
            {
                immuneGiven = true;
                Immunity.Grant(Player, tune.SnapImmuneTicks);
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
            kickTicks = 0;
        }
    }
}