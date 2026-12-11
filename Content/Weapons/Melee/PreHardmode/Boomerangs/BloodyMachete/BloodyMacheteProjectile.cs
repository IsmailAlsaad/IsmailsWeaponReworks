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
    /// LATCHED: an enemy hit on the way out sticks it into that enemy: a pause, a frenzy of hits, the snap (with Bleeding), then
    /// SNAP RETURN: a fast return with a trail. If the enemy is lost first, a normal return.
    /// Its rotation is always the world direction of the tip.
    /// MULTIPLAYER: ai[0] = state, ai[1] = facing, ai[2] = the cursor height of the throw (platforms above it are passed through).
    /// While latched ai[1] = enemy index + contact distance / 1024, ai[2] = contact angle from the enemy's center and velocity = the way the
    /// tip points (away from the player at the moment of the hit; the projectile does not move by it). The owner's client
    /// decides landing, latch, snap, return and damage and sets netUpdate on each state change. Every machine runs the flight, timers,
    /// shake, outline, afterimages, trail, sparks, sound and catch on its own copy. No custom packets.
    /// </summary>
    public class BloodyMacheteProjectile : ModProjectile
    {
        public const int Flying = 0;
        public const int Implanted = 1;
        public const int Latched = 2;
        public const int Returning = 3;
        public const int SnapReturn = 4;

        public override string Texture => "Terraria/Images/Item_" + ItemID.BloodyMachete;

        int State => (int)Projectile.ai[0];
        bool IsOwner => Projectile.owner == Main.myPlayer;
        bool InReturn => State == Returning || State == SnapReturn;
        float TipReach => BloodyMacheteTuning.BladeLengthPx * 0.5f - BloodyMacheteTuning.LatchSinkPx; // blade center to contact point
        float FrenzyAmount => MathHelper.Clamp((latchTicks - BloodyMacheteTuning.StillTicks) / (float)Math.Max(1, BloodyMacheteTuning.FrenzyTicks), 0f, 1f);
        Vector2 ContactPoint => Projectile.Center + Projectile.rotation.ToRotationVector2() * TipReach;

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
        int facing = 1;     // captured on the first tick: ai[1] is reused while latched
        int latchTicks;
        int latchIndex = -1;
        int latchType;
        int nextHit;
        bool hitDue;        // this tick's latched hit may land
        bool snapping;
        AfterimageTrail echoes; // visual only
        PixelTrail trail;       // visual only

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
                facing = (State == Latched ? Projectile.velocity.X : Projectile.ai[1]) >= 0f ? 1 : -1;
                spinSide = facing;
                if (State == Flying)
                    Projectile.rotation = Projectile.velocity.ToRotation();
            }

            if (IsOwner && !InReturn && Vector2.Distance(owner.Center, Projectile.Center) > BloodyMacheteTuning.MaxDistancePx)
                SetState(Returning);

            echoes?.Tick();
            trail?.Tick();

            if (InReturn)
            {
                if (Return(owner))
                    return;
            }
            else
            {
                Projectile.timeLeft = 10000;
                if (State == Latched)
                    Cling();
                else if (State == Implanted || landed)
                    Stand();
                else
                    Fly();
            }

            // Latched hits have their own effects, run by every machine from the same timer.
            if (!IsOwner && State != Latched && State != Implanted && !(State == Flying && landed))
                remoteHits.Update(Projectile, State, npc =>
                {
                    if (npc.whoAmI != latchIndex)
                        BloodyMacheteFx.Hit(npc.Center);
                });
            ticks++;
        }

        public override bool ShouldUpdatePosition() => State != Latched;

        // Stuck in an enemy: it follows it, waits, then hits faster and faster until the snap. Every machine counts the same ticks.
        void Cling()
        {
            Projectile.rotation = Projectile.velocity.ToRotation(); // fixed at the hit, synced
            latchIndex = (int)Projectile.ai[1];
            float depth = (Projectile.ai[1] - latchIndex) * 1024f;
            NPC npc = latchIndex >= 0 && latchIndex < Main.maxNPCs ? Main.npc[latchIndex] : null;
            if (latchTicks == 0 && npc != null && npc.active)
            {
                latchType = npc.type;
                nextHit = BloodyMacheteTuning.StillTicks;
            }
            bool present = npc != null && npc.active && npc.type == latchType;
            if (present)
                Projectile.Center = npc.Center + Projectile.ai[2].ToRotationVector2() * depth - Projectile.rotation.ToRotationVector2() * TipReach;

            latchTicks++;
            hitDue = false;
            Vector2 outward = -Projectile.rotation.ToRotationVector2();
            int snapTick = BloodyMacheteTuning.StillTicks + BloodyMacheteTuning.FrenzyTicks;

            // Checked first: an enemy the snap killed still gets the snap return.
            if (latchTicks > snapTick)
            {
                if (IsOwner)
                    SetState(SnapReturn);
                return;
            }
            if (!present || npc.dontTakeDamage)
            {
                if (IsOwner)
                    SetState(Returning);
                return;
            }
            if (latchTicks == 1)
                BloodyMacheteFx.Latch(ContactPoint, outward);

            float t = FrenzyAmount;
            if (latchTicks == snapTick)
            {
                snapping = true;
                hitDue = true;
            }
            else if (latchTicks >= nextHit && latchTicks > 1)
            {
                hitDue = true;
                nextHit = latchTicks + Math.Max(1, (int)Math.Round(MathHelper.Lerp(BloodyMacheteTuning.FrenzyFirstInterval, BloodyMacheteTuning.FrenzyLastInterval, t)));
                BloodyMacheteFx.FrenzyHit(ContactPoint, outward, t);
            }
            if (hitDue)
                Projectile.localNPCImmunity[latchIndex] = 0;

            int echoEvery = Math.Max(1, (int)Math.Round(MathHelper.Lerp(BloodyMacheteTuning.EchoFirstInterval, BloodyMacheteTuning.EchoLastInterval, t)));
            if (!Main.dedServ && latchTicks > BloodyMacheteTuning.StillTicks && latchTicks % echoEvery == 0)
            {
                echoes ??= NewEchoes();
                echoes.Add(Projectile.Center, Projectile.rotation, MathHelper.Lerp(BloodyMacheteTuning.EchoFirstScale, BloodyMacheteTuning.EchoLastScale, t),
                    BloodyMacheteTuning.EchoColor * (0.35f + 0.45f * t));
            }
        }

        AfterimageTrail NewEchoes()
        {
            Texture2D texture = BladeTexture();
            int side = facing;
            // Scale holds how big this one grows: it starts at the blade's size and swells as it fades.
            return new AfterimageTrail(BloodyMacheteTuning.EchoLifeTicks, (image, age) =>
                DrawSprite(texture, image.Position, image.Rotation, side, image.Color * (1f - age), MathHelper.Lerp(1f, image.Scale, age)));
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
                if (latchTicks > 0)
                {
                    Projectile.localNPCImmunity[latchIndex] = -1; // pulling out is not another hit
                    if (State == SnapReturn)
                        BloodyMacheteFx.Snap(ContactPoint, -Projectile.rotation.ToRotationVector2());
                    else
                        BloodyMacheteFx.LatchLost(ContactPoint);
                }
                if (State == SnapReturn && !Main.dedServ)
                {
                    trail = new PixelTrail(new BloodyMacheteTrailStyle(), IsOwner);
                    trail.Add(Projectile.Center);
                }
                BloodyMacheteFx.PullOut(Projectile.Center);
            }
            returnTicks++;
            bool fast = State == SnapReturn;

            Vector2 toOwner = owner.Center - Projectile.Center;
            float distance = toOwner.Length();
            float speed = Math.Min(fast ? BloodyMacheteTuning.SnapReturnMaxSpeed : BloodyMacheteTuning.ReturnMaxSpeed,
                Math.Max(Projectile.velocity.Length() + (fast ? BloodyMacheteTuning.SnapReturnAcceleration : BloodyMacheteTuning.ReturnAcceleration),
                    fast ? BloodyMacheteTuning.SnapReturnStartSpeed : BloodyMacheteTuning.ReturnStartSpeed));
            if (distance <= Math.Max(speed, BloodyMacheteTuning.ReturnCatchDistance))
            {
                caught = true;
                Projectile.Kill();
                return true;
            }
            Projectile.velocity = toOwner / distance * speed;

            float away = (-toOwner).ToRotation();
            float turn = MathHelper.Clamp(returnTicks / (float)Math.Max(1, fast ? BloodyMacheteTuning.SnapReturnTurnTicks : BloodyMacheteTuning.ReturnTurnTicks), 0f, 1f);
            Projectile.rotation = returnFromRotation.AngleLerp(away, MathHelper.SmoothStep(0f, 1f, turn));
            trail?.Add(Projectile.Center + Projectile.velocity); // where the blade is after this tick's move

            if (Main.rand.NextBool(3))
                BloodyMacheteFx.Flick(Projectile.Center + Projectile.rotation.ToRotationVector2() * (BloodyMacheteTuning.BladeLengthPx * 0.5f), Projectile.velocity);
            return false;
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return State == Implanted || (State == Flying && landed) ? false : (bool?)null;
        }

        // While latched only its own enemy, and only on the ticks the timer says.
        public override bool? CanHitNPC(NPC target)
        {
            if (State != Latched)
                return null;
            return hitDue && target.whoAmI == latchIndex ? null : (bool?)false;
        }

        public override bool CanHitPvp(Player target) => State != Latched;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return State == Latched ? true : (bool?)null; // CanHitNPC has already picked the one enemy
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (State == Latched)
            {
                modifiers.SourceDamage *= snapping ? BloodyMacheteTuning.SnapDamageFactor : BloodyMacheteTuning.FrenzyDamageFactor;
                if (snapping)
                    modifiers.Knockback *= BloodyMacheteTuning.SnapKnockbackFactor;
                else
                    modifiers.DisableKnockback();
            }
            else
            {
                modifiers.SourceDamage *= InReturn ? BloodyMacheteTuning.ReturnDamageFactor : BloodyMacheteTuning.ThrowDamageFactor;
                modifiers.Knockback *= InReturn ? BloodyMacheteTuning.ReturnKnockbackFactor : BloodyMacheteTuning.ThrowKnockbackFactor;
            }
            modifiers.HitDirectionOverride = target.Center.X > Projectile.Center.X ? 1 : -1;
        }

        // Owner's client only.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (State == Latched)
            {
                if (snapping)
                    target.AddBuff(BuffID.Bleeding, BloodyMacheteTuning.BleedTicks); // AddBuff syncs itself
                return;
            }
            if (State == Flying && !landed && target.active && target.life > 0)
            {
                Latch(target);
                return;
            }
            BloodyMacheteFx.Hit(target.Center);
        }

        // Owner only: where it touched, stored as enemy index + distance / 1024 and the angle, so every machine puts it at the same spot.
        void Latch(NPC target)
        {
            Vector2 offset = Contact.EntryPoint(Projectile.Center - Projectile.velocity, Projectile.Center, target.Hitbox) - target.Center;
            float length = Math.Min(offset.Length(), 1000f);
            float angle = length > 0.01f ? offset.ToRotation() : (-Projectile.velocity).ToRotation();
            Projectile.ai[1] = target.whoAmI + length / 1024f;
            Projectile.ai[2] = angle;
            Vector2 contact = target.Center + angle.ToRotationVector2() * length;
            Projectile.velocity = (contact - Main.player[Projectile.owner].MountedCenter).SafeNormalize(-angle.ToRotationVector2());
            SetState(Latched);
        }

        public override void OnKill(int timeLeft)
        {
            DetachedTrails.Hand(echoes);
            DetachedTrails.Hand(trail);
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
            else if (State == Latched && BloodyMacheteTuning.LatchBehindEnemy)
                behindNPCs.Add(index);
            else
                overPlayers.Add(index);
        }

        // Ismail's PNG when it exists, else the vanilla item sprite. 'tipAngle' is the world direction of the tip; drawn about the sprite's center.
        public static void DrawBlade(Vector2 center, float tipAngle, int facing, Color color)
        {
            DrawSprite(BladeTexture(), center, tipAngle, facing, color, 1f);
        }

        static Texture2D BladeTexture()
        {
            if (ModContent.RequestIfExists("IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Boomerangs/BloodyMachete/BloodyMacheteProjectile", out Asset<Texture2D> art, AssetRequestMode.ImmediateLoad))
                return art.Value;
            Main.instance.LoadItem(ItemID.BloodyMachete);
            return TextureAssets.Item[ItemID.BloodyMachete].Value;
        }

        // The sprite's own rotation for a blade whose tip points along 'tipAngle'.
        static float SpriteRotation(float tipAngle, int facing)
        {
            float spriteTip = MathHelper.ToRadians(BloodyMacheteTuning.SpriteTipAngleDeg);
            if (facing < 0)
                spriteTip = MathHelper.Pi - spriteTip; // mirrored
            return tipAngle - spriteTip;
        }

        static void DrawSprite(Texture2D texture, Vector2 center, float tipAngle, int facing, Color color, float scale)
        {
            Main.EntitySpriteDraw(texture, center - Main.screenPosition, null, color, SpriteRotation(tipAngle, facing), texture.Size() * 0.5f,
                BloodyMacheteTuning.DrawScale * scale, facing < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        }

        // PixelOutline is written for a sword drawn from its hilt corner, so hand it that corner for a blade centered on 'center'.
        void DrawOutline(Vector2 center, float tipAngle, float t)
        {
            Texture2D texture = BladeTexture();
            float rotation = SpriteRotation(tipAngle, facing);
            float scale = BloodyMacheteTuning.DrawScale;
            Vector2 origin = new Vector2(facing > 0 ? 0f : texture.Width, texture.Height);
            Vector2 hiltToCenter = new Vector2(facing > 0 ? texture.Width * 0.5f : -texture.Width * 0.5f, -texture.Height * 0.5f);
            Vector2 position = center - Main.screenPosition - (hiltToCenter * scale).RotatedBy(rotation);
            PixelOutline.Draw(texture, position, rotation, origin, scale, facing > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, facing,
                MathHelper.Lerp(0.35f, 1f, t), MathHelper.Lerp(BloodyMacheteTuning.OutlineMinPx, BloodyMacheteTuning.OutlineMaxPx, t),
                BloodyMacheteTuning.OutlineGlowScale, BloodyMacheteTuning.OutlineColor, BloodyMacheteTuning.OutlineCoreColor);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 center = Projectile.Center;
            float rotation = Projectile.rotation;
            int age = landedTicks;
            trail?.Draw();
            echoes?.Draw();
            if (State == Latched && latchTicks > BloodyMacheteTuning.StillTicks)
            {
                // The blade saws in and out along its own length, harder and harder.
                float t = FrenzyAmount;
                Vector2 contact = ContactPoint;
                float slide = BloodyMacheteTuning.FrenzyShakePx * t * (float)Math.Sin(latchTicks * BloodyMacheteTuning.FrenzyShakeSpeed); // + is deeper
                center = contact - rotation.ToRotationVector2() * (TipReach - slide);
                DrawOutline(center, rotation, t);
            }
            else if (!InReturn && landed && age < BloodyMacheteTuning.VibrateTicks)
            {
                // The tip stays in the ground, the blade shakes about it.
                float left = 1f - age / (float)Math.Max(1, BloodyMacheteTuning.VibrateTicks);
                rotation += MathHelper.ToRadians(BloodyMacheteTuning.VibrateDeg) * left * (float)Math.Sin(age * BloodyMacheteTuning.VibrateSpeed);
                float half = BloodyMacheteTuning.BladeLengthPx * 0.5f;
                Vector2 tip = center + new Vector2(0f, half);
                center = tip - rotation.ToRotationVector2() * half;
                center.X += (age % 2 == 0 ? 1f : -1f) * BloodyMacheteTuning.VibrateJitterPx * left;
            }
            DrawBlade(center, rotation, facing, lightColor);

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
