using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>
    /// The thrown copy of the blade. STRAIGHT: point first, no gravity, for StraightTicks. FALLING: gravity and a tumble, also after it
    /// bounces off an enemy. KNOCKED: hit by another blade while falling, it flies straight along that blade's line with its tip held on the
    /// nearest enemy. STUCK: a block (not a platform) takes the tip, drawn behind tiles; it rattles, rests and fades away. While stuck velocity
    /// is the way the tip points. Only a block or LifeTicks ends a blade. Projectile.rotation is the world direction of the tip.
    /// MULTIPLAYER: ai[0] = state, ai[1] = a serial that changes with every bounce and knock, ai[2] = the knocked tip angle. The owner's client
    /// decides hits, bounces and knocks and sends the blade; every machine runs the same flight, timers and effects. No custom packets.
    /// </summary>
    public class FalconBladeThrownProjectile : ModProjectile
    {
        public const int Straight = 0;
        public const int Falling = 1;
        public const int Knocked = 2;
        public const int Stuck = 4;

        public override string Texture => "Terraria/Images/Item_" + ItemID.FalconBlade;

        int State => (int)Projectile.ai[0];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        // Per machine, never synced.
        int ticks;
        int fallTicks;
        int flightTicks;        // since the throw, the last bounce or the last knock
        int seenSerial;
        int spinSide = 1;
        bool landed;
        int stuckTicks;
        float spinTravel;
        SweepTrail trail;
        Vector2 trailCenter;    // where the last trail sample was laid from
        float trailRotation;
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
            if (State != Stuck)
                landed = false;
            if (ticks == 0)
            {
                spinSide = (Projectile.identity & 1) == 0 ? 1 : -1; // looks random, and every machine gets the same
                Projectile.rotation = velocity.ToRotation();
                if (!Main.dedServ)
                {
                    Main.instance.LoadItem(ItemID.FalconBlade);
                    trail = new SweepTrail(new FalconBladeThrownTrailStyle(), IsOwner);
                    trailCenter = Projectile.Center;
                    trailRotation = Projectile.rotation;
                }
                if (State != Stuck)
                    FalconBladeFx.Throw(Projectile.Center, velocity.SafeNormalize(Vector2.UnitX));
            }

            // Would the tip enter a block this tick? Every machine checks; the owner's answer is synced.
            if (State != Stuck)
            {
                Vector2 way = velocity.SafeNormalize(Vector2.UnitX);
                if (FindSurface(Projectile.Center, way, HalfLength + velocity.Length(), out Vector2 contact, out Vector2 normal))
                    Stick(contact, way, normal);
            }
            if (State == Stuck)
            {
                Stand();
                ticks++;
                return;
            }

            if (IsOwner && State != Falling)
                TryKnock();
            if ((int)Projectile.ai[1] != seenSerial)
            {
                seenSerial = (int)Projectile.ai[1];
                FlightChanged();
            }
            velocity = Projectile.velocity; // a knock changes it

            int straightTicks = State == Knocked ? FalconBladeTuning.KnockStraightTicks : FalconBladeTuning.StraightTicks;
            if (State != Falling && flightTicks >= straightTicks)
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
                Projectile.rotation = State == Knocked ? Projectile.ai[2] : velocity.ToRotation();

            LayTrail(Projectile.Center + Projectile.velocity); // where the blade is after this tick's move
            trail?.Tick();
            FalconBladeFx.Fly(Projectile.Center, Projectile.velocity);
            if (!Main.dedServ)
                Lighting.AddLight(Projectile.Center, FalconBladeTuning.SparkColor.ToVector3() * FalconBladeTuning.ThrownLight);

            if (!IsOwner)
                remoteHits.Update(Projectile, 0, npc => FalconBladeFx.Hit(ContactOn(npc), Projectile.Center - Projectile.velocity));

            if (Projectile.Center.Y > Main.maxTilesY * 16f - 200f)
                Projectile.Kill();
            ticks++;
            flightTicks++;
        }

        // ---- bounce and knock ----

        // Every machine, once after a bounce or a knock reaches it: the flight starts over.
        void FlightChanged()
        {
            flightTicks = 0;
            fallTicks = 0;
            spinTravel = 0f;
            if (State == Knocked)
            {
                Projectile.rotation = Projectile.ai[2];
                FalconBladeFx.Knock(Projectile.Center, Projectile.Center - Projectile.velocity);
            }
            else if (State == Straight)
                Projectile.rotation = Projectile.velocity.ToRotation();
            trailRotation = Projectile.rotation; // the trail must not sweep round the jump
        }

        // Owner only: a flying blade that is about to touch one of its owner's tumbling blades.
        void TryKnock()
        {
            HitLine(out Vector2 from, out Vector2 to);
            int size = FalconBladeTuning.KnockTargetSize;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (i == Projectile.whoAmI || !other.active || other.owner != Projectile.owner || other.type != Projectile.type)
                    continue;
                if (!(other.ModProjectile is FalconBladeThrownProjectile blade) || blade.State != Falling || blade.flightTicks < FalconBladeTuning.KnockReadyTicks)
                    continue;
                Rectangle box = new Rectangle((int)other.Center.X - size / 2, (int)other.Center.Y - size / 2, size, size);
                if (!SegmentHit.Sweep(box, from, to, from + Projectile.velocity, to + Projectile.velocity,
                    FalconBladeTuning.ThrownHitWidth, FalconBladeTuning.ThrownSweepSteps))
                    continue;
                Knock(other);
                return;
            }
        }

        // The hit blade is pushed along this blade's line with its tip on the nearest enemy; this blade flies straight at where it was.
        void Knock(Projectile other)
        {
            Vector2 line = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            NPC enemy = NearestEnemy(other.Center, FalconBladeTuning.KnockSeekTiles * 16f);
            float tip = enemy != null ? (enemy.Center - other.Center).ToRotation() : Main.rand.NextFloat(MathHelper.TwoPi);
            Vector2 push = enemy != null ? line : tip.ToRotationVector2(); // nobody near: off in a random direction
            Vector2 chase = (other.Center - Projectile.Center).SafeNormalize(line);

            Redirect(other, Knocked, push * FalconBladeTuning.KnockedSpeed, tip);
            Redirect(Projectile, Straight, chase * FalconBladeTuning.KnockFollowSpeed, 0f);
        }

        static NPC NearestEnemy(Vector2 from, float radius)
        {
            NPC nearest = null;
            float best = radius;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || !(npc.CanBeChasedBy() || npc.type == NPCID.TargetDummy))
                    continue;
                float distance = Vector2.Distance(from, npc.Center);
                if (distance < best)
                {
                    best = distance;
                    nearest = npc;
                }
            }
            return nearest;
        }

        // Owner only: a new flight for a blade. A knock also lets it hit every enemy again.
        static void Redirect(Projectile blade, int state, Vector2 velocity, float tip)
        {
            blade.velocity = velocity;
            blade.ai[0] = state;
            blade.ai[1] = ((int)blade.ai[1] + 1) % 256;
            blade.ai[2] = tip;
            if (state != Falling)
                Array.Clear(blade.localNPCImmunity, 0, blade.localNPCImmunity.Length);
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendData(MessageID.SyncProjectile, number: blade.whoAmI);
        }

        // ---- trail ----

        // Samples from the last pose to this one, on the blade portion. Straight: a pair across the blade, so the flight leaves the javelin's
        // streak. Tumbling: the pair turns to lie along the blade (eased in with the spin), so the trail sweeps round with it.
        void LayTrail(Vector2 center)
        {
            if (trail == null)
                return;
            float turn = MathHelper.WrapAngle(Projectile.rotation - trailRotation);
            float tumble = MathHelper.Clamp(fallTicks / (float)Math.Max(1, FalconBladeTuning.TumbleEaseTicks), 0f, 1f);
            int samples = Math.Max(1, FalconBladeTuning.ThrownTrailSamplesPerTick);
            for (int i = 1; i <= samples; i++)
            {
                float f = i / (float)samples;
                Vector2 way = (trailRotation + turn * f).ToRotationVector2();
                Vector2 middle = Vector2.Lerp(trailCenter, center, f) + way * (FalconBladeTuning.ThrownTrailAlong * FalconBladeTuning.ThrownScale);
                Vector2 flight = State == Knocked ? Projectile.velocity.SafeNormalize(way) : way; // a knocked blade does not fly tip first
                Vector2 across = new Vector2(-flight.Y, flight.X) * (spinSide * FalconBladeTuning.ThrownTrailWidth * 0.5f);
                Vector2 along = way * (FalconBladeTuning.ThrownTrailBladeLength * 0.5f);
                Vector2 half = Vector2.Lerp(across, along, tumble) * FalconBladeTuning.ThrownScale;
                trail.Add(middle + half, middle - half);
            }
            trailCenter = center;
            trailRotation = Projectile.rotation;
        }

        // ---- blocks ----

        // Platforms are not blocks: the blade flies through them.
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = true;
            return true;
        }

        // The side or the hilt hit a block the tip probe missed.
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Vector2 way = oldVelocity.SafeNormalize(Vector2.UnitY);
            if (!FindSurface(Projectile.Center, way, HalfLength + oldVelocity.Length() + 16f, out Vector2 contact, out Vector2 normal))
            {
                contact = Projectile.Center + way * 8f;
                normal = Projectile.velocity.X != oldVelocity.X ? new Vector2(-Math.Sign(oldVelocity.X), 0f) : new Vector2(0f, -Math.Sign(oldVelocity.Y));
            }
            Stick(contact, way, normal);
            return false;
        }

        // Center to tip, from the sprite (the fallback covers a server and the first frame).
        static float HalfLength
        {
            get
            {
                var asset = TextureAssets.Item[ItemID.FalconBlade];
                float length = !Main.dedServ && asset != null && asset.IsLoaded ? asset.Value.Size().Length() : FalconBladeTuning.BladeLengthFallback;
                return length * 0.5f * FalconBladeTuning.ThrownScale;
            }
        }

        static bool SolidAt(Vector2 point)
        {
            return Collision.SolidCollision(point - Vector2.One, 2, 2); // platforms do not count
        }

        // The first block from 'center' along 'way', and which face of it was entered.
        static bool FindSurface(Vector2 center, Vector2 way, float reach, out Vector2 contact, out Vector2 normal)
        {
            Vector2 previous = center;
            for (float d = 0f; d <= reach; d += 2f)
            {
                Vector2 point = center + way * d;
                if (SolidAt(point))
                {
                    bool sideways = (int)(previous.X / 16f) != (int)(point.X / 16f);
                    bool upright = (int)(previous.Y / 16f) != (int)(point.Y / 16f);
                    contact = point;
                    if (sideways && (!upright || Math.Abs(way.X) > Math.Abs(way.Y)))
                        normal = new Vector2(-Math.Sign(way.X), 0f);
                    else if (upright)
                        normal = new Vector2(0f, -Math.Sign(way.Y));
                    else
                        normal = -way;
                    return true;
                }
                previous = point;
            }
            contact = default;
            normal = default;
            return false;
        }

        // Tip SinkPx inside the block, along the way it flew (a grazing hit is tipped in a bit more).
        void Stick(Vector2 contact, Vector2 way, Vector2 normal)
        {
            Vector2 into = -normal;
            float depth = Vector2.Dot(way, into);
            float angle = MathHelper.ToRadians(FalconBladeTuning.MinStickAngleDeg);
            if (depth < (float)Math.Sin(angle))
            {
                Vector2 along = (way - into * depth).SafeNormalize(Vector2.Zero);
                way = (along * (float)Math.Cos(angle) + into * (float)Math.Sin(angle)).SafeNormalize(way);
            }
            Projectile.Center = contact + way * (FalconBladeTuning.SinkPx - HalfLength);
            Projectile.velocity = way;
            Projectile.rotation = way.ToRotation();
            Projectile.ai[0] = Stuck;
            LayTrail(Projectile.Center);
            Land(contact, normal);
            if (IsOwner)
                Projectile.netUpdate = true;
        }

        void Land(Vector2 contact, Vector2 normal)
        {
            landed = true;
            stuckTicks = 0;
            Projectile.tileCollide = false;
            FalconBladeFx.Stick(contact, normal);
        }

        public override bool ShouldUpdatePosition() => State != Stuck;

        // Rattle, rest, fade, gone. Every machine counts its own ticks.
        void Stand()
        {
            Vector2 way = Projectile.velocity.SafeNormalize(Vector2.UnitY);
            Projectile.rotation = way.ToRotation();
            Projectile.hide = true; // drawn behind tiles (DrawBehind)
            Vector2 contact = Projectile.Center + way * (HalfLength - FalconBladeTuning.SinkPx);
            if (!landed)
                Land(contact, -way); // the owner's packet arrived before this machine saw the hit

            int fadeStart = FalconBladeTuning.VibrateTicks + FalconBladeTuning.StuckHoldTicks;
            if (stuckTicks < FalconBladeTuning.VibrateTicks && stuckTicks % 5 == 2)
                FalconBladeFx.Rattle(contact, 1f - stuckTicks / (float)Math.Max(1, FalconBladeTuning.VibrateTicks));
            if (stuckTicks < fadeStart && !SolidAt(contact))
                stuckTicks = fadeStart; // the block was mined out from under it
            if (stuckTicks >= fadeStart)
                FalconBladeFx.Fade(Projectile.Center + way * Main.rand.NextFloat(-HalfLength, 0f));

            trail?.Tick();
            Projectile.timeLeft = 2;
            if (++stuckTicks >= fadeStart + FalconBladeTuning.FadeTicks)
                Projectile.Kill();
        }

        float Opacity => State != Stuck ? 1f : 1f - MathHelper.Clamp(
            (stuckTicks - FalconBladeTuning.VibrateTicks - FalconBladeTuning.StuckHoldTicks) / (float)Math.Max(1, FalconBladeTuning.FadeTicks), 0f, 1f);

        // ---- hits ----

        void HitLine(out Vector2 from, out Vector2 to)
        {
            Vector2 direction = Projectile.rotation.ToRotationVector2();
            Vector2 middle = Projectile.Center + direction * FalconBladeTuning.ThrownHitOffset;
            from = middle - direction * (FalconBladeTuning.ThrownHitLength * 0.5f);
            to = middle + direction * (FalconBladeTuning.ThrownHitLength * 0.5f);
        }

        public override bool? CanDamage()
        {
            return State == Stuck ? false : (bool?)null;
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
            if (State == Stuck)
                return;

            // Owner only (OnHitNPC): off the side it came in from, up a little, tumbling.
            Vector2 away = (Projectile.Center - Projectile.velocity * 2f - target.Center).SafeNormalize(-Vector2.UnitY);
            Vector2 bounce = away * FalconBladeTuning.BounceSpeed - Vector2.UnitY * FalconBladeTuning.BounceLift;
            bounce = bounce.RotatedByRandom(MathHelper.ToRadians(FalconBladeTuning.BounceSpreadDeg));
            Redirect(Projectile, Falling, bounce, 0f);
        }

        Vector2 ContactOn(NPC npc)
        {
            return Contact.EntryPoint(Projectile.Center - Projectile.velocity * 2f, Projectile.Center, npc.Hitbox);
        }

        public override void OnKill(int timeLeft)
        {
            if (timeLeft <= 5 && State != Stuck) // its time ran out in the air
                FalconBladeFx.Shatter(Projectile.Center, Projectile.velocity.SafeNormalize(Vector2.UnitY));
            DetachedTrails.Hand(trail);
            trail = null;
        }

        // ---- drawing ----

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (State == Stuck)
                behindNPCsAndTiles.Add(index);
        }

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
            float opacity = Opacity;

            if (State == Stuck && stuckTicks < FalconBladeTuning.VibrateTicks)
            {
                // The tip stays in the block, the rest shakes about it.
                float shaking = 1f - stuckTicks / (float)Math.Max(1, FalconBladeTuning.VibrateTicks);
                float wobble = MathHelper.ToRadians(FalconBladeTuning.VibrateDeg) * shaking * (float)Math.Sin(stuckTicks * FalconBladeTuning.VibrateSpeed);
                Vector2 way = Projectile.rotation.ToRotationVector2();
                Vector2 tip = position + way * HalfLength;
                position = tip - way.RotatedBy(wobble) * HalfLength;
                position += way.RotatedBy(MathHelper.PiOver2) * ((stuckTicks % 2 == 0 ? 1f : -1f) * FalconBladeTuning.VibrateJitterPx * shaking);
                rotation += wobble;
            }

            float flash = 1f - ticks / (float)Math.Max(1, FalconBladeTuning.ReleaseFlashTicks);
            if (flash > 0f)
                Main.EntitySpriteDraw(texture, position, null, new Color(255, 230, 160, 0) * flash, rotation, origin,
                    scale * (1f + FalconBladeTuning.ReleaseFlashGrow * (1f - flash)), effects, 0);

            Main.EntitySpriteDraw(texture, position, null, Color.Lerp(lightColor, Color.White, 0.35f) * opacity, rotation, origin, scale, effects, 0);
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