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
    /// The thrown scissors, shut. FLYING: an arc under gravity with a spin, bouncing off walls. STUCK: tip in the first enemy it hits, moving
    /// with it while the enemy Bleeds (Common/BleedNPC). DROPPING: the enemy is gone, it falls. IMPLANTED: tip sunk in a floor, rattling and
    /// sparking until recalled. RETURNING / SNAP RETURN (torn out of an enemy): back to the player, harmless, looks only.
    /// Its rotation is the world direction of the tip; its centre is the screw.
    /// MULTIPLAYER: ai[0] = state, ai[1] = facing, ai[2] = the cursor height of the throw (platforms above it are passed through). While stuck
    /// ai[1] = enemy index + contact distance / 1024, ai[2] = contact angle from the enemy's centre and velocity = the way the tip points (the
    /// Bloody Machete's encoding). The owner's client decides landing, sticking, dropping, recall, damage and Bleeding and sets netUpdate on
    /// each state change. Every machine runs the movement, trails, effects, sounds and catch on its own copy. No custom packets.
    /// </summary>
    public class StylishScissorsThrownProjectile : ModProjectile
    {
        public const int Flying = 0;
        public const int Implanted = 1;
        public const int Stuck = 2;
        public const int Returning = 3;
        public const int SnapReturn = 4;
        public const int Dropping = 5;

        public override string Texture => "Terraria/Images/Item_3352";

        int State => (int)Projectile.ai[0];
        bool IsOwner => Projectile.owner == Main.myPlayer;
        bool InReturn => State == Returning || State == SnapReturn;
        float TipReach => Tune.ThrownTipPx - Tune.StickSinkPx; // screw to the contact point
        Vector2 ContactPoint => Projectile.Center + Projectile.rotation.ToRotationVector2() * TipReach;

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
        int facing = 1;   // captured on the first tick: ai[1] is reused while stuck
        int stuckTicks;
        int stuckType;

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
            if (!InReturn)
                SetState(State == Stuck ? SnapReturn : Returning);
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
                facing = (State == Stuck ? Projectile.velocity.X : Projectile.ai[1]) >= 0f ? 1 : -1;
                spinSide = facing;
                if (State == Flying)
                    Projectile.rotation = Projectile.velocity.ToRotation();
            }

            if (IsOwner && !InReturn && Vector2.Distance(owner.Center, Projectile.Center) > Tune.ThrownMaxDistancePx)
                Recall();

            trail?.Tick();

            if (InReturn)
            {
                if (Return(owner))
                    return;
            }
            else
            {
                Projectile.timeLeft = 10000;
                if (State == Stuck)
                    Cling();
                else if (State == Implanted || landed)
                    Stand();
                else
                    Fly();
            }
            ticks++;
        }

        public override bool ShouldUpdatePosition() => State != Stuck;

        // Stuck in an enemy: follows it. The owner keeps a short Bleeding topped up, so it ends shortly after the scissors are torn out.
        void Cling()
        {
            landed = false; // another machine may have guessed a landing before the owner's packet
            Projectile.rotation = Projectile.velocity.ToRotation(); // fixed at the hit, synced
            int index = (int)Projectile.ai[1];
            float depth = (Projectile.ai[1] - index) * 1024f;
            NPC npc = index >= 0 && index < Main.maxNPCs ? Main.npc[index] : null;
            if (stuckTicks == 0 && npc != null && npc.active)
                stuckType = npc.type;
            if (npc == null || !npc.active || npc.type != stuckType)
            {
                if (IsOwner)
                    Drop();
                return;
            }
            Projectile.Center = npc.Center + Projectile.ai[2].ToRotationVector2() * depth - Projectile.rotation.ToRotationVector2() * TipReach;

            if (stuckTicks == 0)
                StylishScissorsFx.Stick(ContactPoint, -Projectile.rotation.ToRotationVector2());
            else if (stuckTicks % Math.Max(1, Tune.DripIntervalTicks) == 0)
                StylishScissorsFx.Drip(ContactPoint);
            if (IsOwner && stuckTicks % Math.Max(1, Tune.BleedRefreshTicks) == 0)
                npc.AddBuff(BuffID.Bleeding, Tune.BleedTicks); // AddBuff syncs itself
            if (stuckTicks > 0 && stuckTicks % Math.Max(1, Tune.BleedSoundIntervalTicks) == 0 && npc.HasBuff(BuffID.Bleeding))
                StylishScissorsFx.Bleed(ContactPoint);
            stuckTicks++;
        }

        // Owner only: the enemy is gone, the scissors fall and wait on the floor.
        void Drop()
        {
            Projectile.ai[1] = facing;
            Projectile.ai[2] = Projectile.Center.Y;
            Projectile.velocity = new Vector2(0f, -Tune.DropPopSpeed);
            SetState(Dropping);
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
                if (State == SnapReturn)
                {
                    StylishScissorsFx.TearOut(ContactPoint, -Projectile.rotation.ToRotationVector2());
                    DetachedTrails.Hand(trail);
                    trail = Main.dedServ ? null : new PixelTrail(new StylishScissorsRecallTrailStyle(), IsOwner);
                }
                else
                    StylishScissorsFx.PullOut(Projectile.Center);
            }
            returnTicks++;

            Vector2 toOwner = owner.Center - Projectile.Center;
            float distance = toOwner.Length();
            bool fast = State == SnapReturn;
            float speed = Math.Min(fast ? Tune.SnapReturnMaxSpeed : Tune.ReturnMaxSpeed,
                Math.Max(Projectile.velocity.Length() + (fast ? Tune.SnapReturnAcceleration : Tune.ReturnAcceleration),
                    fast ? Tune.SnapReturnStartSpeed : Tune.ReturnStartSpeed));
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

        // Only the way out hurts: nothing while stuck, falling, planted or coming back.
        public override bool? CanDamage()
        {
            return State == Flying && !landed ? (bool?)null : false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Tune.ThrowDamageMultiplier;
            modifiers.Knockback *= Tune.ThrowKnockbackMultiplier;
        }

        // Owner's client only. An enemy that survives the hit gets the scissors stuck in it.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            StylishScissorsFx.PlayHit(target.Center);
            if (State != Flying || landed || !target.active || target.life <= 0)
                return;

            // Where it touched, as enemy index + distance / 1024 and the angle, so every machine puts it at the same spot.
            Vector2 offset = Contact.EntryPoint(Projectile.Center - Projectile.velocity, Projectile.Center, target.Hitbox) - target.Center;
            float length = Math.Min(offset.Length(), 1000f);
            float angle = length > 0.01f ? offset.ToRotation() : (-Projectile.velocity).ToRotation();
            Projectile.ai[1] = target.whoAmI + length / 1024f;
            Projectile.ai[2] = angle;
            Vector2 contact = target.Center + angle.ToRotationVector2() * length;
            Projectile.velocity = (contact - Main.player[Projectile.owner].MountedCenter).SafeNormalize(-angle.ToRotationVector2());
            SetState(Stuck);
        }

        public override void OnKill(int timeLeft)
        {
            if (caught)
                StylishScissorsFx.PlaySnap(Projectile.Center, 0f); // the halves merge
            // The catch happens a little short of the player: the trail's head carries on to the centre, then the line fades into it.
            if (InReturn)
                trail?.Add(Main.player[Projectile.owner].Center);
            DetachedTrails.Hand(trail);
            trail = null;
        }

        // ---- drawing ----

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (State == Implanted || (State == Flying && landed))
                behindNPCsAndTiles.Add(index);
            else if (State == Stuck)
                behindNPCs.Add(index); // the enemy covers the sunk tip
            else
                overPlayers.Add(index);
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
            else if (State == Stuck && stuckTicks < Tune.StickShudderTicks)
            {
                float left = 1f - stuckTicks / (float)Math.Max(1, Tune.StickShudderTicks);
                rotation += (float)Math.Sin(stuckTicks * Tune.RattleSpeed) * MathHelper.ToRadians(Tune.RattleDeg) * left;
            }
            Color light = Lighting.GetColor((int)(Projectile.Center.X / 16f), (int)((Projectile.Center.Y - 8f) / 16f));
            // Rattle and shudder about the tip, so it stays put and the handles swing.
            Vector2 tip = Projectile.Center + Projectile.rotation.ToRotationVector2() * Tune.ThrownTipPx;
            Vector2 screw = tip - rotation.ToRotationVector2() * Tune.ThrownTipPx;
            DrawScissors(screw, rotation, facing, 1f, light);
            return false;
        }

        // The shut scissors: both halves with their screw at 'screw' and the tip pointing along 'tipAngle' (world). The throw arm draws with
        // this too. Facing left mirrors them like a vanilla sword.
        public static void DrawScissors(Vector2 screw, float tipAngle, int facing, float scale, Color light)
        {
            float rotation = tipAngle + MathHelper.ToRadians(facing > 0 ? 45f : 135f);
            SpriteEffects effects = facing > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            for (int half = 0; half < 2; half++)
            {
                Texture2D texture = StylishScissorsArt.Half(half == 1).Value; // the lower half first, the upper on top
                Main.EntitySpriteDraw(texture, screw - Main.screenPosition, null, Color.Lerp(light, Color.White, 0.2f), rotation,
                    new Vector2(texture.Width, texture.Height) * 0.5f, scale, effects, 0);
            }
        }
    }
}