using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>
    /// A water bubble from the Breathing Reed: drifts, wobbles, rises, and pops on an enemy, a block, the surface or after a while.
    /// MULTIPLAYER: a normal synced projectile; its owner decides the hits. The wobble is derived from the synced identity.
    /// </summary>
    public class BreathingReedBubbleProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bubble;

        float scale;

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 600;
            scale = Main.rand.NextFloat(0.7f, 1.2f) * BreathingReedTuning.BubbleScale;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] > BreathingReedTuning.BubbleLifeTicks)
                //|| !BreathingReedProjectile.InLiquid(Projectile.Center, out int liquid) || liquid != LiquidID.Water)
            {
                Projectile.Kill();
                return;
            }
            Projectile.velocity *= BreathingReedTuning.BubbleDrag;
            Projectile.velocity.Y -= BreathingReedTuning.BubbleRise;
            float wave = (float)Math.Cos(Projectile.localAI[0] * 0.2f + Projectile.identity);
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            Projectile.position += side * wave * BreathingReedTuning.BubbleWobblePx;
            Projectile.scale = scale * (1f + 0.08f * wave);
        }

        // Knock along the bubble's travel, never back toward the player.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = Projectile.velocity.X >= 0f ? 1 : -1;
        }

        public override void OnKill(int timeLeft)
        {
            BreathingReedFx.Pop(Projectile.Center);
        }
    }
}