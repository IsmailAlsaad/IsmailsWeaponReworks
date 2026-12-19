using System;
using System.Collections.Generic;
using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// The Bat Bat's gust: a wide wind front sent along the aim in the middle of the slam. Three nested pixel crescents expand and fade as it flies; wind
    /// streaks (Common/Sparks), smoke and cloud dust and tinted cloud gore (BatBatCloudGore1-3) are thrown along it. It flies straight at
    /// GustSpeedPx for GustLifeTicks (GustRangePx in all) and passes through blocks. It deals NO damage: it is not a friendly projectile at all (a
    /// normal hit always does at least 1 damage). Instead the owner's client pushes each enemy it reaches once, along the aim, with BatBatGustNet
    /// (ThrownNPC.Launch, the same no-damage push as the Mandible Blade's air ring); an enemy with no knockback (bosses and the like) is not pushed.
    /// MULTIPLAYER: spawned ONCE per swing by the owner's BatBatSwingProjectile, so it is synced like any projectile (the aim is the spawn velocity);
    /// every machine flies it the same way and draws its own crescents, streaks, clouds, sound and shake (none of that is synced). The push is
    /// decided by the owner's client only and goes through BatBatGustNet to the server and the other clients. localAI[0] = age in ticks.
    /// </summary>
    public class BatBatGustProjectile : ModProjectile
    {
        // Never drawn as a sprite, so any existing vanilla texture will do.
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CrystalShard;

        float Age => Projectile.localAI[0];
        static float Life => Math.Max(1, BatBatTuning.GustLifeTicks);
        float Progress => MathHelper.Clamp(Age / Life, 0f, 1f);
        float Fade
        {
            get
            {
                float start = MathHelper.Clamp(BatBatTuning.GustFadeStart, 0f, 0.99f);
                return 1f - MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp((Progress - start) / (1f - start), 0f, 1f));
            }
        }
        Vector2 Direction => Projectile.rotation.ToRotationVector2();
        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        readonly HashSet<int> pushed = new HashSet<int>(); // owner only: the enemies already pushed by this gust (each once)

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;    // never hits anything: it only pushes (PushEnemies)
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false; // passes through blocks
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;      // set from GustLifeTicks on the first tick
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // (unused: nothing is hit; each enemy is pushed once, see PushEnemies)
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.rotation = Projectile.velocity.ToRotation(); // the crescents always face the way it was sent
        }

        // ---- the shape ----

        // How far the nested crescent k has lived (the later ones start a little after the first).
        float NestAge(int k) => Age - k * Math.Max(0f, BatBatTuning.GustNestDelayTicks);

        // Expands fast at first, then slows.
        static float ScaleAt(float age)
        {
            float u = MathHelper.Clamp(age / Life, 0f, 1f);
            return 1f + BatBatTuning.GustGrowth * (1f - (1f - u) * (1f - u));
        }

        float RadiusOf(int k) => BatBatTuning.GustRadius * ScaleAt(NestAge(k)) * Math.Max(0.1f, 1f - k * BatBatTuning.GustNestShrink);

        Vector2 FrontOf(int k) => Projectile.Center - Direction * (k * BatBatTuning.GustNestSpacingPx);

        float ThicknessOf(int k)
        {
            float ramp = BatBatTuning.GustRampTicks <= 0 ? 1f : Math.Min(1f, (NestAge(k) + 1f) / BatBatTuning.GustRampTicks);
            return BatBatTuning.GustThickness * Math.Max(0f, ramp) * (0.4f + 0.6f * Fade) * Math.Max(0.1f, 1f - k * BatBatTuning.GustNestThinning);
        }

        // A point on a crescent's circle; the front of the crescent (phi = 0) is 'front'.
        static Vector2 ArcPoint(Vector2 front, float angle, float phi, float radius)
        {
            Vector2 origin = front - angle.ToRotationVector2() * radius;
            return origin + (angle + phi).ToRotationVector2() * radius;
        }

        // ---- hits ----

        Vector2 HitPoint(int i, int count)
        {
            float half = MathHelper.ToRadians(BatBatTuning.GustHitArcHalfDeg);
            float phi = MathHelper.Lerp(-half, half, i / (float)(count - 1));
            return ArcPoint(Projectile.Center, Projectile.rotation, phi, RadiusOf(0) * BatBatTuning.GustHitRadiusScale);
        }

        // The crescent is not a rectangle: test a row of points along the front crescent.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            int count = Math.Max(2, BatBatTuning.GustHitPoints);
            float reach = Math.Max(1f, BatBatTuning.GustHitReachPx);
            for (int i = 0; i < count; i++)
            {
                Vector2 spot = HitPoint(i, count);
                Vector2 closest = new Vector2(MathHelper.Clamp(spot.X, targetHitbox.Left, targetHitbox.Right), MathHelper.Clamp(spot.Y, targetHitbox.Top, targetHitbox.Bottom));
                if (Vector2.DistanceSquared(spot, closest) <= reach * reach)
                    return true;
            }
            return false;
        }

        // Owner only: every enemy the gust reaches is pushed along the aim, once. A normal hit always does at least 1 damage, so the push is
        // ThrownNPC.Launch through BatBatGustNet instead. An enemy that takes no knockback (knockBackResist 0: bosses and the like) is not pushed.
        void PushEnemies()
        {
            Vector2 direction = Direction;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || pushed.Contains(i) || npc.knockBackResist <= 0f || !npc.CanBeChasedBy(Projectile) || Colliding(Projectile.Hitbox, npc.Hitbox) != true)
                    continue;
                pushed.Add(i);
                Vector2 velocity = (direction * BatBatTuning.GustPushSpeed + new Vector2(0f, -BatBatTuning.GustPushLift)) * npc.knockBackResist;
                BatBatGustNet.Push(Owner, npc, velocity);
            }
        }

        // ---- AI ----

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.timeLeft = Math.Max(1, BatBatTuning.GustLifeTicks);
                BatBatGustFx.Born(Projectile.Center, Direction);
            }
            Projectile.localAI[0]++;

            float fade = Fade;
            float light = BatBatTuning.GustLight * fade;
            Lighting.AddLight(Projectile.Center, 0.55f * light, 0.3f * light, 0.9f * light);

            if (IsOwner)
                PushEnemies();

            if (Main.dedServ || fade <= 0.05f)
                return;

            Vector2 direction = Direction;
            float radius = RadiusOf(0);
            float half = MathHelper.ToRadians(BatBatTuning.GustArcHalfDeg);
            for (int i = 0; i < BatBatTuning.GustStreaksPerTick; i++)
            {
                float phi = Main.rand.NextFloat(-half, half) * 0.9f;
                BatBatGustFx.Streak(ArcPoint(Projectile.Center, Projectile.rotation, phi, radius), direction);
            }
            for (int i = 0; i < BatBatTuning.GustDustPerTick; i++)
            {
                float phi = Main.rand.NextFloat(-half, half);
                BatBatGustFx.Puff(ArcPoint(Projectile.Center, Projectile.rotation, phi, radius), (Projectile.rotation + phi).ToRotationVector2(), direction);
            }
            if (Main.rand.NextFloat() < BatBatTuning.CloudTrickleChance * fade)
            {
                float phi = Main.rand.NextFloat(-half, half);
                Vector2 outward = (Projectile.rotation + phi).ToRotationVector2();
                BatBatGustFx.Cloud(ArcPoint(Projectile.Center, Projectile.rotation, phi, radius), direction * BatBatTuning.CloudTrickleSpeed + outward * Main.rand.NextFloat(0.2f, 1f));
            }
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = Fade;
            if (fade > 0.01f)
            {
                float half = MathHelper.ToRadians(BatBatTuning.GustArcHalfDeg);
                float grid = Math.Max(1f, BatBatTuning.GustPixelSize);
                int count = Math.Max(1, BatBatTuning.GustCrescentCount);
                for (int k = 0; k < count; k++)
                {
                    if (NestAge(k) < 0f)
                        continue;
                    float thickness = ThicknessOf(k);
                    if (thickness < 0.5f)
                        continue;
                    float dim = Math.Max(0f, 1f - k * BatBatTuning.GustNestDimming) * fade;
                    Vector2 front = FrontOf(k);
                    float radius = RadiusOf(k);
                    CrescentPainter.Draw(front, Projectile.rotation, radius, thickness * 1.4f, half, BatBatTuning.GustHaloColor * (0.22f * dim), grid);  // halo
                    CrescentPainter.Draw(front, Projectile.rotation, radius, thickness * 1.2f, half, BatBatTuning.GustMidColor * (0.5f * dim), grid);
                    CrescentPainter.Draw(front, Projectile.rotation, radius, thickness * 0.8f, half, BatBatTuning.GustCoreColor * (0.9f * dim), grid); // core
                }
            }
            if (BatBatTuning.ShowGustHitboxDebug)
                DrawHitboxDebug();
            return false;
        }

        // ShowGustHitboxDebug: the points tested along the arc (a dot each) and how close an enemy has to be (the soft square).
        void DrawHitboxDebug()
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int count = Math.Max(2, BatBatTuning.GustHitPoints);
            float reach = Math.Max(1f, BatBatTuning.GustHitReachPx);
            for (int i = 0; i < count; i++)
            {
                Vector2 spot = HitPoint(i, count) - Main.screenPosition;
                Main.spriteBatch.Draw(pixel, spot, new Rectangle(0, 0, 1, 1), Color.Magenta * 0.15f, 0f, new Vector2(0.5f, 0.5f), new Vector2(reach * 2f, reach * 2f), SpriteEffects.None, 0f);
                Main.spriteBatch.Draw(pixel, spot, new Rectangle(0, 0, 1, 1), Color.Magenta, 0f, new Vector2(0.5f, 0.5f), new Vector2(4f, 4f), SpriteEffects.None, 0f);
            }
        }
    }
}