using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Tune = IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors.StylishScissorsTuning;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// The thrown half. FLYING: an arc under gravity with a spin, bouncing off walls. IMPLANTED: tip sunk in a floor tile, rattling and
    /// throwing sparks, staying there until the right click recalls it. RETURNING: a straight line to the player, tip facing away.
    /// Its rotation is the world direction of the tip; its centre is the screw.
    /// MULTIPLAYER: ai[0] = state, ai[1] = facing, ai[2] = the cursor height of the throw (platforms above it are passed through). The owner's
    /// client decides landing, recall and damage and sets netUpdate on each state change. Every machine runs flight, rattle, trail, sparks,
    /// sound and catch on its own copy. No custom packets.
    /// </summary>
    public class StylishScissorsHalfProjectile : ModProjectile
    {
        public const int Flying = 0;
        public const int Implanted = 1;
        public const int Returning = 3; // 2 is kept for "stuck in an enemy" (next patch)

        public override string Texture => "Terraria/Images/Item_3352";

        int State => (int)Projectile.ai[0];
        bool IsOwner => Projectile.owner == Main.myPlayer;
        int Facing => Projectile.ai[1] >= 0f ? 1 : -1;

        // Per-machine state, never synced.
        int ticks;
        bool landed;
        int landedTicks;
        bool launched;
        int returnTicks;
        float returnFromRotation;
        float spinTravel;
        int spinSide;
        bool caught;
        PixelTrail trail;

        public override void SetDefaults()
        {
            Projectile.width = Tune.ThrownHitboxPx;
            Projectile.height = Tune.ThrownHitboxPx;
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

        // Owner's client: the right click. Nothing to do if it is already on its way back.
        public void Recall()
        {
            if (State != Returning)
                SetState(Returning);
        }

        void SetState(int state)
        {
            Projectile.ai[0] = state;
            Projectile.netUpdate = true;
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

            if (IsOwner && State != Returning && Vector2.Distance(owner.Center, Projectile.Center) > Tune.ThrownMaxDistancePx)
                SetState(Returning);

            trail?.Tick();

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
            ticks++;
        }

        void Fly()
        {
            Vector2 velocity = Projectile.velocity;
            velocity.Y = Math.Min(velocity.Y + Tune.ThrowGravity, Tune.ThrowMaxFallSpeed);

            Vector2 center = Projectile.Center;
            if (velocity.X != 0f)
            {
                int side = Math.Sign(velocity.X);
                if (TileProbe.FindWall(center, velocity.X + side * Tune.ThrownTipPx * 0.7f, out Vector2 wall))
                {
                    if (Math.Abs(velocity.X) >= Tune.BounceMinSpeed)
                    {
                        StylishScissorsFx.Bounce(wall, side);
                        spinSide = -spinSide;
                    }
                    velocity.X *= -Tune.WallBounce;
                }
            }
            if (velocity.Y < 0f && !Collision.CanHitLine(center, 1, 1, center + new Vector2(0f, velocity.Y), 1, 1))
                velocity.Y = 0f;

            if (velocity.Y > 0f)
            {
                float reach = Tune.ThrownTipPx * Math.Abs((float)Math.Sin(Projectile.rotation));
                if (TileProbe.FindTileBelow(center.X, center.Y, reach + velocity.Y, Projectile.ai[2], out Vector2 found))
                {
                    Land(found);
                    return;
                }
            }

            Projectile.velocity = velocity;
            float spin = Tune.SpinPerSpeed * velocity.Length();
            Projectile.rotation += spin * spinSide;
            spinTravel += spin;
            if (spinTravel >= MathHelper.TwoPi)
            {
                spinTravel -= MathHelper.TwoPi;
                StylishScissorsFx.Whoosh(center);
            }
            LayTrail(center + velocity);

            if (center.Y > Main.maxTilesY * 16f - 200f)
                Projectile.Kill();
        }

        // Upright, tip SinkPx under the surface.
        void Land(Vector2 surface)
        {
            landed = true;
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = MathHelper.PiOver2;
            Projectile.Center = new Vector2(surface.X, surface.Y + Tune.SinkPx - Tune.ThrownTipPx);
            StylishScissorsFx.Implant(surface);
            if (IsOwner)
                SetState(Implanted);
        }

        void Stand()
        {
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = MathHelper.PiOver2;
            Vector2 ground = new Vector2(Projectile.Center.X, Projectile.Center.Y + Tune.ThrownTipPx - Tune.SinkPx);
            if (!landed)
            {
                landed = true; // the owner's packet arrived before this machine saw the landing
                if (ticks > 0)
                    StylishScissorsFx.Implant(ground);
            }
            if (landedTicks < Tune.RattleTicks && landedTicks % 5 == 2)
                StylishScissorsFx.Rattle(ground, 1f - landedTicks / (float)Math.Max(1, Tune.RattleTicks));
            landedTicks++;
        }

        // True when it was caught.
        bool Return(Player owner)
        {
            if (!launched)
            {
                launched = true;
                returnFromRotation = Projectile.rotation;
                Projectile.velocity = Vector2.Zero;
                Projectile.timeLeft = Tune.ReturnTimeoutTicks;
                Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
                StylishScissorsFx.PullOut(Projectile.Center);
            }
            returnTicks++;

            Vector2 toOwner = owner.Center - Projectile.Center;
            float distance = toOwner.Length();
            float speed = Math.Min(Tune.ReturnMaxSpeed, Math.Max(Projectile.velocity.Length() + Tune.ReturnAcceleration, Tune.ReturnStartSpeed));
            if (distance <= Math.Max(speed, Tune.ReturnCatchDistance))
            {
                caught = true;
                Projectile.Kill();
                return true;
            }
            Projectile.velocity = toOwner / distance * speed;
            float turn = MathHelper.Clamp(returnTicks / (float)Math.Max(1, Tune.ReturnTurnTicks), 0f, 1f);
            Projectile.rotation = returnFromRotation.AngleLerp((-toOwner).ToRotation(), MathHelper.SmoothStep(0f, 1f, turn));
            LayTrail(Projectile.Center + Projectile.velocity);
            return false;
        }

        // A line off the tip, in world coordinates (the half is away from the player).
        void LayTrail(Vector2 center)
        {
            if (Main.dedServ)
                return;
            trail ??= new PixelTrail(new StylishScissorsTrailStyle(), IsOwner);
            trail.Add(center + Projectile.rotation.ToRotationVector2() * Tune.ThrownTipPx);
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return State == Implanted || (State == Flying && landed) ? false : (bool?)null;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            bool back = State == Returning;
            modifiers.SourceDamage *= back ? Tune.ReturnDamageMultiplier : Tune.ThrowDamageMultiplier;
            modifiers.Knockback *= back ? Tune.ReturnKnockbackMultiplier : Tune.ThrowKnockbackMultiplier;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            StylishScissorsFx.PlayHit(target.Center);
        }

        public override void OnKill(int timeLeft)
        {
            if (caught)
                StylishScissorsFx.PlaySnap(Projectile.Center, 0f); // the halves merge
            DetachedTrails.Hand(trail);
            trail = null;
        }

        // ---- drawing ----

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            (State == Implanted ? behindNPCsAndTiles : overPlayers).Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            trail?.Draw();
            float rotation = Projectile.rotation;
            if (State == Implanted && landedTicks < Tune.RattleTicks)
            {
                float left = 1f - landedTicks / (float)Math.Max(1, Tune.RattleTicks);
                rotation += (float)Math.Sin(landedTicks * Tune.RattleSpeed) * MathHelper.ToRadians(Tune.RattleDeg) * left;
            }
            Color light = Lighting.GetColor((int)(Projectile.Center.X / 16f), (int)((Projectile.Center.Y - 8f) / 16f));
            DrawHalf(Tune.ThrowUpperHalf, Projectile.Center, rotation, Facing, 1f, light);
            return false;
        }

        // One half with its screw at 'screw' and its tip pointing along 'tipAngle' (world). Facing left mirrors it like a vanilla sword.
        // The throw arm draws with this too.
        public static void DrawHalf(bool upperHalf, Vector2 screw, float tipAngle, int facing, float scale, Color light)
        {
            Texture2D texture = StylishScissorsArt.Half(upperHalf).Value;
            float rotation = tipAngle + MathHelper.ToRadians(facing > 0 ? 45f : 135f);
            SpriteEffects effects = facing > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, screw - Main.screenPosition, null, Color.Lerp(light, Color.White, 0.2f), rotation,
                new Vector2(texture.Width, texture.Height) * 0.5f, scale, effects, 0);
        }
    }
}
