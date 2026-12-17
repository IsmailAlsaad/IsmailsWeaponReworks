using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Tune = IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors.StylishScissorsTuning;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// The arm of the right-click throw (the Bloody Machete's whip). The shut scissors are in the hand until the release tick, then the hand is empty.
    /// It deals no damage; on the release tick the owner spawns the StylishScissorsThrownProjectile.
    /// MULTIPLAYER: ai[0] = start arm angle (facing-local), ai[1] = the aim captured at the click. Every machine runs the same pose from them.
    /// </summary>
    public class StylishScissorsThrowProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_3352";

        float StartArm => Projectile.ai[0];
        float Aim => Projectile.ai[1];
        int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        static int ReleaseTick => Tune.ThrowWindupTicks + Tune.ThrowSnapTicks;

        int timer;
        float bladeAngle;
        Vector2 screw;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.noItems || owner.CCed || owner.HeldItem.type != ItemID.StylistKilLaKillScissorsIWish)
            {
                Projectile.Kill();
                return;
            }

            if (timer >= ReleaseTick + Tune.ThrowRecoverTicks)
            {
                owner.itemAnimation = 0;
                owner.itemTime = 0;
                Projectile.Kill();
                return;
            }

            if (timer == 0 && Projectile.owner == Main.myPlayer)
                owner.ChangeDir(Facing);
            owner.itemAnimation = 2;
            owner.itemTime = 2;

            float aimArm = ThrowArc.AimArm(Facing, Aim);
            float arm = ThrowArc.Arm(timer, StartArm, MathHelper.ToRadians(Tune.ThrowRaisedArmDeg), aimArm,
                MathHelper.ToRadians(Tune.ThrowRestArmDeg), Tune.ThrowWindupTicks, Tune.ThrowSnapTicks, Tune.ThrowRecoverTicks);
            float blade = ThrowArc.Blade(timer, aimArm, Tune.ThrowWindupTicks, Tune.ThrowSnapTicks);

            float worldArm = HeldSwordPose.ToWorld(Facing, arm);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Vector2 hand = HeldSwordPose.HandWorld(owner, worldArm);
            Vector2 direction = HeldSwordPose.BladeDirectionWorld(owner, HeldSwordPose.ToWorld(Facing, blade));
            bladeAngle = direction.ToRotation();
            screw = hand + direction * Tune.HandleLength;
            Projectile.Center = hand;
            owner.heldProj = Projectile.whoAmI;

            if (timer == ReleaseTick)
            {
                StylishScissorsFx.PlayThrow(screw);
                if (Projectile.owner == Main.myPlayer)
                {
                    Vector2 velocity = ThrowArc.Velocity(screw, Main.MouseWorld, Tune.ThrowGravity, Tune.ThrowAvgSpeed, Tune.ThrowMinFlightTicks, Tune.ThrowMaxSpeed);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), screw, velocity, ModContent.ProjectileType<StylishScissorsThrownProjectile>(),
                        Projectile.damage, Projectile.knockBack, Projectile.owner, StylishScissorsThrownProjectile.Flying, Facing, Main.MouseWorld.Y);
                }
            }
            timer++;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (timer > 0 && timer <= ReleaseTick)
                StylishScissorsThrownProjectile.DrawScissors(screw, bladeAngle, Facing, 1f, lightColor);
            return false;
        }
    }
}
