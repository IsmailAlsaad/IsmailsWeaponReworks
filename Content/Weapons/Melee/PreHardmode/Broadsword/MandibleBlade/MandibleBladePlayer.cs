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
        int pressBuffer;        // ticks a recent press still counts
        int needed;             // ticks the current charge or lock back takes
        float aimNow;           // the eased aim (the player's own frame), what the blade is actually pointing at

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

            // A fresh press starts a charge (Clicked comes from a real click, never from the UI); the button staying down keeps it going.
            bool press = Clicked && !heldBefore;
            bool held = Player.controlUseItem;
            Clicked = false;
            heldBefore = held;
            if (press)
                pressBuffer = MandibleBladeProjectile.Tune.PressBufferTicks;
            else if (pressBuffer > 0)
                pressBuffer--;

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
                    MandibleBladeProjectile.Idle, aimNow = HeldAim.Capture(Player));
                return;
            }

            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            int state = (int)projectile.ai[0];
            int next = state;
            clock++;

            MandibleBladeProjectile blade = (MandibleBladeProjectile)projectile.ModProjectile;
            bool start = pressBuffer > 0 && held;

            if (state == MandibleBladeProjectile.Idle)
            {
                if (start)
                    next = MandibleBladeProjectile.Charging;
            }
            else if (state == MandibleBladeProjectile.Charging)
            {
                if (!held)
                    next = MandibleBladeProjectile.Closing;     // let go early: it locks slowly back shut
                else if (clock >= needed)
                    next = MandibleBladeProjectile.Loaded;
            }
            else if (state == MandibleBladeProjectile.Loaded)
            {
                if (!held)
                    next = MandibleBladeProjectile.Snapping;    // letting go of a full charge snaps
            }
            else if (state == MandibleBladeProjectile.Closing)
            {
                if (start)
                    next = MandibleBladeProjectile.Charging;    // pressed again: picks up from where the jaws are
                else if (clock >= needed)
                    next = MandibleBladeProjectile.Idle;
            }
            else if (state == MandibleBladeProjectile.Snapping && clock >= Math.Max(1, tune.SnapTicks))
                next = MandibleBladeProjectile.Shut;
            else if (state == MandibleBladeProjectile.Shut && clock >= tune.ShutTicks)
                next = MandibleBladeProjectile.Idle;

            // How long the new state takes, from how open the jaws are right now.
            if (next == MandibleBladeProjectile.Charging && state != next)
            {
                needed = Math.Max(1, (int)(tune.ChargeTicks * (1f - blade.OpenFraction)));
                pressBuffer = 0;
            }
            else if (next == MandibleBladeProjectile.Closing && state != next)
                needed = Math.Max(1, (int)(tune.CloseBackTicks * blade.OpenFraction));

            if (next != state)
                clock = 0;

            // The aim is locked from the snap until the jaws start to open again.
            bool locked = next == MandibleBladeProjectile.Snapping || next == MandibleBladeProjectile.Shut;
            if (locked)
                aimNow = projectile.ai[1];
            else
            {
                // Eases toward the cursor: a fraction of the way each tick, never faster than AimMaxTurnDeg.
                float toCursor = MathHelper.WrapAngle(HeldAim.Capture(Player) - aimNow);
                float maxTurn = MathHelper.ToRadians(tune.AimMaxTurnDeg);
                aimNow = MathHelper.WrapAngle(aimNow + MathHelper.Clamp(toCursor * tune.AimEase, -maxTurn, maxTurn));
            }
            float aim = aimNow;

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