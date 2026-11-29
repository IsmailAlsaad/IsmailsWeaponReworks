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

        // The refractory after a hold (every machine runs it: the arm's red is a visual): the arm is red and the right click is held back while it lasts.
        public int RefractoryTicks;
        int refractoryTotal;
        float refractoryStrength; // how red the arm was when the hand let go (0..1)

        // How red the arm is now: the fatigue the hold ended with, fading to 0 over the refractory (the held blade reads it when it draws).
        public float TiredAmount => MathHelper.Max(refractoryTotal > 0 ? refractoryStrength * RefractoryTicks / refractoryTotal : 0f, Fatigue);

        // The arm's fatigue level between holds (every machine; the arm projectile sets it when it ends): it fades to 0 at ZombieArmTuning.FatigueDecayTicks while no arm runs. The next arm starts from it.
        public float Fatigue;

        // A few particles along the held arm (every machine): it is ready to grab again.
        void ReadyBurst()
        {
            if (Main.dedServ || !ReworkToggle.Holds(Player, ItemID.ZombieArm))
                return;
            int type = ModContent.ProjectileType<ZombieArmBladeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == type && projectile.ModProjectile is ZombieArmBladeProjectile blade)
                {
                    blade.ReadyBurst();
                    return;
                }
            }
        }

        // Called by the arm projectile when it ends after a hold, on every machine.
        public void StartRefractory(int ticks, float strength)
        {
            RefractoryTicks = ticks;
            refractoryTotal = ticks;
            refractoryStrength = strength;
        }

        public override void PostUpdate()
        {
            if (Player.dead)
                Fatigue = 0f;
            else if (Fatigue > 0f && !ZombieArmGrabProjectile.Active(Player.whoAmI))
                Fatigue = MathHelper.Max(0f, Fatigue - 1f / System.Math.Max(1, ZombieArmTuning.FatigueDecayTicks));
            if (RefractoryTicks > 0)
            {
                RefractoryTicks--;
                if (RefractoryTicks == 0)
                    ReadyBurst();   // the arm can grab again: a few particles on it (every machine)
            }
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

            // AUTO REUSE: holding right click starts the arm again as soon as it is ready (no fresh press needed).
            if (Player.controlUseTile && Cooldown <= 0 && !Player.mouseInterface && !Player.tileInteractionHappened)
                ZombieArmGrabProjectile.TryStart(Player, Player.GetSource_ItemUse(item), Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item, item.knockBack));
            else if (pressed && RefractoryTicks > 0 && !Player.mouseInterface && !Player.tileInteractionHappened && !ZombieArmGrabProjectile.Active(Player.whoAmI))
                ZombieArmFx.Tired(Player.MountedCenter);   // the arm is tired: it does not start, a small red puff says why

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