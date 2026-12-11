using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.BloodyMachete
{
    /// <summary>
    /// The arm of the throw. It deals no damage; on the release tick the owner spawns the BloodyMacheteProjectile.
    /// MULTIPLAYER: ai[0] = start arm angle (facing-local), ai[1] = the aim captured at the click. Every machine runs the same pose from them.
    /// </summary>
    public class BloodyMacheteThrowProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.BloodyMachete;

        float StartArm => Projectile.ai[0];
        float Aim => Projectile.ai[1];
        int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        int ReleaseTick => BloodyMacheteTuning.ThrowWindupTicks + BloodyMacheteTuning.ThrowSnapTicks;

        int timer;
        float bladeAngle;   // world angle of the blade as drawn
        Vector2 bladeCenter;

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
            if (!owner.active || owner.dead || owner.noItems || owner.CCed || owner.HeldItem.type != ItemID.BloodyMachete)
            {
                Projectile.Kill();
                return;
            }
            if (timer >= ReleaseTick + BloodyMacheteTuning.ThrowRecoverTicks)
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
            float arm = ThrowArc.Arm(timer, StartArm, MathHelper.ToRadians(BloodyMacheteTuning.ThrowRaisedArmDeg), aimArm,
                MathHelper.ToRadians(BloodyMacheteTuning.ThrowRestArmDeg), BloodyMacheteTuning.ThrowWindupTicks, BloodyMacheteTuning.ThrowSnapTicks, BloodyMacheteTuning.ThrowRecoverTicks);
            float blade = ThrowArc.Blade(timer, aimArm, BloodyMacheteTuning.ThrowWindupTicks, BloodyMacheteTuning.ThrowSnapTicks);

            float worldArm = HeldSwordPose.ToWorld(Facing, arm);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Vector2 hand = HeldSwordPose.HandWorld(owner, worldArm);
            Vector2 direction = HeldSwordPose.BladeDirectionWorld(owner, HeldSwordPose.ToWorld(Facing, blade));
            bladeAngle = direction.ToRotation();
            bladeCenter = hand + direction * (BloodyMacheteTuning.BladeLengthPx * 0.5f - BloodyMacheteTuning.GripPx);
            Projectile.Center = hand;
            owner.heldProj = Projectile.whoAmI;

            if (timer == ReleaseTick)
            {
                // Every machine plays the release; only the owner spawns the blade (its velocity travels in the spawn packet).
                BloodyMacheteFx.Throw(bladeCenter, direction);
                if (Projectile.owner == Main.myPlayer)
                {
                    Vector2 velocity = ThrowArc.Velocity(bladeCenter, Main.MouseWorld, BloodyMacheteTuning.Gravity, BloodyMacheteTuning.ThrowAvgSpeed,
                        BloodyMacheteTuning.ThrowMinFlightTicks, BloodyMacheteTuning.ThrowMaxSpeed);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), bladeCenter, velocity, ModContent.ProjectileType<BloodyMacheteProjectile>(),
                        Projectile.damage, Projectile.knockBack, Projectile.owner, BloodyMacheteProjectile.Flying, Facing, Main.MouseWorld.Y);
                }
            }
            timer++;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (timer > 0 && timer <= ReleaseTick)
                BloodyMacheteProjectile.DrawBlade(bladeCenter, bladeAngle, Facing, lightColor);
            return false;
        }
    }
}
