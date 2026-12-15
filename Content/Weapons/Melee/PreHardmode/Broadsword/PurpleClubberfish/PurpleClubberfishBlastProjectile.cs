using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// The pop of the Purple Clubberfish's bubble: a circle that hurts every enemy in it once for BlastHitTicks and sets Cursed Inferno on it,
    /// then a cloud of cursed flame dust that lingers for BlastCloudTicks.
    /// MULTIPLAYER: spawned by the owner's client (tModLoader syncs it). Every machine runs the cloud for itself; the owner's client does the
    /// damage and puts on the debuff (the buff syncs itself).
    /// </summary>
    public class PurpleClubberfishBlastProjectile : ModProjectile
    {
        // Never drawn as a sprite, so any existing vanilla texture will do.
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CrystalShard;

        float Age => Projectile.localAI[0];

        public override void SetDefaults()
        {
            Projectile.width = (int)(PurpleClubberfishTuning.BlastRadiusPx * 2f);
            Projectile.height = (int)(PurpleClubberfishTuning.BlastRadiusPx * 2f);
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Math.Max(PurpleClubberfishTuning.BlastCloudTicks, PurpleClubberfishTuning.BlastHitTicks) + 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // every enemy once
        }

        public override bool? CanDamage() => Age < PurpleClubberfishTuning.BlastHitTicks ? (bool?)null : false;

        // A circle, not the square hitbox.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 closest = new Vector2(MathHelper.Clamp(Projectile.Center.X, targetHitbox.Left, targetHitbox.Right), MathHelper.Clamp(Projectile.Center.Y, targetHitbox.Top, targetHitbox.Bottom));
            return Vector2.DistanceSquared(Projectile.Center, closest) <= PurpleClubberfishTuning.BlastRadiusPx * PurpleClubberfishTuning.BlastRadiusPx;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X > Projectile.Center.X ? 1 : -1;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            float life = MathHelper.Clamp(Age / Math.Max(1f, PurpleClubberfishTuning.BlastCloudTicks), 0f, 1f);
            PurpleClubberfishFx.CloudTick(Projectile.Center, PurpleClubberfishTuning.BlastRadiusPx, life);
            Lighting.AddLight(Projectile.Center, 0.5f * (1f - life), 0.85f * (1f - life), 0.2f * (1f - life));
            if (Age >= PurpleClubberfishTuning.BlastCloudTicks)
                Projectile.Kill();
        }

        // Owner's client only (OnHitNPC): Cursed Inferno.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.CursedInferno, PurpleClubberfishTuning.BlastDebuffTicks);
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}