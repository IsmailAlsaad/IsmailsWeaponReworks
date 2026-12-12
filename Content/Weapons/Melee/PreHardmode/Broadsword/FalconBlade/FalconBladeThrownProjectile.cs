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
    /// The thrown copy of the blade. STRAIGHT: point first, no gravity, for StraightTicks. FALLING: gravity and a tumble, also after a bounce.
    /// STUCK: a block (not a platform) takes the tip, drawn behind tiles; it rattles, rests and fades away. While stuck velocity is the way the
    /// tip points. A blade bounces off an enemy once (after that it passes through) and collides with another blade once: each of the two is
    /// thrown away from the contact point, from where its center was. Only a block or LifeTicks ends a blade. Projectile.rotation is the
    /// world direction of the tip.
    /// MULTIPLAYER: ai[0] = state, ai[1] = a serial that changes with every bounce, ai[2] = which bounces are used up. The owner's client
    /// decides hits and bounces and sends the blades; every machine runs the same flight, timers and effects. No custom packets.
    /// </summary>
    public class FalconBladeThrownProjectile : ModProjectile
    {
        public const int Straight = 0;
        public const int Falling = 1;
        public const int Stuck = 4;

        // ai[2], a set of used-up bounces
        const int UsedEnemy = 1;
        const int UsedBlade = 2;
        const int PlaysClash = 4;   // one of the two colliding blades makes the noise

        public override string Texture => "Terraria/Images/Item_" + ItemID.FalconBlade;

        int State => (int)Projectile.ai[0];
        bool Used(int flag) => ((int)Projectile.ai[2] & flag) != 0;
        bool IsOwner => Projectile.owner == Main.myPlayer;

        // Per machine, never synced.
        int ticks;
        int fallTicks;
        int flightTicks;        // since the throw, the last bounce or the last knock
        int seenSerial;
        bool clashHeard;
        int spinSide = 1;
        bool landed;
        int stuckTicks;
        float spinTravel;
        SweepTrail trail;
        Vector2 trailCenter;    // where the last trail sample was laid from
        float trailRotation;
        bool enemyBounceHeard;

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

            if (IsOwner && State == Straight && !Used(UsedBlade))
                TryCollide();
            if ((int)Projectile.ai[1] != seenSerial)
            {
                seenSerial = (int)Projectile.ai[1];
                FlightChanged();
            }
            velocity = Projectile.velocity; // a knock changes it

            if (State != Falling && flightTicks >= FalconBladeTuning.StraightTicks)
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

            LayTrail(Projectile.Center + Projectile.velocity); // where the blade is after this tick's move
            trail?.Tick();
            FalconBladeFx.Fly(Projectile.Center, Projectile.velocity);
            if (!Main.dedServ)
                Lighting.AddLight(Projectile.Center, FalconBladeTuning.SparkColor.ToVector3() * FalconBladeTuning.ThrownLight);

            if (Projectile.Center.Y > Main.maxTilesY * 16f - 200f)
                Projectile.Kill();
            ticks++;
            flightTicks++;
        }

        // ---- bounce and knock ----

        // Every machine, once after a bounce reaches it: the tumble starts over.
        void FlightChanged()
        {
            flightTicks = 0;
            fallTicks = 0;
            spinTravel = 0f;
            trailRotation = Projectile.rotation;
            if (!IsOwner && Used(UsedEnemy) && !enemyBounceHeard)
                FalconBladeFx.Hit(Projectile.Center, Projectile.Center + Projectile.velocity);
            enemyBounceHeard = Used(UsedEnemy);
            if (!clashHeard && Used(PlaysClash))
            {
                clashHeard = true;
                FalconBladeFx.Knock(Projectile.Center, Projectile.Center - Projectile.velocity);
            }
        }

        // Owner only: a flying blade that is about to touch one of its owner's tumbling blades. Neither may have collided before.
        void TryCollide()
        {
            HitLine(out Vector2 from, out Vector2 to);
            int steps = Math.Max(1, FalconBladeTuning.ThrownSweepSteps);
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (i == Projectile.whoAmI || !other.active || other.owner != Projectile.owner || other.type != Projectile.type)
                    continue;
                if (!(other.ModProjectile is FalconBladeThrownProjectile blade) || blade.State != Falling || blade.Used(UsedBlade)
                    || blade.flightTicks < FalconBladeTuning.CollideReadyTicks)
                    continue;
                blade.HitLine(out Vector2 otherFrom, out Vector2 otherTo);
                for (int s = 0; s <= steps; s++)
                {
                    Vector2 move = Projectile.velocity * (s / (float)steps);
                    Vector2 otherMove = other.velocity * (s / (float)steps);
                    float gap = Closest(from + move, to + move, otherFrom + otherMove, otherTo + otherMove, out Vector2 contact);
                    if (gap > FalconBladeTuning.CollideDistance)
                        continue;
                    Collide(other, contact, Projectile.Center + move, other.Center + otherMove);
                    return;
                }
            }
        }

        // The gap between two segments, and the point halfway between their closest points (where they cross, if they do).
        static float Closest(Vector2 a, Vector2 b, Vector2 c, Vector2 d, out Vector2 contact)
        {
            Vector2 ab = b - a;
            Vector2 cd = d - c;
            float cross = ab.X * cd.Y - ab.Y * cd.X;
            if (Math.Abs(cross) > 0.001f)
            {
                Vector2 ac = c - a;
                float t = (ac.X * cd.Y - ac.Y * cd.X) / cross;
                float u = (ac.X * ab.Y - ac.Y * ab.X) / cross;
                if (t >= 0f && t <= 1f && u >= 0f && u <= 1f)
                {
                    contact = a + ab * t;
                    return 0f;
                }
            }

            float best = float.MaxValue;
            Vector2 middle = a;
            void Try(Vector2 point, Vector2 onOther)
            {
                float distance = Vector2.Distance(point, onOther);
                if (distance < best)
                {
                    best = distance;
                    middle = (point + onOther) * 0.5f;
                }
            }
            Try(a, SegmentHit.ClosestPoint(c, d, a));
            Try(b, SegmentHit.ClosestPoint(c, d, b));
            Try(c, SegmentHit.ClosestPoint(a, b, c));
            Try(d, SegmentHit.ClosestPoint(a, b, d));
            contact = middle;
            return best;
        }

        // Each blade leaves along the line from the contact point to its own center.
        void Collide(Projectile other, Vector2 contact, Vector2 center, Vector2 otherCenter)
        {
            Vector2 fallback = (center - otherCenter).SafeNormalize(-Projectile.velocity.SafeNormalize(Vector2.UnitX));
            Vector2 away = (center - contact).SafeNormalize(fallback);
            Vector2 otherAway = (otherCenter - contact).SafeNormalize(-fallback);

            Redirect(other, otherAway * FalconBladeTuning.CollideSpeed, UsedBlade | PlaysClash);
            Redirect(Projectile, away * FalconBladeTuning.CollideSpeed, UsedBlade);
        }

        // Owner only: send a blade tumbling and mark what it has used up. A collision also lets it hit every enemy again.
        static void Redirect(Projectile blade, Vector2 velocity, int used)
        {
            blade.velocity = velocity;
            blade.ai[0] = Falling;
            blade.ai[1] = ((int)blade.ai[1] + 1) % 256;
            int before = (int)blade.ai[2];
            if ((used & UsedBlade) != 0)
                before &= ~UsedEnemy; // a blade collision gives the enemy bounce back
            blade.ai[2] = before | used;
            if ((used & UsedBlade) != 0)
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
                Vector2 across = new Vector2(-way.Y, way.X) * (spinSide * FalconBladeTuning.ThrownTrailWidth * 0.5f);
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

        // After its enemy bounce a blade touches no other enemy, until a blade collision arms it again. Asked per enemy.
        public override bool? CanHitNPC(NPC target)
        {
            return Used(UsedEnemy) ? false : (bool?)null;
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
            if (State == Stuck || Used(UsedEnemy))
                return; // the one bounce is spent: it passes through

            // Owner only (OnHitNPC): off the side it came in from, up a little, tumbling.
            Vector2 away = (Projectile.Center - Projectile.velocity * 2f - target.Center).SafeNormalize(-Vector2.UnitY);
            Vector2 bounce = away * FalconBladeTuning.BounceSpeed - Vector2.UnitY * FalconBladeTuning.BounceLift;
            bounce = bounce.RotatedByRandom(MathHelper.ToRadians(FalconBladeTuning.BounceSpreadDeg));
            Redirect(Projectile, bounce, UsedEnemy);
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