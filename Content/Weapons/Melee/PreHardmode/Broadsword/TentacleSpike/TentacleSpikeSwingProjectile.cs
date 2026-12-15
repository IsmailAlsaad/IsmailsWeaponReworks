using System;
using System.IO;
using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>
    /// One whole cycle of the Tentacle Spike: grow into the up swing, turn, down swing, shrinking to nothing as the hand stops, pause.
    /// The tentacle is a spine: every point further from the hand copies the angle the handle had a little earlier, so it drags.
    /// The same spine is used to draw, to hit and to lay the trails.
    /// MULTIPLAYER: the owner's client decides the click, the aim, the next cycle and the hits. ai[0] = aim, ai[1] = lost spikes (one bit
    /// each), ai[2] = the aim of the cycle before; the melee speed travels in SendExtraAI.
    /// Every machine runs the same pose functions; no custom packets.
    /// </summary>
    public class TentacleSpikeSwingProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.TentacleSpike;

        float Aim => Projectile.ai[0];
        float PreviousAim => Projectile.ai[2];
        // Nothing loses a spike yet: the spikes patch sets these bits, and the trail of a lost spike stops.
        bool HasSpike(int index) => ((int)Projectile.ai[1] & (1 << index)) == 0;
        int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        float speed = 1f;      // melee speed, captured at the spawn and synced

        // Per machine, never synced.
        int ticks;
        float time;
        float previousTime;
        float hitFrom;
        float hitTo;
        int swing = -1;        // -1 nothing can be hit, 0 the up swing, 1 the down swing
        int announced = -1;    // the last swing that started
        bool shrinkAnnounced;
        bool hitSoundPlayed;
        Vector2 ownerFrom;
        Vector2 ownerTo;
        Vector2[] spine = Array.Empty<Vector2>();    // as posed this tick (drawn)
        Vector2[] sample = Array.Empty<Vector2>();   // scratch for hits and trails
        SweepTrail[] trails = Array.Empty<SweepTrail>();   // one per spike
        readonly bool[] laying = new bool[3];              // whether each trail got a sample last
        readonly RemoteHitTracker remoteHits = new RemoteHitTracker();

        // ---- the timeline ----
        static int UpEnd => TentacleSpikeTuning.UpTicks;
        static int DownStart => UpEnd + TentacleSpikeTuning.TurnTicks;
        static int CycleEnd => DownStart + TentacleSpikeTuning.DownTicks;
        static int ShrinkStart => CycleEnd - TentacleSpikeTuning.ShrinkTicks;

        static float Part(float t, int from, int length) => MathHelper.Clamp((t - from) / Math.Max(1, length), 0f, 1f);
        static float Smooth(float x) => MathHelper.SmoothStep(0f, 1f, x);

        // Speeds up evenly until 'peak', then slows evenly to a full stop.
        static float Swing(float x, float peak)
        {
            peak = MathHelper.Clamp(peak, 0.05f, 0.95f);
            return x < peak ? x * x / peak : 1f - (1f - x) * (1f - x) / (1f - peak);
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10000;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // once per swing; cleared when a swing starts
            Projectile.ownerHitCheck = true;
        }

        // Owner only.
        public static void Spawn(Player player, IEntitySource source, int damage, float knockback)
        {
            Vector2 toMouse = Main.MouseWorld - player.MountedCenter;
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : (player.direction >= 0 ? 0f : MathHelper.Pi);
            if (player.gravDir == -1f)
                aim = -aim;
            // The cycle before, if this one chains from it, so the tilt eases over instead of snapping.
            float before = aim;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (other.active && other.owner == player.whoAmI && other.ModProjectile is TentacleSpikeSwingProjectile)
                    before = other.ai[0];
            }
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<TentacleSpikeSwingProjectile>(),
                damage, knockback, player.whoAmI, aim, 0f, before);
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player owner = Owner;
            speed = Math.Max(0.1f, owner.GetTotalAttackSpeed(DamageClass.Melee));
            ApplyPose(owner);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(speed);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            speed = reader.ReadSingle();
        }

        // ---- the pose functions ----

        // The arm and the handle's angle (degrees, facing right) at cycle time t.
        static void PoseAt(float t, out float arm, out float blade)
        {
            float topArm = TentacleSpikeTuning.TopArmDeg + TentacleSpikeTuning.TopDriftDeg;
            float topBlade = TentacleSpikeTuning.TopBladeDeg + TentacleSpikeTuning.TopDriftDeg;

            if (t < UpEnd)
            {
                float p = Swing(Part(t, 0, TentacleSpikeTuning.UpTicks), TentacleSpikeTuning.UpPeak);
                arm = MathHelper.Lerp(TentacleSpikeTuning.LowArmDeg, TentacleSpikeTuning.TopArmDeg, p);
                blade = MathHelper.Lerp(TentacleSpikeTuning.LowBladeDeg, TentacleSpikeTuning.TopBladeDeg, p);
            }
            else if (t < DownStart)
            {
                float p = Smooth(Part(t, UpEnd, TentacleSpikeTuning.TurnTicks));
                arm = MathHelper.Lerp(TentacleSpikeTuning.TopArmDeg, topArm, p);
                blade = MathHelper.Lerp(TentacleSpikeTuning.TopBladeDeg, topBlade, p);
            }
            else
            {
                float p = Swing(Part(t, DownStart, TentacleSpikeTuning.DownTicks), TentacleSpikeTuning.DownPeak);
                arm = MathHelper.Lerp(topArm, TentacleSpikeTuning.LowArmDeg, p);
                blade = MathHelper.Lerp(topBlade, TentacleSpikeTuning.LowBladeDeg, p);
            }
        }

        // 0 = not there, 1 = full size. Pops a little past 1 when it finishes growing; reaches 0 when the cycle ends.
        static float GrowAt(float t)
        {
            if (t < ShrinkStart)
            {
                float x = Part(t, 0, TentacleSpikeTuning.GrowTicks) - 1f;
                return Math.Max(0f, 1f + 2.4f * x * x * x + 1.4f * x * x);
            }
            return 1f - Smooth(Part(t, ShrinkStart, TentacleSpikeTuning.ShrinkTicks));
        }

        // The tip's flick past the end of a swing.
        static float Whip(float t, int swingEnd, float direction)
        {
            float u = (t - swingEnd) / Math.Max(1, TentacleSpikeTuning.WhipTicks);
            return u <= 0f || u >= 1f ? 0f : direction * TentacleSpikeTuning.WhipDeg * MathF.Sin(u * MathHelper.Pi);
        }

        // The angle of the tentacle at 'along' (0 = hand, 1 = tip) at cycle time t.
        static float AngleAt(float t, float along, float handle, float grow)
        {
            float past = Math.Max(0f, t - TentacleSpikeTuning.LagTicks * MathF.Pow(along, TentacleSpikeTuning.LagPower));
            PoseAt(past, out _, out float dragged);
            dragged += Whip(past, UpEnd, -1f) * along; // no flick after the down swing: it is shrinking there
            float max = TentacleSpikeTuning.MaxBendDeg;
            float bend = MathHelper.Clamp(dragged - handle, -max, max);
            return handle + bend + TentacleSpikeTuning.CurlDeg * along * Math.Max(0f, 1f - grow);
        }

        static float PitchOf(float aim)
        {
            float local = MathHelper.WrapAngle(Math.Cos(aim) >= 0.0 ? aim : MathHelper.Pi - aim);
            float max = MathHelper.ToRadians(TentacleSpikeTuning.AimTiltMaxDeg);
            return MathHelper.Clamp(local, -max, max);
        }

        float Pitch(float t) => MathHelper.Lerp(PitchOf(PreviousAim), PitchOf(Aim), Smooth(Part(t, 0, TentacleSpikeTuning.GrowTicks)));

        float WorldOf(float degrees, float t) => HeldSwordPose.ToWorld(Facing, MathHelper.ToRadians(degrees) + Pitch(t));

        static int Points => Math.Max(4, TentacleSpikeTuning.Segments) + 1;

        // Fills 'points' with the spine at cycle time t, with the owner shifted to where they were then.
        void BuildSpine(float t, Vector2 shift, ref Vector2[] points)
        {
            int count = Points;
            if (points.Length != count)
                points = new Vector2[count];

            PoseAt(t, out float arm, out float handle);
            float grow = GrowAt(t);
            float scale = Projectile.scale * grow;
            float step = TentacleSpikeMesh.SpineLength * scale / (count - 1);
            Vector2 first = HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(handle, t));
            points[0] = HeldSwordPose.HandWorld(Owner, WorldOf(arm, t)) + shift - first * (TentacleSpikeTuning.GripOffset * scale);
            for (int i = 1; i < count; i++)
            {
                float along = (i - 0.5f) / (count - 1);
                float angle = AngleAt(t, along, handle, grow);
                points[i] = points[i - 1] + HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(angle, t)) * step;
            }
        }

        static Vector2 PointOn(Vector2[] points, float along)
        {
            float x = MathHelper.Clamp(along, 0f, 1f) * (points.Length - 1);
            int i = Math.Min(points.Length - 2, (int)x);
            return Vector2.Lerp(points[i], points[i + 1], x - i);
        }

        void ApplyPose(Player owner)
        {
            float t = Math.Min(time, CycleEnd);
            PoseAt(t, out float arm, out _);
            float worldArm = WorldOf(arm, t);
            owner.ChangeDir(Facing);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Projectile.Center = HeldSwordPose.HandWorld(owner, worldArm);
            Projectile.spriteDirection = Facing;
            Projectile.scale = TentacleSpikeTuning.SwordScale * owner.GetAdjustedItemScale(owner.HeldItem);
            // Not the owner's heldProj on purpose: the mesh draws in the normal projectile pass, so the hand stays over the grip.
            owner.itemAnimation = 2;
            owner.itemTime = 2;
        }

        // ---- AI ----

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.noItems || owner.CCed || owner.HeldItem.type != ItemID.TentacleSpike)
            {
                Projectile.Kill();
                return;
            }
            if (time >= CycleEnd + TentacleSpikeTuning.PauseTicks)
            {
                // Held: the owner starts the next cycle in the same tick, so the arm never flashes back to the default pose.
                if (IsOwner && owner.controlUseItem && !owner.mouseInterface)
                {
                    Spawn(owner, Projectile.GetSource_FromThis(), owner.GetWeaponDamage(owner.HeldItem),
                        owner.GetWeaponKnockback(owner.HeldItem, owner.HeldItem.knockBack));
                }
                else
                {
                    owner.itemAnimation = 0;
                    owner.itemTime = 0;
                }
                Projectile.Kill();
                return;
            }

            if (ticks == 0)
            {
                ownerTo = owner.Center;
                previousTime = time;
                TentacleSpikeFx.PlayGrow(owner.Center);
            }
            ownerFrom = ownerTo;
            ownerTo = owner.Center;

            ApplyPose(owner);
            BuildSpine(time, Vector2.Zero, ref spine);
            hitFrom = previousTime;
            hitTo = time;

            // The tip keeps moving for LagTicks after the handle stops, so it can still hit for that long.
            float tail = TentacleSpikeTuning.LagTicks;
            swing = GrowAt(time) < TentacleSpikeTuning.MinHitSize ? -1
                : time >= DownStart ? 1
                : time < UpEnd + tail ? 0
                : -1;
            if (swing >= 0 && swing != announced)
            {
                announced = swing;
                hitSoundPlayed = false;
                Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
                TentacleSpikeFx.PlaySwing(owner.Center, swing == 1);
                StartTrails();
            }
            if (!shrinkAnnounced && time >= ShrinkStart)
            {
                shrinkAnnounced = true;
                TentacleSpikeFx.PlayShrink(spine[0]);
            }

            if (swing >= 0)
            {
                LayTrails();
                float along = Main.rand.NextFloat(0.4f, 1f);
                BuildSpine(Math.Max(0f, time - 1f), Vector2.Zero, ref sample);
                TentacleSpikeFx.Drip(PointOn(spine, along), PointOn(spine, along) - PointOn(sample, along));
                if (!IsOwner)
                    remoteHits.Update(Projectile, swing, HitEffects);
            }

            foreach (SweepTrail trail in trails)
                trail.Tick();
            previousTime = time;
            time += speed;
            ticks++;
        }

        // ---- trails ----

        static float SpikeAlong(int index) => index switch
        {
            0 => TentacleSpikeTuning.Spike1Along,
            1 => TentacleSpikeTuning.Spike2Along,
            _ => TentacleSpikeTuning.Spike3Along
        };

        // Where spike 'index' sits on the spine, and the tentacle's direction there.
        Vector2 SpikeSpot(Vector2[] points, int index, out Vector2 tangent)
        {
            float along = SpikeAlong(index);
            tangent = (PointOn(points, along + 0.05f) - PointOn(points, along - 0.05f)).SafeNormalize(Vector2.UnitX);
            float side = (index % 2 == 0 ? 1f : -1f) * Facing * Owner.gravDir;
            return PointOn(points, along) + new Vector2(-tangent.Y, tangent.X) * (side * TentacleSpikeTuning.SpikeSidePx * Projectile.scale);
        }

        // A fresh trail per spike for every swing; the old ones keep fading on their own.
        void StartTrails()
        {
            if (Main.dedServ)
                return;
            foreach (SweepTrail old in trails)
                DetachedTrails.Hand(old);
            trails = new SweepTrail[3];
            for (int i = 0; i < trails.Length; i++)
            {
                trails[i] = new SweepTrail(new TentacleSpikeTrailStyle(), IsOwner);
                laying[i] = false;
            }
        }

        void LayTrails()
        {
            if (Main.dedServ || trails.Length == 0)
                return;
            int samples = Math.Max(1, TentacleSpikeTuning.TrailSamplesPerTick);
            float begin = swing == 0 ? 0f : DownStart;

            // Where the spikes were at the end of the last tick, relative to the player as he is now.
            Span<Vector2> before = stackalloc Vector2[3];
            BuildSpine(previousTime, Vector2.Zero, ref sample);
            for (int i = 0; i < trails.Length; i++)
                before[i] = SpikeSpot(sample, i, out _);

            for (int k = 1; k <= samples; k++)
            {
                float fraction = k / (float)samples;
                float t = MathHelper.Lerp(previousTime, time, fraction);
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BuildSpine(t, Vector2.Zero, ref sample);
                for (int i = 0; i < trails.Length; i++)
                {
                    Vector2 spot = SpikeSpot(sample, i, out Vector2 tangent);
                    float velocity = Vector2.Distance(spot, before[i]) * samples; // pixels per game tick
                    Vector2 last = before[i];
                    before[i] = spot;

                    if (!HasSpike(i) || t < begin || GrowAt(t) < TentacleSpikeTuning.MinHitSize || velocity < TentacleSpikeTuning.TrailMinSpeed)
                    {
                        laying[i] = false; // what is already there fades on its own
                        continue;
                    }

                    float fast = MathHelper.Clamp((velocity - TentacleSpikeTuning.TrailMinSpeed)
                        / Math.Max(1f, TentacleSpikeTuning.TrailFullSpeed - TentacleSpikeTuning.TrailMinSpeed), 0f, 1f);
                    float half = TentacleSpikeTuning.TrailWidthPx * 0.5f * GrowAt(t) * MathHelper.Lerp(0.15f, 1f, Smooth(fast));

                    // Fast again after a slow stretch: a new trail, so nothing is drawn across the gap.
                    if (!laying[i])
                    {
                        if (!trails[i].IsEmpty)
                        {
                            DetachedTrails.Hand(trails[i]);
                            trails[i] = new SweepTrail(new TentacleSpikeTrailStyle(), IsOwner);
                        }
                        trails[i].Add(last + shift + tangent * half * 0.2f, last + shift - tangent * half * 0.2f);
                        laying[i] = true;
                    }
                    trails[i].Add(spot + shift + tangent * half, spot + shift - tangent * half);
                }
            }
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return swing >= 0 ? (bool?)null : false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (swing < 0)
                return false;
            int steps = Math.Max(1, TentacleSpikeTuning.SweepHitSteps);
            for (int s = 1; s <= steps; s++)
            {
                float fraction = s / (float)steps;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BuildSpine(MathHelper.Lerp(hitFrom, hitTo, fraction), shift, ref sample);
                for (int i = 0; i < sample.Length - 1; i++)
                {
                    if ((i + 1f) / (sample.Length - 1) < TentacleSpikeTuning.HitStart)
                        continue;
                    float point = 0f;
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), sample[i], sample[i + 1],
                        TentacleSpikeTuning.HitWidth * Projectile.scale, ref point))
                        return true;
                }
            }
            return false;
        }

        public override void CutTiles()
        {
            if (swing < 0 || spine.Length < 2)
                return;
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            for (int i = 0; i < spine.Length - 1; i++)
                Utils.PlotTileLine(spine[i], spine[i + 1], TentacleSpikeTuning.HitWidth, DelegateMethods.CutTiles);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X > Owner.Center.X ? 1 : -1;
            modifiers.SourceDamage *= TentacleSpikeTuning.SwingDamageMultiplier;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            HitEffects(target);
        }

        void HitEffects(NPC target)
        {
            if (Main.dedServ || spine.Length < 2)
                return;
            Vector2 contact = Contact.EntryPoint(spine[0], spine[spine.Length - 1], target.Hitbox);
            Vector2 away = (target.Center - Owner.MountedCenter).SafeNormalize(Vector2.UnitX * Facing);
            TentacleSpikeFx.Hit(contact, away, !hitSoundPlayed);
            hitSoundPlayed = true;
        }

        public override void OnKill(int timeLeft)
        {
            foreach (SweepTrail trail in trails)
                DetachedTrails.Hand(trail);
            trails = Array.Empty<SweepTrail>();
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            foreach (SweepTrail trail in trails)
                trail.Draw();

            float grow = GrowAt(previousTime);
            if (spine.Length >= 2 && grow > 0.02f)
                TentacleSpikeMesh.Draw(spine, spine.Length, Projectile.scale * grow, Facing * Owner.gravDir);

            if (TentacleSpikeTuning.ShowHitboxDebug)
                DrawDebug();
            return false;
        }

        // ShowHitboxDebug: the spine as posed this tick. Magenta = can hit, grey = can't.
        void DrawDebug()
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color color = swing >= 0 ? Color.Magenta : Color.Gray;
            for (int i = 0; i < spine.Length - 1; i++)
            {
                Vector2 along = spine[i + 1] - spine[i];
                Main.spriteBatch.Draw(pixel, spine[i] - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, along.ToRotation(),
                    new Vector2(0f, 0.5f), new Vector2(along.Length(), 2f), SpriteEffects.None, 0f);
            }
        }
    }
}