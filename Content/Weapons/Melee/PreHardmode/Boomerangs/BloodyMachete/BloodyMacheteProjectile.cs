using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.BloodyMachete
{
    /// <summary>
    /// The thrown Bloody Machete. FLYING: an arc under gravity, spin following the speed. IMPLANTED: tip sunk in the ground, drawn behind
    /// tiles, vibrates, throws white sparks, then leaves by itself. RETURN: a straight line to the player, not spinning, tip facing away.
    /// Its rotation is always the world direction of the tip.
    /// MULTIPLAYER: ai[0] = state, ai[1] = facing, ai[2] = the cursor height of the throw (platforms above it are passed through). The owner's client decides landing, return and damage and sets netUpdate on each state
    /// change. Every machine runs the flight, shake, sparks, sound and catch on its own copy. No custom packets.
    /// </summary>
    public class BloodyMacheteProjectile : ModProjectile
    {
        public const int Flying = 0;
        public const int Implanted = 1;
        // 2 (latched) and 4 (snap return) come with patch M2.
        public const int Returning = 3;

        public override string Texture => "Terraria/Images/Item_" + ItemID.BloodyMachete;

        int State => (int)Projectile.ai[0];
        int Facing => Projectile.ai[1] >= 0f ? 1 : -1;
        bool IsOwner => Projectile.owner == Main.myPlayer;

        // Per-machine state, never synced.
        int ticks;
        bool landed;
        int landedTicks;
        bool launched;
        int returnTicks;
        float returnFromRotation;
        float spinTravel;
        int spinSide;       // starts as the facing, flips on every wall bounce
        bool caught;
        Vector2 ground;
        readonly RemoteHitTracker remoteHits = new RemoteHitTracker();

        public override void SetDefaults()
        {
            // One size in every state, so a synced position means the same thing on every machine.
            Projectile.width = BloodyMacheteTuning.HitboxPx;
            Projectile.height = BloodyMacheteTuning.HitboxPx;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10000;
            Projectile.hide = true; // drawn by DrawBehind
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // once per enemy per leg (cleared when the return starts)
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            if (ticks == 0)
            {
                spinSide = Facing;
                if (State == Flying)
                    Projectile.rotation = Projectile.velocity.ToRotation();
            }

            if (IsOwner && State != Returning && Vector2.Distance(owner.Center, Projectile.Center) > BloodyMacheteTuning.MaxDistancePx)
                SetState(Returning);

            if (State == Returning)
            {
                if (Return(owner))
                    return;
            }
            else
            {
                Projectile.timeLeft = 10000;
                if (State == Implanted || landed)
                    Stand();
                else
                    Fly();
            }

            if (!IsOwner && State != Implanted && !(State == Flying && landed))
                remoteHits.Update(Projectile, State, npc => BloodyMacheteFx.Hit(npc.Center));
            ticks++;
        }

        void SetState(int state)
        {
            Projectile.ai[0] = state;
            Projectile.netUpdate = true;
        }

        void Fly()
        {
            Vector2 velocity = Projectile.velocity;
            if (velocity.Y < BloodyMacheteTuning.MaxFallSpeed)
                velocity.Y = Math.Min(velocity.Y + BloodyMacheteTuning.Gravity, BloodyMacheteTuning.MaxFallSpeed);

            Vector2 center = Projectile.Center;
            if (velocity.X != 0f)
            {
                int side = Math.Sign(velocity.X);
                if (TileProbe.FindWall(center, velocity.X + side * BloodyMacheteTuning.WallReachPx, out Vector2 wall))
                {
                    if (Math.Abs(velocity.X) >= BloodyMacheteTuning.BounceMinSpeed)
                    {
                        BloodyMacheteFx.Bounce(wall, side);
                        spinSide = -spinSide;
                    }
                    velocity.X *= -BloodyMacheteTuning.WallBounce;
                }
            }
            if (velocity.Y < 0f && !Collision.CanHitLine(center, 1, 1, center + new Vector2(0f, velocity.Y), 1, 1))
                velocity.Y = 0f;

            float half = BloodyMacheteTuning.BladeLengthPx * 0.5f;
            if (velocity.Y > 0f)
            {
                float reach = half * Math.Abs((float)Math.Sin(Projectile.rotation));
                if (TileProbe.FindTileBelow(center.X, center.Y, reach + velocity.Y, Projectile.ai[2], out Vector2 found))
                {
                    Land(found);
                    return;
                }
            }

            Projectile.velocity = velocity;
            float spin = BloodyMacheteTuning.SpinPerSpeed * velocity.Length();
            Projectile.rotation += spin * spinSide;

            spinTravel += spin;
            if (spinTravel >= MathHelper.TwoPi)
            {
                spinTravel -= MathHelper.TwoPi;
                BloodyMacheteFx.Whoosh(center);
            }
            if (Main.rand.NextFloat() < BloodyMacheteTuning.BloodFlickChance)
            {
                Vector2 direction = Projectile.rotation.ToRotationVector2();
                BloodyMacheteFx.Flick(center + direction * half, velocity + direction.RotatedBy(MathHelper.PiOver2 * spinSide) * (spin * half));
            }

            if (center.Y > Main.maxTilesY * 16f - 200f)
                Projectile.Kill();
        }

        // Upright, tip SinkPx under the surface.
        void Land(Vector2 surface)
        {
            landed = true;
            ground = surface;
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = MathHelper.PiOver2;
            Projectile.Center = new Vector2(surface.X, surface.Y + BloodyMacheteTuning.SinkPx - BloodyMacheteTuning.BladeLengthPx * 0.5f);
            BloodyMacheteFx.Implant(ground);
            if (IsOwner)
                SetState(Implanted);
        }

        void Stand()
        {
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = MathHelper.PiOver2;
            // The surface follows the (synced) position, so every copy agrees with the owner's.
            ground = new Vector2(Projectile.Center.X, Projectile.Center.Y + BloodyMacheteTuning.BladeLengthPx * 0.5f - BloodyMacheteTuning.SinkPx);
            if (!landed)
            {
                landed = true; // the owner's packet arrived before this machine saw the landing
                if (ticks > 0)
                    BloodyMacheteFx.Implant(ground);
            }

            if (landedTicks < BloodyMacheteTuning.VibrateTicks && landedTicks % 5 == 2)
                BloodyMacheteFx.Rattle(ground, 1f - landedTicks / (float)Math.Max(1, BloodyMacheteTuning.VibrateTicks));

            landedTicks++;
            if (IsOwner && landedTicks >= BloodyMacheteTuning.ImplantTicks)
                SetState(Returning);
        }

        // True when it was caught.
        bool Return(Player owner)
        {
            if (!launched)
            {
                launched = true;
                returnFromRotation = Projectile.rotation;
                Projectile.velocity = Vector2.Zero;
                Projectile.timeLeft = BloodyMacheteTuning.ReturnTimeoutTicks;
                Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
                BloodyMacheteFx.PullOut(Projectile.Center);
            }
            returnTicks++;

            Vector2 toOwner = owner.Center - Projectile.Center;
            float distance = toOwner.Length();
            float speed = Math.Min(BloodyMacheteTuning.ReturnMaxSpeed, Math.Max(Projectile.velocity.Length() + BloodyMacheteTuning.ReturnAcceleration, BloodyMacheteTuning.ReturnStartSpeed));
            if (distance <= Math.Max(speed, BloodyMacheteTuning.ReturnCatchDistance))
            {
                caught = true;
                Projectile.Kill();
                return true;
            }
            Projectile.velocity = toOwner / distance * speed;

            float away = (-toOwner).ToRotation();
            float turn = MathHelper.Clamp(returnTicks / (float)Math.Max(1, BloodyMacheteTuning.ReturnTurnTicks), 0f, 1f);
            Projectile.rotation = returnFromRotation.AngleLerp(away, MathHelper.SmoothStep(0f, 1f, turn));

            if (Main.rand.NextBool(3))
                BloodyMacheteFx.Flick(Projectile.Center + Projectile.rotation.ToRotationVector2() * (BloodyMacheteTuning.BladeLengthPx * 0.5f), Projectile.velocity);
            return false;
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return State == Implanted || (State == Flying && landed) ? false : (bool?)null;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            bool back = State == Returning;
            modifiers.SourceDamage *= back ? BloodyMacheteTuning.ReturnDamageFactor : BloodyMacheteTuning.ThrowDamageFactor;
            modifiers.Knockback *= back ? BloodyMacheteTuning.ReturnKnockbackFactor : BloodyMacheteTuning.ThrowKnockbackFactor;
            modifiers.HitDirectionOverride = target.Center.X > Projectile.Center.X ? 1 : -1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            BloodyMacheteFx.Hit(target.Center);
        }

        public override void OnKill(int timeLeft)
        {
            if (caught)
                BloodyMacheteFx.Catch(Projectile.Center);
            else
                BloodyMacheteFx.Vanish(Projectile.Center);
        }

        // ---- drawing ----

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (State == Implanted || (State == Flying && landed))
                behindNPCsAndTiles.Add(index);
            else
                overPlayers.Add(index);
        }

        // Ismail's PNG when it exists, else the vanilla item sprite. 'tipAngle' is the world direction of the tip; drawn about the sprite's center.
        public static void DrawBlade(Vector2 center, float tipAngle, int facing, Color color)
        {
            Texture2D texture;
            if (ModContent.RequestIfExists("IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Boomerangs/BloodyMachete/BloodyMacheteProjectile", out Asset<Texture2D> art, AssetRequestMode.ImmediateLoad))
                texture = art.Value;
            else
            {
                Main.instance.LoadItem(ItemID.BloodyMachete);
                texture = TextureAssets.Item[ItemID.BloodyMachete].Value;
            }

            float spriteTip = MathHelper.ToRadians(BloodyMacheteTuning.SpriteTipAngleDeg);
            if (facing < 0)
                spriteTip = MathHelper.Pi - spriteTip; // mirrored
            Main.EntitySpriteDraw(texture, center - Main.screenPosition, null, color, tipAngle - spriteTip, texture.Size() * 0.5f,
                BloodyMacheteTuning.DrawScale, facing < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 center = Projectile.Center;
            float rotation = Projectile.rotation;
            int age = landedTicks;
            if (State != Returning && landed && age < BloodyMacheteTuning.VibrateTicks)
            {
                // The tip stays in the ground, the blade shakes about it.
                float left = 1f - age / (float)Math.Max(1, BloodyMacheteTuning.VibrateTicks);
                rotation += MathHelper.ToRadians(BloodyMacheteTuning.VibrateDeg) * left * (float)Math.Sin(age * BloodyMacheteTuning.VibrateSpeed);
                float half = BloodyMacheteTuning.BladeLengthPx * 0.5f;
                Vector2 tip = center + new Vector2(0f, half);
                center = tip - rotation.ToRotationVector2() * half;
                center.X += (age % 2 == 0 ? 1f : -1f) * BloodyMacheteTuning.VibrateJitterPx * left;
            }
            DrawBlade(center, rotation, Facing, lightColor);

            if (BloodyMacheteTuning.ShowHitboxDebug)
                DrawDebug();
            return false;
        }

        void DrawDebug()
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle box = Projectile.Hitbox;
            box.Offset(-(int)Main.screenPosition.X, -(int)Main.screenPosition.Y);
            Main.spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, 1), Color.Magenta);
            Main.spriteBatch.Draw(pixel, new Rectangle(box.X, box.Bottom - 1, box.Width, 1), Color.Magenta);
            Main.spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, 1, box.Height), Color.Magenta);
            Main.spriteBatch.Draw(pixel, new Rectangle(box.Right - 1, box.Y, 1, box.Height), Color.Magenta);
            Vector2 tip = Projectile.Center + Projectile.rotation.ToRotationVector2() * (BloodyMacheteTuning.BladeLengthPx * 0.5f) - Main.screenPosition;
            Main.spriteBatch.Draw(pixel, new Rectangle((int)tip.X - 2, (int)tip.Y - 2, 4, 4), Color.Magenta);
        }
    }
}
