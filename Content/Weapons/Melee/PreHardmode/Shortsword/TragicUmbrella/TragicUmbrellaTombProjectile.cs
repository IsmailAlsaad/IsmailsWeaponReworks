using System;
using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Umbrella;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.TragicUmbrella
{
    /// <summary>
    /// The tombstone a deflect turns into: thrown back, falls, rolls like a boulder and shatters. It never places a grave.
    /// ai[0] = which vanilla tombstone it looks like. Owned by the player; every machine runs the same physics.
    /// </summary>
    public class TragicUmbrellaTombProjectile : ModProjectile
    {
        static readonly int[] Looks =
        {
            ProjectileID.Tombstone, ProjectileID.GraveMarker, ProjectileID.CrossGraveMarker,
            ProjectileID.Headstone, ProjectileID.Gravestone, ProjectileID.Obelisk
        };

        public static int Styles => Looks.Length;

        PixelTrail trail;
        bool started;
        int stillTicks;
        float squash;
        float squashSpeed;

        TragicUmbrellaTuning Tune => TragicUmbrellaHeldProjectile.SharedTune;
        int Look => Looks[Math.Clamp((int)Projectile.ai[0], 0, Looks.Length - 1)];

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Tombstone;

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 5;
            Projectile.tileCollide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.timeLeft = 360;
        }

        public override void AI()
        {
            if (!started)
            {
                started = true;
                Projectile.Resize(Tune.TombSize, Tune.TombSize);
                Projectile.penetrate = Math.Max(1, Tune.TombPierce);
                Projectile.localNPCHitCooldown = Tune.TombHitCooldown;
                Projectile.timeLeft = Tune.TombLifeTicks;
                Projectile.velocity *= Tune.TombSpeedMult;
                Projectile.velocity.Y -= Tune.TombLift;
                squash = -0.4f; // stretched as it leaves the umbrella
            }

            Projectile.velocity.Y = Math.Min(Tune.TombMaxFall, Projectile.velocity.Y + Tune.TombGravity);
            Projectile.rotation += Projectile.velocity.X / (Projectile.width * 0.5f);

            squashSpeed += -squash * 0.25f - squashSpeed * 0.2f;
            squash += squashSpeed;

            // Settled: shatter.
            stillTicks = Math.Abs(Projectile.velocity.X) < 0.5f ? stillTicks + 1 : 0;
            if (stillTicks > 30)
                Projectile.Kill();

            if (!Main.dedServ)
            {
                trail ??= new PixelTrail(new UmbrellaTrailStyle(Tune), Projectile.owner == Main.myPlayer);
                trail.Add(Projectile.Center);
                trail.Tick();
                if (Main.rand.NextBool(3))
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 150);
                    dust.noGravity = true;
                }
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Tune.TombDamageMult;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            squash = 0.3f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * Tune.TombWallBounce;

            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                if (oldVelocity.Y > 2.5f)
                {
                    Projectile.velocity.Y = -oldVelocity.Y * Tune.TombBounce;
                    squash = Math.Min(0.4f, oldVelocity.Y * 0.045f);
                    UmbrellaFx.TombThud(Projectile.Bottom, oldVelocity.Y);
                }
                Projectile.velocity.X *= Tune.TombRollFriction;
            }
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            DetachedTrails.Hand(trail);
            UmbrellaFx.TombShatter(Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            trail?.Draw();
            Main.instance.LoadProjectile(Look);
            Texture2D texture = TextureAssets.Projectile[Look].Value;
            Vector2 scale = new Vector2(1f + squash, 1f - squash);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation,
                texture.Size() * 0.5f, scale, SpriteEffects.None, 0);
            return false;
        }
    }
}