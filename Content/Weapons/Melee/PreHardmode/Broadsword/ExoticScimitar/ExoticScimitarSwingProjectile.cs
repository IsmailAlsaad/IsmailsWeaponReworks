using System;
using System.Collections.Generic;
using System.IO;
using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ExoticScimitar
{
    /// <summary>
    /// One half of the Exotic Scimitar's combo.
    /// UP: the hand rises to the face (arc), the blade spins about the hand, the hand finishes above the head.
    /// DOWN: a small pull back, the hand drops to face height (arc), the blade spins, the hand finishes tucked.
    /// At the top of the up swing the button is read: held = the down swing starts, released = the hand eases back to tucked.
    /// MULTIPLAYER: the owner's client decides the click, the aim, the continuation and the hits. ai[0] = half, ai[1] = 1 once released,
    /// ai[2] = aim; the melee speed travels in SendExtraAI. Every machine runs the same pose functions; no custom packets.
    /// </summary>
    public class ExoticScimitarSwingProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.DyeTradersScimitar;

        bool Down => Projectile.ai[0] != 0f;
        bool Released => Projectile.ai[1] != 0f;
        float Aim => Projectile.ai[2];
        int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        float speed = 1f;      // melee speed, captured at the spawn and synced
        // From the synced speed, so every machine gets the same numbers.
        int Turns => Math.Clamp((int)MathF.Round(ExoticScimitarTuning.SpinTurns * speed, MidpointRounding.AwayFromZero),
            ExoticScimitarTuning.MinSpinTurns, Math.Max(ExoticScimitarTuning.MinSpinTurns, ExoticScimitarTuning.MaxSpinTurns));
        float Rate => ExoticScimitarTuning.SpeedScalesTiming ? speed : 1f;
        bool hitSoundPlayed;   // cleared on every new turn
        int spinClock;         // ticks since this spin started
        // Ticks between two hits on one enemy: the time of one turn / SpinHitsPerTurn.
        int HitCooldown => Math.Max(1, (int)MathF.Round(ExoticScimitarTuning.SpinTicks / Rate / Turns
            / Math.Max(0.05f, ExoticScimitarTuning.SpinHitsPerTurn), MidpointRounding.AwayFromZero));

        // Per machine, never synced.
        int ticks;
        float time;            // swing time, advances by 'speed' a tick
        float previousTime;
        float hitFrom;         // the stretch of swing time the current tick covered (the hit test samples it)
        float hitTo;
        float returnTime;
        int segment = -1;      // -1 no damage, 0 the arcs, 1.. the turns of the spin
        int announced = -1;
        float armDeg;
        float bladeDeg;
        float pitchWeight;
        Vector2 tip;
        Vector2 ownerFrom;
        Vector2 ownerTo;
        SweepTrail trail;
        FlareParticleSet flares;
        readonly HashSet<int> arcHits = new HashSet<int>();
        readonly RemoteHitTracker remoteHits = new RemoteHitTracker();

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
            Projectile.localNPCHitCooldown = -1; // set from the turn time every tick (AI)
            Projectile.ownerHitCheck = true;
        }

        // Owner only.
        public static void Spawn(Player player, IEntitySource source, bool down, int damage, float knockback)
        {
            Vector2 toMouse = Main.MouseWorld - player.MountedCenter;
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : (player.direction >= 0 ? 0f : MathHelper.Pi);
            if (player.gravDir == -1f)
                aim = -aim;
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<ExoticScimitarSwingProjectile>(),
                damage, knockback, player.whoAmI, down ? 1f : 0f, 0f, aim);
        }

        // Runs inside NewProjectile (owner only), before the spawn packet: the speed travels with it, and the arm is posed at once so
        // one half replaces the other with no empty frame.
        public override void OnSpawn(IEntitySource source)
        {
            Player owner = Owner;
            speed = Math.Max(0.1f, owner.GetTotalAttackSpeed(DamageClass.Melee));
            Projectile.scale = ExoticScimitarTuning.SwordScale * owner.GetAdjustedItemScale(owner.HeldItem);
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

        static int StartTicks(bool down) => down ? ExoticScimitarTuning.CockTicks + ExoticScimitarTuning.DropTicks : ExoticScimitarTuning.RiseTicks;
        static int EndTicks(bool down) => StartTicks(down) + ExoticScimitarTuning.SpinTicks + (down ? ExoticScimitarTuning.FinishDownTicks : ExoticScimitarTuning.FinishUpTicks);

        static float Smooth(float t) => MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp(t, 0f, 1f));
        static float Part(float t, int length) => MathHelper.Clamp(t / Math.Max(1, length), 0f, 1f);

        static float SpinProgress(float t)
        {
            float x = MathHelper.Clamp(t, 0f, 1f);
            return MathHelper.Lerp(x, Smooth(x), ExoticScimitarTuning.SpinEase);
        }

        // Arm and blade angle (degrees, facing right) and how much the aim tilts the pose (0 tucked or overhead, 1 at the face).
        void PoseAt(float t, out float arm, out float blade, out float weight)
        {
            float turns = 360f * Turns;
            int start = StartTicks(Down);
            float spinPart = Part(t - start, ExoticScimitarTuning.SpinTicks);
            float finishPart = Smooth(Part(t - start - ExoticScimitarTuning.SpinTicks, Down ? ExoticScimitarTuning.FinishDownTicks : ExoticScimitarTuning.FinishUpTicks));

            if (!Down)
            {
                if (t < start)
                {
                    float p = Smooth(Part(t, start));
                    arm = MathHelper.Lerp(ExoticScimitarTuning.ReadyArmDeg, ExoticScimitarTuning.FaceArmDeg, p);
                    blade = MathHelper.Lerp(ExoticScimitarTuning.ReadyBladeDeg, ExoticScimitarTuning.FaceArmDeg, p);
                    weight = p;
                }
                else if (finishPart <= 0f)
                {
                    arm = MathHelper.Lerp(ExoticScimitarTuning.FaceArmDeg, ExoticScimitarTuning.FaceArmEndDeg, Smooth(spinPart));
                    blade = ExoticScimitarTuning.FaceArmDeg - turns * SpinProgress(spinPart);
                    weight = 1f;
                }
                else
                {
                    arm = MathHelper.Lerp(ExoticScimitarTuning.FaceArmEndDeg, ExoticScimitarTuning.TopArmDeg, finishPart);
                    blade = MathHelper.Lerp(ExoticScimitarTuning.FaceArmDeg, ExoticScimitarTuning.TopBladeDeg, finishPart) - turns;
                    weight = 1f - finishPart;
                }
                return;
            }

            if (t < ExoticScimitarTuning.CockTicks)
            {
                float p = Smooth(Part(t, ExoticScimitarTuning.CockTicks));
                arm = MathHelper.Lerp(ExoticScimitarTuning.TopArmDeg, ExoticScimitarTuning.CockArmDeg, p);
                blade = MathHelper.Lerp(ExoticScimitarTuning.TopBladeDeg, ExoticScimitarTuning.CockBladeDeg, p);
                weight = 0f;
            }
            else if (t < start)
            {
                float p = Smooth(Part(t - ExoticScimitarTuning.CockTicks, ExoticScimitarTuning.DropTicks));
                arm = MathHelper.Lerp(ExoticScimitarTuning.CockArmDeg, ExoticScimitarTuning.DropArmDeg, p);
                blade = MathHelper.Lerp(ExoticScimitarTuning.CockBladeDeg, ExoticScimitarTuning.DropBladeDeg, p);
                weight = p;
            }
            else if (finishPart <= 0f)
            {
                arm = MathHelper.Lerp(ExoticScimitarTuning.DropArmDeg, ExoticScimitarTuning.DropArmEndDeg, Smooth(spinPart));
                blade = ExoticScimitarTuning.DropBladeDeg + turns * SpinProgress(spinPart);
                weight = 1f;
            }
            else
            {
                arm = MathHelper.Lerp(ExoticScimitarTuning.DropArmEndDeg, ExoticScimitarTuning.ReadyArmDeg, finishPart);
                blade = MathHelper.Lerp(ExoticScimitarTuning.DropBladeDeg, ExoticScimitarTuning.ReadyBladeDeg, finishPart) + turns;
                weight = 1f - finishPart;
            }
        }

        // Released at the top: the hand and the blade both come down in front of the player to tucked.
        void ReturnPose(float t, out float arm, out float blade, out float weight)
        {
            float p = Smooth(Part(t, ExoticScimitarTuning.ReturnTicks));
            arm = MathHelper.Lerp(ExoticScimitarTuning.TopArmDeg, ExoticScimitarTuning.ReadyArmDeg, p);
            blade = MathHelper.Lerp(ExoticScimitarTuning.TopBladeDeg, ExoticScimitarTuning.ReadyBladeDeg, p);
            weight = 0f;
        }

        int SegmentAt(float t)
        {
            int start = StartTicks(Down);
            if (t < (Down ? ExoticScimitarTuning.CockTicks : start * 0.35f))
                return -1;
            if (t < start)
                return 0;
            float spin = (t - start) / Math.Max(1, ExoticScimitarTuning.SpinTicks);
            if (spin < 1f)
                return 1 + Math.Min(Turns - 1, (int)(SpinProgress(spin) * Turns));
            float finish = (t - start - ExoticScimitarTuning.SpinTicks) / Math.Max(1, Down ? ExoticScimitarTuning.FinishDownTicks : ExoticScimitarTuning.FinishUpTicks);
            return finish < 0.75f ? 0 : -1;
        }

        float Pitch()
        {
            float local = MathHelper.WrapAngle(Facing == 1 ? Aim : MathHelper.Pi - Aim);
            float max = MathHelper.ToRadians(ExoticScimitarTuning.AimTiltMaxDeg);
            return MathHelper.Clamp(local, -max, max);
        }

        // World angles (in the player's own frame) from a pose.
        float WorldOf(float degrees, float weight) => HeldSwordPose.ToWorld(Facing, MathHelper.ToRadians(degrees) + Pitch() * weight);

        float BladeLength
        {
            get
            {
                if (Main.dedServ)
                    return 50f * Projectile.scale;
                Main.instance.LoadItem(ItemID.DyeTradersScimitar);
                Texture2D texture = TextureAssets.Item[ItemID.DyeTradersScimitar].Value;
                return new Vector2(texture.Width, texture.Height).Length() * ExoticScimitarTuning.BladeLengthScale * Projectile.scale;
            }
        }

        // The hilt and tip of the blade at swing time t, with the owner 'shift'ed to where they were then.
        void BladeAt(float t, Vector2 shift, out Vector2 from, out Vector2 to, out Vector2 direction, out float length)
        {
            PoseAt(t, out float arm, out float blade, out float weight);
            direction = HeldSwordPose.BladeDirectionWorld(Owner, WorldOf(blade, weight));
            length = BladeLength;
            from = HeldSwordPose.HandWorld(Owner, WorldOf(arm, weight)) + shift - direction * (ExoticScimitarTuning.GripOffset * Projectile.scale);
            to = from + direction * length;
        }

        void ApplyPose(Player owner)
        {
            if (Released)
                ReturnPose(returnTime, out armDeg, out bladeDeg, out pitchWeight);
            else
                PoseAt(Math.Min(time, EndTicks(Down)), out armDeg, out bladeDeg, out pitchWeight);

            float worldArm = WorldOf(armDeg, pitchWeight);
            float worldBlade = WorldOf(bladeDeg, pitchWeight);
            owner.ChangeDir(Facing);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Projectile.Center = HeldSwordPose.HandWorld(owner, worldArm);
            Projectile.rotation = owner.gravDir == -1f ? -worldBlade : worldBlade;
            Projectile.spriteDirection = Facing;
            tip = Projectile.Center + Projectile.rotation.ToRotationVector2() * BladeLength;
            owner.heldProj = Projectile.whoAmI;
            owner.itemAnimation = 2;
            owner.itemTime = 2;
        }

        // The pose as the idle sword wants it: facing-local arm and blade tilt.
        public void IdlePose(out float arm, out float tilt)
        {
            arm = MathHelper.WrapAngle(MathHelper.ToRadians(armDeg) + Pitch() * pitchWeight);
            tilt = MathHelper.WrapAngle(MathHelper.ToRadians(bladeDeg - armDeg));
        }

        // ---- AI ----

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.noItems || owner.CCed || owner.HeldItem.type != ItemID.DyeTradersScimitar)
            {
                Projectile.Kill();
                return;
            }
            if (!IsOwner && Superseded())
            {
                Projectile.Kill();
                return;
            }

            Projectile.scale = ExoticScimitarTuning.SwordScale * owner.GetAdjustedItemScale(owner.HeldItem);
            int end = EndTicks(Down);

            if (!Released && time >= end)
            {
                if (IsOwner)
                {
                    bool held = owner.controlUseItem && !owner.mouseInterface;
                    if (held)
                    {
                        // Up flows into down, down flows into the next up.
                        Spawn(owner, Projectile.GetSource_FromThis(), !Down, owner.GetWeaponDamage(owner.HeldItem),
                            owner.GetWeaponKnockback(owner.HeldItem, owner.HeldItem.knockBack));
                        Projectile.Kill();
                        return;
                    }
                    if (Down)
                    {
                        Finish(owner);
                        return;
                    }
                    Projectile.ai[1] = 1f;
                    Projectile.netUpdate = true;
                }
                else if (time >= end + (Down ? ExoticScimitarTuning.RemoteLingerTicks : 60))
                {
                    Projectile.Kill();
                    return;
                }
            }

            if (Released && returnTime >= ExoticScimitarTuning.ReturnTicks)
            {
                Finish(owner);
                return;
            }

            if (ticks == 0)
            {
                ownerTo = owner.Center;
                previousTime = time;
            }
            ownerFrom = ownerTo;
            ownerTo = owner.Center;

            ApplyPose(owner);
            hitFrom = previousTime;
            hitTo = Math.Min(time, end);
            segment = Released || time >= end ? -1 : SegmentAt(time);
            Projectile.localNPCHitCooldown = HitCooldown;
            if (segment > 0)
                spinClock++;
            if (segment != announced)
            {
                // Turns don't reset the timer; only going between an arc and the spin starts it fresh.
                if (segment <= 0 || announced <= 0)
                {
                    Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
                    spinClock = 0;
                }
                hitSoundPlayed = false;
                if (segment > 0)
                    ExoticScimitarFx.PlayTurn(tip, segment - 1);
                else if (segment == 0 && announced == -1)
                    ExoticScimitarFx.PlayArc(tip, Down);
                announced = segment;
            }

            if (segment >= 0)
            {
                LayTrail();
                ExoticScimitarFx.Sparkle(tip,owner.Center, (Projectile.rotation + Facing * (Down ? MathHelper.PiOver2 : -MathHelper.PiOver2)).ToRotationVector2() * 14f);
                Lighting.AddLight(tip, Color.White.ToVector3() * ExoticScimitarTuning.Light);
                if (!IsOwner)
                    remoteHits.Update(Projectile, segment == 0 ? 0 : 1 + spinClock / HitCooldown, npc =>
                    {
                        if (segment != 0 || arcHits.Add(npc.whoAmI))
                            HitEffects(npc);
                    });
            }

            trail?.Tick();
            flares?.Tick();
            previousTime = time;
            if (Released)
                returnTime += Rate;
            else
                time += Rate;
            ticks++;
        }

        void Finish(Player owner)
        {
            owner.itemAnimation = 0;
            owner.itemTime = 0;
            Projectile.Kill();
        }

        // Other machines: a newer half of the same owner has arrived, so this one goes at once.
        bool Superseded()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (other.active && other.whoAmI != Projectile.whoAmI && other.owner == Projectile.owner
                    && other.ModProjectile is ExoticScimitarSwingProjectile swing && swing.ticks < ticks)
                    return true;
            }
            return false;
        }

        void LayTrail()
        {
            if (Main.dedServ)
                return;
            trail ??= new SweepTrail(new ExoticScimitarTrailStyle(), IsOwner);
            int samples = Math.Max(1, ExoticScimitarTuning.TrailSamplesPerTick);
            float begin = Down ? ExoticScimitarTuning.CockTicks : StartTicks(false) * 0.35f;
            for (int k = 1; k <= samples; k++)
            {
                float fraction = k / (float)samples;
                float t = MathHelper.Lerp(previousTime, time, fraction);
                if (SegmentAt(t) < 0)
                    continue;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                BladeAt(t, shift, out Vector2 from, out _, out Vector2 direction, out float length);
                float inner = PixelFan.Expand((t - begin) / Math.Max(1, ExoticScimitarTuning.TrailExpandTicks), 1f,
                    ExoticScimitarTuning.TrailInner, ExoticScimitarTuning.TrailOuter);
                trail.AddBlade(from, direction, length, ExoticScimitarTuning.TrailOuter, inner);
            }
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return segment >= 0 ? (bool?)null : false;
        }

        // The two arcs of a half hit an enemy once between them; every turn of the spin can hit it again.
        public override bool? CanHitNPC(NPC target)
        {
            return segment == 0 && arcHits.Contains(target.whoAmI) ? false : (bool?)null;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (segment < 0)
                return false;
            int steps = Math.Max(1, ExoticScimitarTuning.SweepHitSteps);
            for (int i = 1; i <= steps; i++)
            {
                float fraction = i / (float)steps;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                HitLineAt(MathHelper.Lerp(hitFrom, hitTo, fraction), shift, out Vector2 from, out Vector2 to);
                float point = 0f;
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), from, to, ExoticScimitarTuning.HitWidth * Projectile.scale, ref point))
                    return true;
            }
            return false;
        }

        // The line the hit test uses at swing time t (also what the debug overlay draws).
        void HitLineAt(float t, Vector2 shift, out Vector2 start, out Vector2 end)
        {
            BladeAt(t, shift, out Vector2 from, out _, out Vector2 direction, out float length);
            start = from + direction * (length * ExoticScimitarTuning.HitStart);
            end = from + direction * (length * ExoticScimitarTuning.HitEnd);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X > Owner.Center.X ? 1 : -1;
            if (segment > 0)
            {
                modifiers.SourceDamage *= ExoticScimitarTuning.SpinDamageMultiplier;
                modifiers.Knockback *= ExoticScimitarTuning.SpinKnockbackMultiplier;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (segment == 0)
                arcHits.Add(target.whoAmI);
            HitEffects(target);
        }

        // The ore broadswords' hit, in white: flare, metal sparks, metal sound, a slight shake.
        void HitEffects(NPC target)
        {
            if (Main.dedServ)
                return;
            Vector2 contact = Contact.EntryPoint(Projectile.Center, tip, target.Hitbox);
            flares ??= new FlareParticleSet(new OreSwordFlareStyle());
            flares.Add(contact, Color.White);
            MetalSparks.Burst(contact, Owner.MountedCenter, Color.White);
            if (!hitSoundPlayed)
            {
                hitSoundPlayed = true;
                OreSwordFx.PlayHit(contact, ExoticScimitarTuning.HitSoundVolume, OreSwordTuning.HitSoundPitch, OreSwordTuning.HitSoundPitchVariance);
            }
            CameraShake.Punch(contact, OreSwordTuning.HitShake * 0.6f, 8);
        }

        public override void OnKill(int timeLeft)
        {
            DetachedTrails.Hand(trail);
            DetachedFlares.Hand(flares);
            trail = null;
            flares = null;
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            trail?.Draw();

            Main.instance.LoadItem(ItemID.DyeTradersScimitar);
            Texture2D texture = TextureAssets.Item[ItemID.DyeTradersScimitar].Value;
            HeldSwordPose.Sprite(texture, Projectile.spriteDirection, out Vector2 origin, out float offset, out SpriteEffects effects);
            float scale = Projectile.scale;
            Vector2 position = Projectile.Center - Main.screenPosition + HeldSwordPose.GripShift(Projectile.rotation, ExoticScimitarTuning.GripOffset, scale);

            if (segment > 0)
            {
                for (int i = ExoticScimitarTuning.SpinGhosts; i >= 1; i--)
                {
                    PoseAt(Math.Max(0f, previousTime - i * ExoticScimitarTuning.SpinGhostSpacing), out _, out float blade, out float weight);
                    float world = WorldOf(blade, weight);
                    if (Owner.gravDir == -1f)
                        world = -world;
                    Color ghost = Color.White * (ExoticScimitarTuning.SpinGhostOpacity / i);
                    Main.EntitySpriteDraw(texture, position, null, ghost, world + offset, origin, scale, effects, 0);
                }
            }

            Main.EntitySpriteDraw(texture, position, null, lightColor, Projectile.rotation + offset, origin, scale, effects, 0);
            flares?.Draw();
            if (ExoticScimitarTuning.ShowHitboxDebug)
                DrawDebug();
            return false;
        }

        // ExoticScimitarTuning.ShowHitboxDebug: every line tested this tick with its two edges. White = arcs, one color per turn,
        // grey = can't hit (the current blade only).
        void DrawDebug()
        {
            float width = ExoticScimitarTuning.HitWidth * Projectile.scale;
            if (segment < 0)
            {
                float length = BladeLength;
                Vector2 direction = Projectile.rotation.ToRotationVector2();
                DrawHitLine(Projectile.Center + direction * (length * ExoticScimitarTuning.HitStart),
                    Projectile.Center + direction * (length * ExoticScimitarTuning.HitEnd), width, Color.Gray);
                return;
            }

            Color color = segment switch
            {
                0 => Color.White,
                1 => Color.Magenta,
                2 => Color.Cyan,
                3 => Color.Yellow,
                4 => Color.Lime,
                _ => Color.Orange
            };
            int steps = Math.Max(1, ExoticScimitarTuning.SweepHitSteps);
            for (int i = 1; i <= steps; i++)
            {
                float fraction = i / (float)steps;
                Vector2 shift = Vector2.Lerp(ownerFrom, ownerTo, fraction) - Owner.Center;
                HitLineAt(MathHelper.Lerp(hitFrom, hitTo, fraction), shift, out Vector2 from, out Vector2 to);
                DrawHitLine(from, to, width, color * (0.25f + 0.75f * fraction));
            }

            string label = segment == 0 ? "arc" : "turn " + segment + "/" + Turns;
            Vector2 above = Owner.Top - Main.screenPosition + new Vector2(-24f, -34f);
            Utils.DrawBorderString(Main.spriteBatch, label, above, color);
        }

        static void DrawHitLine(Vector2 from, Vector2 to, float width, Color color)
        {
            Vector2 along = to - from;
            Vector2 side = along.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * (width * 0.5f);
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle source = new Rectangle(0, 0, 1, 1);
            float rotation = along.ToRotation();
            Vector2 origin = new Vector2(0f, 0.5f);
            Main.spriteBatch.Draw(pixel, from - Main.screenPosition, source, color, rotation, origin, new Vector2(along.Length(), 2f), SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(pixel, from + side - Main.screenPosition, source, color * 0.5f, rotation, origin, new Vector2(along.Length(), 1f), SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(pixel, from - side - Main.screenPosition, source, color * 0.5f, rotation, origin, new Vector2(along.Length(), 1f), SpriteEffects.None, 0f);
        }
    }
}