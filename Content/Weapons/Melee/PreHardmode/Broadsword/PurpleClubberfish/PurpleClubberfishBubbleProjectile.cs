using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// The cursed flame bubble the Purple Clubberfish burps. It does no damage itself: it carries the blast's damage and, when it pops,
    /// spawns PurpleClubberfishBlastProjectile. Grows in, stretches along its velocity and squeezes across it (the area stays), wobbles,
    /// floats up a little, and pops on an enemy, a tile (not for BubbleSafeTicks) or after BubbleLifeTicks.
    /// MULTIPLAYER: a normal synced projectile (the velocity travels in the spawn packet, the wobble comes from the synced identity, the
    /// grow and the stretch run from each machine's own tick count). The owner's client decides the pop and kills it; the kill reaches every
    /// machine, which plays the pop for itself, and the owner spawns the blast.
    /// </summary>
    public class PurpleClubberfishBubbleProjectile : ModProjectile
    {
        // The vanilla bubble until CursedBubble.png exists (PreDraw picks the PNG as soon as it does).
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bubble;

        float Age => Projectile.localAI[0];
        bool IsOwner => Projectile.owner == Main.myPlayer;
        float wobbleScale = 1f;                 // the bubble breathes in and out a little with its sway
        bool Popping => Projectile.ai[0] == 1f; // set by the owner (synced): the bubble is squashing flat, then pops
        Vector2 launchVelocity;                 // the velocity it was shot with (every machine gets it in the spawn); the slowing is computed from it

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = PurpleClubberfishTuning.BubbleLifeTicks + 60;
        }

        public override void OnSpawn(IEntitySource source) => launchVelocity = Projectile.velocity;

        public override bool? CanDamage() => false;

        float Size => PurpleClubberfishTuning.BubbleScale * MathHelper.Lerp(PurpleClubberfishTuning.BubbleStartScale, 1f,
            MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp(Age / Math.Max(1f, PurpleClubberfishTuning.BubbleGrowTicks), 0f, 1f)));

        // x = along the velocity, y = across it. Stretched by speed, a launch stretch that settles; across = 1 / along; flat when popping.
        Vector2 Stretch()
        {
            float along = 1f + Projectile.velocity.Length() * PurpleClubberfishTuning.BubbleStretchPerSpeed;
            along = Math.Min(along, PurpleClubberfishTuning.BubbleStretchMax);
            along *= 1f + PurpleClubberfishTuning.BubbleLaunchStretch * Math.Max(0f, 1f - Age / Math.Max(1f, PurpleClubberfishTuning.BubbleLaunchSettleTicks));
            along = Math.Max(0.5f, along);
            Vector2 shape = new Vector2(along, 1f / along);
            if (Popping)
                shape = Vector2.Lerp(shape, new Vector2(PurpleClubberfishTuning.PopSquashAlong, PurpleClubberfishTuning.PopSquashAcross),
                    MathHelper.Clamp(Projectile.localAI[1] / Math.Max(1f, PurpleClubberfishTuning.PopSquashTicks), 0f, 1f));
            return shape;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            // The launch velocity slows to a stop over BubbleMoveTicks; on top of that it floats up and sways side to side (the Breathing Reed's bubble).
            float moved = MathHelper.Clamp(Age / Math.Max(1f, PurpleClubberfishTuning.BubbleMoveTicks), 0f, 1f);
            float rise = Math.Min(PurpleClubberfishTuning.BubbleRise * Age, PurpleClubberfishTuning.BubbleRiseMax);
            Projectile.velocity = launchVelocity * (float)Math.Pow(1f - moved, PurpleClubberfishTuning.BubbleDecelPower) + new Vector2(0f, -rise);
            if (Projectile.velocity.LengthSquared() > 0.04f)
                Projectile.rotation = Projectile.velocity.ToRotation();
            float wave = (float)Math.Cos(Age * PurpleClubberfishTuning.BubbleWobbleSpeed + Projectile.identity);
            Vector2 side = launchVelocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            Projectile.position += side * wave * PurpleClubberfishTuning.BubbleWobblePx;
            wobbleScale = 1f + PurpleClubberfishTuning.BubbleWobbleScale * wave;
            Lighting.AddLight(Projectile.Center, 0.35f, 0.6f, 0.15f);
            if (!Main.dedServ && Age % 3f == 0f)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(10f, 10f) * Size, DustID.CursedTorch, -Projectile.velocity * 0.1f, 80, default, Main.rand.NextFloat(0.8f, 1.2f));
                dust.noGravity = true;
            }

            if (Popping)
                Projectile.localAI[1]++;
            if (!IsOwner)
                return;
            if (Popping)
            {
                if (Projectile.localAI[1] >= PurpleClubberfishTuning.PopSquashTicks)
                    Projectile.Kill();
            }
            else if (Age > PurpleClubberfishTuning.BubbleLifeTicks || TouchesEnemy() || (Age > PurpleClubberfishTuning.BubbleSafeTicks && TouchesTile()))
            {
                Projectile.ai[0] = 1f;
                Projectile.netUpdate = true;
            }
        }

        // Owner only.
        bool TouchesEnemy()
        {
            float radius = PurpleClubberfishTuning.BubbleHitRadiusPx * Size / Math.Max(0.01f, PurpleClubberfishTuning.BubbleScale);
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || !npc.CanBeChasedBy(Projectile))
                    continue;
                Vector2 closest = new Vector2(MathHelper.Clamp(Projectile.Center.X, npc.Hitbox.Left, npc.Hitbox.Right), MathHelper.Clamp(Projectile.Center.Y, npc.Hitbox.Top, npc.Hitbox.Bottom));
                if (Vector2.DistanceSquared(Projectile.Center, closest) <= radius * radius)
                    return true;
            }
            return false;
        }

        // Owner only: the center or a point a little ahead is inside a solid tile.
        bool TouchesTile()
        {
            Vector2 ahead = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.Zero) * 12f * Size;
            return TileDust.IsSolid((int)(Projectile.Center.X / 16f), (int)(Projectile.Center.Y / 16f))
                || TileDust.IsSolid((int)(ahead.X / 16f), (int)(ahead.Y / 16f));
        }

        public override void OnKill(int timeLeft)
        {
            PurpleClubberfishFx.Pop(Projectile.Center);
            if (IsOwner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PurpleClubberfishBlastProjectile>(),
                    Projectile.damage, Projectile.knockBack, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = PurpleClubberfishMesh.Bubble();
            if (texture == null)
            {
                Main.instance.LoadProjectile(ProjectileID.Bubble);
                texture = TextureAssets.Projectile[ProjectileID.Bubble].Value;
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, texture.Size() * 0.5f, Stretch() * (Size * wobbleScale), SpriteEffects.None, 0);
            return false;
        }
    }
}