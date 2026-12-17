using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Tune = IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors.StylishScissorsTuning;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// The held Stylish Scissors, one snip (left click): WINDUP (pull back, the blades come out OPEN), THRUST (lunge along the aim, still
    /// open), HOLD (hangs open), SNIP (the two halves slam shut: the only part that damages, every enemy inside the open blades once, see
    /// WedgeHit), RECOVER (retract). Holding the button chains snips (the next one is spawned while this one is still drawn, so the scissors
    /// never vanish). No Bleeding: the left click only cuts.
    /// MULTIPLAYER: the owner's client decides the click and the aim and passes what the other machines need in the spawn packet: ai[2] = the
    /// aim angle (the player's own frame; the owner rewrites it while the cursor moves until the snip, and once more when the aim locks),
    /// ai[0] = the combo index (always 0 in this patch), the timeline speed (melee attack speed) in the spawn velocity's X. There is no catch
    /// decision, so no machine ever waits on the owner: the pose, the open blades, the sounds, dust and trails are pure functions of the
    /// timeline on every machine. Hits are detected by the owner's client like any projectile. No custom packets.
    /// </summary>
    public class StylishScissorsSnipProjectile : ModProjectile
    {
        // The vanilla item sprite (id 3352) is the fallback projectile sprite until the two art files exist.
        public override string Texture => "Terraria/Images/Item_3352";

        static Asset<Texture2D> upperArt;
        static Asset<Texture2D> lowerArt;

        float Aim => Projectile.ai[2];
        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;
        int Facing => facing != 0 ? facing : (Math.Cos(Projectile.ai[2]) >= 0.0 ? 1 : -1);

        // Per-machine state: counters and visuals, never synced.
        int ticks;               // ticks this machine has run this projectile
        float timer;             // ticks along the timeline
        float prevTimer = -1f;   // the timeline value of the previous tick
        float speedScale = 1f;   // timeline ticks per real tick (melee attack speed), read from the spawn velocity on the first tick
        float startAim;          // the aim the snip is posed along (the player's own frame)
        bool lockSent;           // owner: the final aim has been written into ai[2]
        int facing;
        float flash;             // 1 right after a snip, fades to 0
        float openAmount;        // 0..1: how far the blades are open on this tick
        Vector2 bladeDir;        // world direction of the aim
        Vector2 handPos;         // where the scissors are held (the hand plus the lunge)
        Vector2 pivot;           // the screw
        float bladeLength;       // screw to the tips, in pixels (scaled)
        Vector2 lastOwnerCenter;
        bool finished;           // the timeline is over: the scissors stay drawn in the hand until the next snip takes over (see AI)
        int finishedTicks;
        PixelTrail tipA;
        PixelTrail tipB;
        Vector2 lastTipA;
        Vector2 lastTipB;
        bool hasTips;

        public bool Finished => finished;

        // ---- timeline ----

        static int ThrustStart => Tune.WindupTicks;
        static int HoldStart => ThrustStart + Tune.ThrustTicks;
        static int SnipStart => HoldStart + Tune.HoldTicks;
        static int SnipEnd => SnipStart + Tune.SnipTicks;
        static int TotalTicks => SnipEnd + Tune.RecoverTicks;

        bool Crossed(float at)
        {
            return prevTimer < at && timer >= at;
        }

        bool Damaging => timer >= SnipStart && timer < SnipEnd;

        float HitLength => bladeLength * Tune.HitLengthScale;
        float HitSpread => MathHelper.ToRadians(Tune.OpenDeg * Tune.HitSpreadScale);

        // How far the scissors are pushed out from the hand along the aim (negative = pulled back).
        float OffsetAt(float time)
        {
            float pull = Tune.WindupPullback;
            float thrust = Tune.ThrustDistance;
            float held = thrust + Tune.SnipLungeDistance;
            if (time < ThrustStart)
                return MathHelper.Lerp(0f, -pull, MathHelper.SmoothStep(0f, 1f, time / Math.Max(1, ThrustStart)));
            if (time < HoldStart)
            {
                float u = (time - ThrustStart) / Math.Max(1, Tune.ThrustTicks);
                return MathHelper.Lerp(-pull, thrust, 1f - (float)Math.Pow(1f - u, 3)); // fast out, slowing at the end
            }
            if (time < SnipStart)
                return thrust;
            if (time < SnipEnd)
            {
                float u = (time - SnipStart) / Math.Max(1, Tune.SnipTicks);
                return MathHelper.Lerp(thrust, held, 1f - (float)Math.Pow(1f - u, 2));
            }
            return MathHelper.Lerp(held, 0f, MathHelper.SmoothStep(0f, 1f, (time - SnipEnd) / Math.Max(1, Tune.RecoverTicks)));
        }

        // 0 = shut, 1 = fully open: the blades come out open during the windup, stay open through the thrust and the hold, then slam shut
        // with an ease-in so the snip lands hard.
        float OpenAt(float time)
        {
            if (time < ThrustStart)
            {
                float u = MathHelper.Clamp(time / Math.Max(0.01f, ThrustStart * Tune.OpenWindupFraction), 0f, 1f);
                return 1f - (1f - u) * (1f - u) * (1f - u);
            }
            if (time < SnipStart)
                return 1f;
            if (time < SnipEnd)
            {
                float u = (time - SnipStart) / Math.Max(1, Tune.SnipTicks);
                return 1f - (float)Math.Pow(u, 2.5);
            }
            return 0f;
        }

        // ---- AI ----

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
            Projectile.timeLeft = 10000; // ended by the AI, never by this countdown
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // every enemy once per snip
            Projectile.ownerHitCheck = true;
        }

        public override void Load()
        {
            if (Main.dedServ)
                return;
            ModContent.RequestIfExists<Texture2D>("IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/StylishScissors/StylishScissors_UpperHalf", out upperArt);
            ModContent.RequestIfExists<Texture2D>("IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/StylishScissors/StylishScissors_LowerHalf", out lowerArt);
        }

        public override void Unload()
        {
            upperArt = null;
            lowerArt = null;
        }

        public override void AI()
        {
            Player owner = Owner;

            // Gone with the player, with the item in their hand, or when they get crowd-controlled (a stun or a freeze).
            if (!owner.active || owner.dead || owner.noItems || owner.CCed || owner.HeldItem.type != ItemID.StylistKilLaKillScissorsIWish)
            {
                Projectile.Kill();
                return;
            }

            if (timer >= TotalTicks)
            {
                // The snip is over, but the scissors do not vanish at once: dying on this tick would leave one frame without them (the next
                // snip only spawns on the next tick). They stay in the hand, posed and drawn, for one more tick; the owner's next snip is
                // spawned in that tick and takes over. Another machine waits until the next snip has arrived (or HandoffWaitTicks).
                if (!finished)
                {
                    finished = true;
                    owner.itemAnimation = 0; // the next use may start on the very next tick
                    owner.itemTime = 0;
                }
                finishedTicks++;
                if (IsOwner ? finishedTicks > 1 : (HasSuccessor() || finishedTicks > Tune.HandoffWaitTicks))
                {
                    Projectile.Kill();
                    return;
                }
                openAmount = OpenAt(timer);
                ApplyPose(owner);
                lastOwnerCenter = owner.Center;
                return;
            }

            if (ticks == 0)
            {
                lastOwnerCenter = owner.Center;
                startAim = Projectile.ai[2]; // the spawn packet carries it, so every machine starts from the same aim
                speedScale = Projectile.velocity.X > 0.01f ? MathHelper.Clamp(Projectile.velocity.X, Tune.SpeedScaleMin, Tune.SpeedScaleMax) : 1f; // also from the spawn packet
                Projectile.velocity = Vector2.Zero;
                facing = Math.Cos(startAim) >= 0.0 ? 1 : -1;
                if (IsOwner)
                    owner.ChangeDir(Facing);
            }

            Projectile.timeLeft = 10000;
            Projectile.scale = Tune.SwordScale * owner.GetAdjustedItemScale(owner.HeldItem);
            AimStep();
            openAmount = OpenAt(timer);

            owner.itemAnimation = 2; // keeps the item "in use" for as long as the scissors are out
            owner.itemTime = 2;
            ApplyPose(owner);

            Effects();
            LayTrail();

            flash = Math.Max(0f, flash - 1f / Math.Max(1, Tune.FlashTicks));
            tipA?.Tick();
            tipB?.Tick();
            lastOwnerCenter = owner.Center;
            ticks++;

            prevTimer = timer;
            timer += speedScale;
        }

        bool HasSuccessor()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (i != Projectile.whoAmI && other.active && other.owner == Projectile.owner && other.type == Projectile.type
                    && other.ModProjectile is StylishScissorsSnipProjectile snip && snip.ticks > 0 && !snip.finished)
                    return true;
            }
            return false;
        }

        // ---- the aim ----

        // Until the snip the scissors ease toward the cursor: the owner sends the cursor in ai[2] and every machine eases toward it. When the
        // snip starts the aim is locked: the owner writes its own eased angle into ai[2] once, and from then on every machine poses along
        // exactly that.
        void AimStep()
        {
            if (timer >= SnipStart)
            {
                if (IsOwner && !lockSent)
                {
                    lockSent = true;
                    Projectile.ai[2] = startAim;
                    Projectile.netUpdate = true;
                }
                if (!IsOwner)
                    startAim = Projectile.ai[2];
                return;
            }

            if (IsOwner)
            {
                float cursor = HeldAim.Capture(Owner);
                if (Math.Abs(MathHelper.WrapAngle(cursor - Projectile.ai[2])) >= Tune.AimSyncStep)
                {
                    Projectile.ai[2] = cursor;
                    Projectile.netUpdate = true;
                }
            }
            startAim += MathHelper.WrapAngle(Projectile.ai[2] - startAim) * MathHelper.Clamp(Tune.AimEase * speedScale, 0f, 1f);
            facing = Math.Cos(startAim) >= 0.0 ? 1 : -1;
            if (IsOwner)
                Owner.ChangeDir(Facing);
        }

        void ApplyPose(Player owner)
        {
            float aim = startAim;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, aim - MathHelper.PiOver2);
            Vector2 hand = HeldSwordPose.HandWorld(owner, aim);
            float blade = owner.gravDir == -1f ? -aim : aim;
            bladeDir = blade.ToRotationVector2();

            Vector2 position = hand + bladeDir * OffsetAt(timer);
            Projectile.rotation = blade;
            Projectile.Center = position;
            Projectile.spriteDirection = Facing;
            handPos = position;
            pivot = position + bladeDir * (Tune.HandleLength * Projectile.scale);
            bladeLength = (Tune.BladeLength - Tune.HandleLength) * Projectile.scale;
            owner.heldProj = Projectile.whoAmI; // also ends the projectile when the player swaps items
        }

        // ---- effects and trails (every machine) ----

        void Effects()
        {
            Vector2 tips = pivot + bladeDir * bladeLength;

            if (ticks == 0)
                StylishScissorsFx.Unsheathe(pivot, bladeDir);
            if (Crossed(ThrustStart))
                StylishScissorsFx.PlayLunge(handPos);
            if (Crossed(SnipStart))
            {
                flash = 1f;
                StylishScissorsFx.PlaySnap(tips);
                StylishScissorsFx.SnipGlint(tips, bladeDir);
            }

            Lighting.AddLight(tips, 0.35f + 0.4f * flash, 0.38f + 0.4f * flash, 0.45f + 0.4f * flash);
        }

        // Both tips lay a line from the start of the thrust to the end of the snip: two arcs that meet again in the snip. Several points per
        // tick, laid between the previous tick's pose and this one, so the pixel line follows a smooth arc.
        void LayTrail()
        {
            if (Main.dedServ || ticks == 0)
                return;
            int samples = Math.Max(1, (int)Math.Ceiling(Tune.TrailSamplesPerTick * speedScale));
            for (int k = 1; k <= samples; k++)
            {
                float fraction = k / (float)samples;
                float time = MathHelper.Lerp(prevTimer, timer, fraction);
                if (time >= ThrustStart && time < SnipEnd)
                    AddTipSample(time, fraction);
            }
        }

        void AddTipSample(float time, float fraction)
        {
            time = Math.Max(0f, time - Tune.TrailLagTicks);
            Player owner = Owner;
            float blade = owner.gravDir == -1f ? -startAim : startAim;
            Vector2 direction = blade.ToRotationVector2();
            Vector2 shift = Vector2.Lerp(lastOwnerCenter, owner.Center, fraction) - owner.Center;
            Vector2 hand = HeldSwordPose.HandWorld(owner, startAim) + shift + direction * OffsetAt(time);
            Vector2 axis = hand + direction * (Tune.HandleLength * Projectile.scale);
            float angle = MathHelper.ToRadians(Tune.OpenDeg) * OpenAt(time);
            float reach = bladeLength * Tune.TrailOuter;
            Vector2 a = axis + direction.RotatedBy(angle) * reach;
            Vector2 b = axis + direction.RotatedBy(-angle) * reach;

            // Skip a sample that sits on the previous one (the hold stands still): a zero-length segment adds nothing.
            if (hasTips && Vector2.DistanceSquared(a, lastTipA) < 0.25f && Vector2.DistanceSquared(b, lastTipB) < 0.25f)
                return;

            tipA ??= new PixelTrail(new StylishScissorsTrailStyle(), IsOwner);
            tipB ??= new PixelTrail(new StylishScissorsTrailStyle(), IsOwner);
            tipA.Add(a);
            tipB.Add(b);
            lastTipA = a;
            lastTipB = b;
            hasTips = true;
        }

        // ---- hits ----

        public override bool? CanDamage()
        {
            return Damaging ? (bool?)null : false;
        }

        // The snip hits what is inside the open blades: the wedge between the screw and the two tips plus the body rectangle from the player.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Damaging)
                return false;
            Rectangle box = targetHitbox;
            box.Inflate((int)Tune.HitPadding, (int)Tune.HitPadding);
            return WedgeHit.Touches(box, Owner.Center, pivot + bladeDir * HitLength, Tune.BodyWidth, pivot, bladeDir, HitLength, HitSpread);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X > Owner.Center.X ? 1 : -1;
            modifiers.SourceDamage *= Tune.SnipDamageMultiplier;
            modifiers.Knockback *= Tune.SnipKnockbackMultiplier;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            StylishScissorsFx.PlayHit(target.Center);
        }

        // The trails outlive the snip and keep fading on their own (DetachedTrails).
        public override void OnKill(int timeLeft)
        {
            DetachedTrails.Hand(tipA);
            DetachedTrails.Hand(tipB);
            tipA = null;
            tipB = null;
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            if (finished && HasSuccessor())
                return false; // the next snip has taken over: only that one is drawn

            tipA?.Draw();
            tipB?.Draw();

            float angle = MathHelper.ToRadians(Tune.OpenDeg) * openAmount;
            Color body = Color.Lerp(lightColor, Color.White, 0.25f + 0.4f * flash);
            if (upperArt?.IsLoaded == true && lowerArt?.IsLoaded == true)
                DrawArt(body, angle);
            else
                DrawFallback(body, angle);

            if (Tune.DebugHitbox)
                DrawDebug();
            return false;
        }

        // Your art: two sprites drawn like a vanilla sword (tip to the upper right, 45 degrees). Each one's pivot is the centre of its own
        // canvas and both centres are put on the screw, so the halves swing about it. Facing left mirrors them like the vanilla sprite
        // (HeldSwordPose.Sprite), so the upper half stays on top. The flash is the same sprites a little bigger about their own centre.
        void DrawArt(Color body, float angle)
        {
            Vector2 position = pivot - Main.screenPosition;
            HeldSwordPose.Sprite(upperArt.Value, Projectile.spriteDirection, out _, out float rotationOffset, out SpriteEffects effects);
            float rotation = Projectile.rotation + rotationOffset;
            float scale = Projectile.scale;

            DrawPiece(lowerArt.Value, position, rotation + Facing * angle, scale, effects, body);
            DrawPiece(upperArt.Value, position, rotation - Facing * angle, scale, effects, body);

            if (flash > 0.01f)
            {
                Color glow = Tune.GlowColor * (0.9f * flash);
                DrawPiece(lowerArt.Value, position, rotation + Facing * angle, scale * 1.06f, effects, glow);
                DrawPiece(upperArt.Value, position, rotation - Facing * angle, scale * 1.06f, effects, glow);
            }
        }

        static void DrawPiece(Texture2D texture, Vector2 position, float rotation, float scale, SpriteEffects effects, Color color)
        {
            Vector2 origin = new Vector2(texture.Width, texture.Height) * 0.5f;
            Main.EntitySpriteDraw(texture, position, null, color, rotation, origin, scale, effects, 0);
        }

        // Until the art exists: the vanilla sprite. Shut, it is one normal pair of scissors. Open, two copies of it splay out on the screw.
        void DrawFallback(Color body, float angle)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            HeldSwordPose.Sprite(texture, Projectile.spriteDirection, out Vector2 origin, out float rotationOffset, out SpriteEffects effects);
            float scale = Projectile.scale;

            if (openAmount < 0.01f)
            {
                DrawSword(texture, handPos, Projectile.rotation + rotationOffset, origin, scale, effects, body);
                if (flash > 0.01f)
                    DrawSword(texture, handPos, Projectile.rotation + rotationOffset, origin, scale * 1f, effects, Tune.GlowColor * (0.9f * flash));
                return;
            }

            for (int half = 0; half < 2; half++)
            {
                float a = half == 0 ? angle : -angle;
                Vector2 hilt = pivot + (handPos - pivot).RotatedBy(a);
                DrawSword(texture, hilt, Projectile.rotation + a + rotationOffset, origin, scale, effects, body);
                if (flash > 0.01f)
                    DrawSword(texture, hilt, Projectile.rotation + a + rotationOffset, origin, scale * 1f, effects, Tune.GlowColor * (0.9f * flash));
            }
        }

        static void DrawSword(Texture2D texture, Vector2 worldPosition, float rotation, Vector2 origin, float scale, SpriteEffects effects, Color color)
        {
            Main.EntitySpriteDraw(texture, worldPosition - Main.screenPosition, null, color, rotation, origin, scale, effects, 0);
        }

        // DebugHitbox: the wedge (the screw and the two tips at full gape) and the body rectangle, magenta; bright while the snip can hit.
        void DrawDebug()
        {
            Color color = Damaging ? Color.Magenta : Color.Magenta * 0.3f;
            Vector2 a = pivot;
            Vector2 b = pivot + bladeDir.RotatedBy(HitSpread) * HitLength;
            Vector2 c = pivot + bladeDir.RotatedBy(-HitSpread) * HitLength;
            StylishScissorsFx.DrawDebugLine(a, b, color);
            StylishScissorsFx.DrawDebugLine(b, c, color);
            StylishScissorsFx.DrawDebugLine(c, a, color);

            Vector2 start = Owner.Center;
            Vector2 end = pivot + bladeDir * HitLength;
            Vector2 axis = end - start;
            if (axis.LengthSquared() < 1f)
                return;
            axis.Normalize();
            Vector2 side = new Vector2(-axis.Y, axis.X) * (Tune.BodyWidth * 0.5f);
            StylishScissorsFx.DrawDebugLine(start + side, end + side, color);
            StylishScissorsFx.DrawDebugLine(start - side, end - side, color);
            StylishScissorsFx.DrawDebugLine(end + side, end - side, color);
            StylishScissorsFx.DrawDebugLine(start + side, start - side, color);
        }
    }
}