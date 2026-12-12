using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>
    /// The thrown copy of the blade. STRAIGHT: point first, no gravity, for StraightTicks. FALLING: gravity and a tumble. A block shatters it.
    /// Until the bounce patch it passes through enemies, hitting each once. Projectile.rotation is the world direction of the tip.
    /// MULTIPLAYER: ai[0] = state, ai[1] = bounce count (next patch), ai[2] = spot on the sword while caught (later). The owner's client
    /// decides hits and damage and sets netUpdate on a state change; every machine runs the same flight, timers and effects. No custom packets.
    /// </summary>
    public class FalconBladeThrownProjectile : ModProjectile
    {
        public const int Straight = 0;
        public const int Falling = 1;

        public override string Texture => "Terraria/Images/Item_" + ItemID.FalconBlade;

        int State => (int)Projectile.ai[0];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        // Per machine, never synced.
        int ticks;
        int fallTicks;
        int spinSide = 1;
        float spinTravel;
        PixelTrail trail;
        readonly RemoteHitTracker remoteHits = new RemoteHitTracker();

        public override void SetDefaults()
        {
            Projectile.width = FalconBladeTuning.ThrownTileSize;
            Projectile.height = FalconBladeTuning.ThrownTileSize;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = FalconBladeTuning.LifeTicks;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Vector2 velocity = Projectile.velocity;
            if (ticks == 0)
            {
                spinSide = velocity.X >= 0f ? 1 : -1;
                Projectile.rotation = velocity.ToRotation();
                if (!Main.dedServ)
                {
                    Main.instance.LoadItem(ItemID.FalconBlade);
                    trail = new PixelTrail(new FalconBladeThrownTrailStyle(), IsOwner);
                    trail.Add(Projectile.Center);
                }
                FalconBladeFx.Throw(Projectile.Center, velocity.SafeNormalize(Vector2.UnitX));
            }

            if (State == Straight && ticks >= FalconBladeTuning.StraightTicks)
            {
                Projectile.ai[0] = Falling;
                if (IsOwner)
                    Projectile.netUpdate = true;
            }

            if (State == Falling)
            {
                if (velocity.Y < FalconBladeTuning.MaxFallSpeed)
                    velocity.Y = Math.Min(velocity.Y + FalconBladeTuning.Gravity, FalconBladeTuning.MaxFallSpeed);
                Projectile.velocity = velocity;

                float ease = MathHelper.Clamp(++fallTicks / (float)Math.Max(1, FalconBladeTuning.TumbleEaseTicks), 0f, 1f);
                float spin = MathHelper.ToRadians(FalconBladeTuning.TumbleDegPerTick) * ease;
                Projectile.rotation += spin * spinSide;
                spinTravel += spin;
                if (spinTravel >= MathHelper.TwoPi)
                {
                    spinTravel -= MathHelper.TwoPi;
                    FalconBladeFx.Whoosh(Projectile.Center);
                }
            }
            else
                Projectile.rotation = velocity.ToRotation();

            trail?.Tick();
            trail?.Add(Projectile.Center + Projectile.velocity); // where the blade is after this tick's move
            FalconBladeFx.Fly(Projectile.Center, Projectile.velocity);
            if (!Main.dedServ)
                Lighting.AddLight(Projectile.Center, FalconBladeTuning.SparkColor.ToVector3() * FalconBladeTuning.ThrownLight);

            if (!IsOwner)
                remoteHits.Update(Projectile, 0, npc => FalconBladeFx.Hit(ContactOn(npc), Projectile.Center - Projectile.velocity));

            if (Projectile.Center.Y > Main.maxTilesY * 16f - 200f)
                Projectile.Kill();
            ticks++;
        }

        // ---- blocks ----

        // Platforms are not blocks: the blade flies through them.
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = true;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = oldVelocity; // the shatter sprays back against it
            return true;
        }

        // ---- hits ----

        void HitLine(out Vector2 from, out Vector2 to)
        {
            Vector2 direction = Projectile.rotation.ToRotationVector2();
            Vector2 middle = Projectile.Center + direction * FalconBladeTuning.ThrownHitOffset;
            from = middle - direction * (FalconBladeTuning.ThrownHitLength * 0.5f);
            to = middle + direction * (FalconBladeTuning.ThrownHitLength * 0.5f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            HitLine(out Vector2 from, out Vector2 to);
            return SegmentHit.Sweep(targetHitbox, from - Projectile.velocity, to - Projectile.velocity, from, to,
                FalconBladeTuning.ThrownHitWidth, FalconBladeTuning.ThrownSweepSteps);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= FalconBladeTuning.ThrownDamageMultiplier;
            modifiers.Knockback *= FalconBladeTuning.ThrownKnockbackMultiplier;
            modifiers.HitDirectionOverride = Projectile.velocity.X >= 0f ? 1 : -1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FalconBladeFx.Hit(ContactOn(target), Projectile.Center - Projectile.velocity);
        }

        Vector2 ContactOn(NPC npc)
        {
            return Contact.EntryPoint(Projectile.Center - Projectile.velocity * 2f, Projectile.Center, npc.Hitbox);
        }

        public override void OnKill(int timeLeft)
        {
            FalconBladeFx.Shatter(Projectile.Center, Projectile.velocity.SafeNormalize(Vector2.UnitY));
            DetachedTrails.Hand(trail);
            trail = null;
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            trail?.Draw();

            Main.instance.LoadItem(ItemID.FalconBlade);
            Texture2D texture = TextureAssets.Item[ItemID.FalconBlade].Value;
            bool left = spinSide < 0;
            // The vanilla sprite's tip points up and right (-45 degrees); mirrored it points up and left (-135).
            float rotation = Projectile.rotation + (left ? MathHelper.Pi * 0.75f : MathHelper.PiOver4);
            SpriteEffects effects = left ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = texture.Size() * 0.5f; // the middle, so the flash grows evenly
            Vector2 position = Projectile.Center - Main.screenPosition;
            float scale = FalconBladeTuning.ThrownScale;

            float flash = 1f - ticks / (float)Math.Max(1, FalconBladeTuning.ReleaseFlashTicks);
            if (flash > 0f)
                Main.EntitySpriteDraw(texture, position, null, new Color(255, 230, 160, 0) * flash, rotation, origin,
                    scale * (1f + FalconBladeTuning.ReleaseFlashGrow * (1f - flash)), effects, 0);

            Main.EntitySpriteDraw(texture, position, null, Color.Lerp(lightColor, Color.White, 0.35f), rotation, origin, scale, effects, 0);
            if (flash > 0f)
                Main.EntitySpriteDraw(texture, position, null, new Color(255, 255, 255, 0) * flash, rotation, origin, scale, effects, 0);

            if (FalconBladeTuning.ShowHitboxDebug)
            {
                HitLine(out Vector2 from, out Vector2 to);
                DrawDebugLine(from, to, FalconBladeTuning.ThrownHitWidth);
                Rectangle box = Projectile.Hitbox;
                DrawDebugLine(new Vector2(box.Left, box.Center.Y), new Vector2(box.Right, box.Center.Y), box.Height);
            }
            return false;
        }

        // A see-through magenta bar from 'from' to 'to' (world positions), 'width' thick.
        public static void DrawDebugLine(Vector2 from, Vector2 to, float width)
        {
            Vector2 line = to - from;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, from - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.Magenta * 0.45f,
                line.ToRotation(), new Vector2(0f, 0.5f), new Vector2(line.Length(), width), SpriteEffects.None, 0);
        }
    }
}