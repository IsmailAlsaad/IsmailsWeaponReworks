using System;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Umbrella;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common.Umbrella
{
    /// <summary>
    /// An enemy projectile knocked back by the Umbrella: it wears the original's sprite and flies straight, on the player's side.
    /// ai[0] = the original type, ai[1] = its sprite turn relative to its flight, ai[2] = its frame. No custom netcode.
    /// </summary>
    public class UmbrellaDeflectedProjectile : ModProjectile
    {
        PixelTrail trail;
        bool sized;

        UmbrellaTuning Tune => UmbrellaHeldProjectile.SharedTune;
        int Original => Math.Clamp((int)Projectile.ai[0], 0, TextureAssets.Projectile.Length - 1);

        public override string Texture => "Terraria/Images/Item_" + ItemID.Umbrella; // never drawn

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            if (!sized)
            {
                sized = true;
                Projectile.timeLeft = Tune.DeflectedLifeTicks;
                if (ContentSamples.ProjectilesByType.TryGetValue(Original, out Projectile sample))
                    Projectile.Resize(Math.Clamp(sample.width, 8, 40), Math.Clamp(sample.height, 8, 40));
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + Projectile.ai[1];
            Lighting.AddLight(Projectile.Center, Tune.TrailColor.ToVector3() * 0.4f);

            if (!Main.dedServ)
            {
                trail ??= new PixelTrail(new UmbrellaTrailStyle(Tune), Projectile.owner == Main.myPlayer);
                trail.Add(Projectile.Center);
                trail.Tick();
                if (Main.rand.NextBool(3))
                {
                    Dust dust = Dust.NewDustPerfect(Projectile.Center, Tune.OpenDust, -Projectile.velocity * 0.1f, 120);
                    dust.noGravity = true;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            DetachedTrails.Hand(trail);
            for (int i = 0; i < 8; i++)
                Dust.NewDustPerfect(Projectile.Center, Tune.OpenDust, Main.rand.NextVector2Circular(3f, 3f), 80).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            trail?.Draw();
            int type = Original;
            Main.instance.LoadProjectile(type);
            Texture2D texture = TextureAssets.Projectile[type].Value;
            int frames = Math.Max(1, Main.projFrames[type]);
            int height = texture.Height / frames;
            int frame = Math.Clamp((int)Projectile.ai[2], 0, frames - 1);
            Rectangle source = new Rectangle(0, height * frame, texture.Width, height);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, source, lightColor, Projectile.rotation,
                source.Size() * 0.5f, 1f, SpriteEffects.None, 0);
            return false;
        }
    }
}