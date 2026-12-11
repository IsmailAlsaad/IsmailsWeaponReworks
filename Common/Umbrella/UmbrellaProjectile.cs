using System;
using System.Collections.Generic;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common.Umbrella
{
    /// <summary>
    /// The held umbrella: always out while the item is held, pointing at the cursor. It poses the arm, animates and draws the two
    /// parts, and hurts enemies while the canopy pops open.
    /// MULTIPLAYER: spawned by the owner; ai[0] = state, ai[1] = aim (the player's own frame), both written by UmbrellaPlayer.
    /// Every machine runs its own state clock, animation and effects from those two. Damage is the owner's, as for any projectile.
    /// </summary>
    public abstract class UmbrellaProjectile : ModProjectile, IBehindHandDrawer
    {
        public const int Closed = 0;
        public const int Opening = 1;
        public const int Open = 2;
        public const int Closing = 3;
        public const int Broken = 4;

        public abstract UmbrellaTuning Tune { get; }
        public abstract int ItemType { get; }
        protected abstract string ClosedHeadPath { get; }
        protected abstract string OpenHeadPath { get; }
        protected abstract string ClosedStickPath { get; }
        protected abstract string OpenStickPath { get; }
        protected abstract string BrokenHeadPath { get; }

        public override string Texture => "Terraria/Images/Item_" + ItemType;

        // Per-machine state, never synced.
        int shownState;
        int stateTicks;
        int ticks;
        bool posed;
        float shownAim;
        float aimSpeed;
        float wobble;       // positive = squashed, negative = stretched
        float wobbleSpeed;
        float lastFall;
        Asset<Texture2D> closedHead, openHead, closedStick, openStick, brokenHead;
        bool requested;
        Texture2D sampledHead;
        readonly List<Vector2> headPixels = new List<Vector2>();

        Player Owner => Main.player[Projectile.owner];
        public int State => (int)Projectile.ai[0];
        public float Aim => Projectile.ai[1];

        public int OpeningTicks => Tune.AnticipationTicks + Tune.ExpandTicks + Tune.ExpandLingerTicks;
        public int ClosingTicks => Tune.CloseFlareTicks + Tune.CloseFoldTicks;

        bool Hitting => State == Opening && shownState == Opening && stateTicks >= Tune.AnticipationTicks && stateTicks <= OpeningTicks;

        public void Kick(float amount)
        {
            wobble = MathHelper.Clamp(wobble + amount, -0.5f, 0.5f);
        }

        // The hit shape, used for the damage and (by UmbrellaPlayer) for the deflect. grow: 0..1, how wide the canopy is.
        public void HitLines(Player owner, float aim, float grow, out Vector2 grip, out Vector2 center, out Vector2 left, out Vector2 right)
        {
            float scale = owner.GetAdjustedItemScale(owner.HeldItem);
            grip = HeldSwordPose.HandWorld(owner, aim);
            Vector2 direction = HeldAim.ToWorldDirection(owner, aim);
            Vector2 side = direction.RotatedBy(MathHelper.PiOver2);
            center = grip + direction * Tune.CanopyDistance * scale;
            float half = Tune.CanopyHalfWidth * scale * grow;
            left = center - side * half;
            right = center + side * half;
        }

        public bool Touches(Rectangle box, Player owner, float aim, float grow)
        {
            HitLines(owner, aim, grow, out Vector2 grip, out Vector2 center, out Vector2 left, out Vector2 right);
            float scale = owner.GetAdjustedItemScale(owner.HeldItem);
            return SegmentHit.Overlaps(box, left, right, Tune.CanopyThickness * scale)
                || SegmentHit.Overlaps(box, grip, center, Tune.ShaftThickness * scale);
        }

        float Grow => MathHelper.Lerp(Tune.HitStartGrow, 1f, Progress(stateTicks - Tune.AnticipationTicks, Tune.ExpandTicks));

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // once per opening
            Projectile.netImportant = true;
            Projectile.timeLeft = 2;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Hitting ? null : false;

        public override bool? CanCutTiles() => Hitting;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Touches(targetHitbox, Owner, Aim, Grow);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X >= Owner.Center.X ? 1 : -1; // always away from the player
        }

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.CCed || owner.noItems || !ReworkToggle.Holds(owner, ItemType))
            {
                // Other machines wait for the owner's kill: their copy of the held item can lag a moment behind.
                if (Projectile.owner == Main.myPlayer || !owner.active || owner.dead)
                    Projectile.Kill();
                else
                    Projectile.timeLeft = 2;
                return;
            }
            Projectile.timeLeft = 2;
            ticks++;

            float aim = Aim;
            Vector2 direction = HeldAim.ToWorldDirection(owner, aim);
            Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem);

            if (!posed)
            {
                posed = true;
                shownAim = aim;
                shownState = State;
                Kick(Tune.EquipKick);
            }

            if (State != shownState)
            {
                if (State == Broken)
                {
                    UmbrellaFx.Break(Tune, owner.Center + direction * Tune.CanopyDistance * Projectile.scale, owner.Center, HeadPoint);
                    Kick(Tune.DeflectKick);
                }
                else if (shownState == Broken)
                {
                    UmbrellaFx.Repair(Tune, owner.Center + direction * Tune.CanopyDistance * Projectile.scale, HeadPoint);
                    Kick(Tune.EquipKick);
                }
                shownState = State;
                stateTicks = 0;
                if (State == Opening)
                {
                    SegmentHit.ClearLocalImmunity(Projectile);
                    UmbrellaFx.Windup(owner.Center);
                }
                else if (State == Open)
                    Kick(Tune.OpenedKick);
                else if (State == Closed)
                    Kick(Tune.ClosedKick);
            }

            HitLines(owner, aim, 1f, out Vector2 grip, out Vector2 center, out _, out _);
            Projectile.Center = center;

            if (State == Opening && stateTicks == Tune.AnticipationTicks)
                UmbrellaFx.Pop(Tune, center, direction, Tune.CanopyHalfWidth * Projectile.scale);
            if (State == Closing && stateTicks == Tune.CloseFlareTicks)
                UmbrellaFx.Fold(Tune, center);

            if (State == Broken)
            {
                if (ticks % Math.Max(1, Tune.SmokeEveryTicks) == 0)
                    UmbrellaFx.Smoulder(Tune, owner.gravDir, HeadPoint);
                if (ticks % Math.Max(1, Tune.SputterEveryTicks) == 0)
                    Kick(Tune.SputterKick);
            }

            // Jumping stretches it, landing squashes it.
            float fall = owner.velocity.Y * owner.gravDir;
            if (fall < -3f && lastFall > -0.5f)
                Kick(Tune.JumpKick);
            else if (Math.Abs(fall) < 0.1f && lastFall > 1f)
                Kick(Math.Min(0.35f, lastFall * Tune.LandKickPerSpeed));
            lastFall = fall;

            if (State == Open && fall > 0.5f && UmbrellaPlayer.SlowStrength(owner, Tune, aim) > 0f)
                UmbrellaFx.Glide(Tune, center, direction, Tune.CanopyHalfWidth * Projectile.scale);

            // The spring behind every wobble, and the swing after the cursor.
            wobbleSpeed += -wobble * Tune.SpringStiffness - wobbleSpeed * Tune.SpringDamping;
            wobble += wobbleSpeed;
            aimSpeed += MathHelper.WrapAngle(aim - shownAim) * Tune.AimStiffness - aimSpeed * Tune.AimDamping;
            shownAim = MathHelper.WrapAngle(shownAim + aimSpeed);

            owner.direction = HeldAim.Facing(aim);
            owner.heldProj = Projectile.whoAmI;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, shownAim - MathHelper.PiOver2);
            Projectile.spriteDirection = owner.direction;

            stateTicks++;
        }

        // A random world point on a solid pixel of the closed or broken head, placed like the sprite is drawn.
        Vector2 HeadPoint()
        {
            Request();
            Player owner = Owner;
            Vector2 direction = HeldAim.ToWorldDirection(owner, shownAim);
            Vector2 hand = HeldSwordPose.HandWorld(owner, shownAim);
            float size = Projectile.scale * Tune.DrawScale;
            Texture2D texture = (State == Broken ? brokenHead ?? closedHead : closedHead)?.Value;

            if (texture != null && texture != sampledHead)
            {
                sampledHead = texture;
                headPixels.Clear();
                Color[] data = new Color[texture.Width * texture.Height];
                texture.GetData(data);
                for (int i = 0; i < data.Length; i++)
                    if (data[i].A > 0)
                        headPixels.Add(new Vector2(i % texture.Width + 0.5f, i / texture.Width + 0.5f));
            }

            if (headPixels.Count == 0)
                return hand + direction * Tune.CanopyDistance * size + Main.rand.NextVector2Circular(14f, 14f) * size;

            Vector2 offset = headPixels[Main.rand.Next(headPixels.Count)] - Tune.GripPoint;
            if (owner.direction * owner.gravDir < 0f)
                offset.X = -offset.X;
            return hand + (offset * size).RotatedBy(direction.ToRotation() + MathHelper.PiOver2);
        }

        static float Progress(int tick, int length) => MathHelper.Clamp(tick / (float)Math.Max(1, length), 0f, 1f);

        // 0 -> 1, swinging past 1 on the way.
        float BackOut(float t)
        {
            float s = Tune.PopOvershoot;
            t -= 1f;
            return 1f + t * t * ((s + 1f) * t + s);
        }

        // The shape this tick: which sprite, how wide and long head and stick are, and how far it is pushed along its own axis.
        void Shape(out bool open, out Vector2 head, out Vector2 stick, out float push)
        {
            open = State == Open;
            head = Vector2.One; // X = across, Y = along
            stick = Vector2.One;
            push = 0f;

            if (State == Opening)
            {
                if (stateTicks <= Tune.AnticipationTicks)
                {
                    float k = Progress(stateTicks, Tune.AnticipationTicks);
                    k = 1f - (1f - k) * (1f - k);
                    head = Vector2.Lerp(Vector2.One, new Vector2(Tune.AnticAcross, Tune.AnticAlong), k);
                    stick = Vector2.Lerp(Vector2.One, new Vector2(1.08f, 0.9f), k);
                    push = -Tune.AnticPullPx * k;
                }
                else
                {
                    open = true;
                    float k = Progress(stateTicks - Tune.AnticipationTicks, Tune.ExpandTicks);
                    float b = BackOut(k);
                    head = new Vector2(MathHelper.Lerp(Tune.PopStartAcross, 1f, b), MathHelper.Lerp(Tune.PopStartAlong, 1f, b));
                    stick = new Vector2(MathHelper.Lerp(0.9f, 1f, b), MathHelper.Lerp(1.18f, 1f, b));
                    push = -Tune.AnticPullPx * (1f - k) + Tune.PopThrustPx * (float)Math.Sin(MathHelper.Pi * k);
                }
            }
            else if (State == Closing)
            {
                if (stateTicks <= Tune.CloseFlareTicks)
                {
                    open = true;
                    float k = Progress(stateTicks, Tune.CloseFlareTicks);
                    head = Vector2.Lerp(Vector2.One, new Vector2(Tune.FlareAcross, Tune.FlareAlong), k);
                }
                else
                {
                    float b = BackOut(Progress(stateTicks - Tune.CloseFlareTicks, Tune.CloseFoldTicks));
                    head = new Vector2(MathHelper.Lerp(Tune.FoldStartAcross, 1f, b), MathHelper.Lerp(Tune.FoldStartAlong, 1f, b));
                }
            }

            Vector2 spring = new Vector2(1f + wobble, 1f - wobble);
            head *= spring;
            stick *= new Vector2(1f + wobble * 0.4f, 1f - wobble * 0.4f);

            Player owner = Owner;
            float fall = owner.velocity.Y * owner.gravDir;
            if (State == Open && fall > 0.5f && UmbrellaPlayer.SlowStrength(owner, Tune, Aim) > 0f)
            {
                float flap = (float)Math.Sin(ticks * Tune.FlutterRate) * Tune.FlutterAmount * MathHelper.Clamp(fall / 3f, 0f, 1f);
                head.X *= 1f + flap;
                head.Y *= 1f - flap;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // The umbrella itself is drawn by BehindHandLayer (AddBehindHandDrawData), over the body and under the hand.
            if (posed && Tune.ShowHitboxDebug)
            {
                HitLines(Owner, Aim, State == Opening ? Grow : 1f, out Vector2 grip, out Vector2 center, out Vector2 left, out Vector2 right);
                DrawLine(left, right, Tune.CanopyThickness * Projectile.scale);
                DrawLine(grip, center, Tune.ShaftThickness * Projectile.scale);
                DrawLine(grip - new Vector2(3f, 0f), grip + new Vector2(3f, 0f), 6f);
            }
            return false;
        }

        static void DrawLine(Vector2 from, Vector2 to, float width)
        {
            Vector2[] points = { from, to };
            PixelLine.Draw(points, new float[2], 2, 2f, t => width, t => Color.Magenta * 0.4f);
        }

        void Request()
        {
            if (requested)
                return;
            requested = true;
            ModContent.RequestIfExists(ClosedHeadPath, out closedHead, AssetRequestMode.ImmediateLoad);
            ModContent.RequestIfExists(OpenHeadPath, out openHead, AssetRequestMode.ImmediateLoad);
            ModContent.RequestIfExists(ClosedStickPath, out closedStick, AssetRequestMode.ImmediateLoad);
            ModContent.RequestIfExists(OpenStickPath, out openStick, AssetRequestMode.ImmediateLoad);
            ModContent.RequestIfExists(BrokenHeadPath, out brokenHead, AssetRequestMode.ImmediateLoad);
        }

        // Called by BehindHandLayer on every machine.
        public void AddBehindHandDrawData(ref PlayerDrawSet drawInfo)
        {
            if (!posed)
                return;
            Request();
            Player owner = Owner;
            Shape(out bool open, out Vector2 headScale, out Vector2 stickScale, out float push);

            Vector2 direction = HeldAim.ToWorldDirection(owner, shownAim);
            float rotation = direction.ToRotation() + MathHelper.PiOver2; // the art points up
            float size = Projectile.scale * Tune.DrawScale;
            Vector2 hand = HeldSwordPose.HandWorld(owner, shownAim) + direction * push * size;
            Color light = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            bool flip = owner.direction * owner.gravDir < 0f;
            SpriteEffects effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            // Floored like the player's own sprite, so it does not shake against the body while moving.
            Vector2 position = (hand - Main.screenPosition).Floor();

            Asset<Texture2D> head = open ? openHead : closedHead;
            Asset<Texture2D> stick = open ? openStick : closedStick;
            if (State == Broken && brokenHead != null)
                head = brokenHead; // until the PNG exists, the closed head stays
            if (head == null || stick == null)
            {
                // A PNG is missing: the vanilla item sprite, with the same animation.
                Main.instance.LoadItem(ItemType);
                Texture2D vanilla = TextureAssets.Item[ItemType].Value;
                Vector2 vanillaOrigin = new Vector2(vanilla.Width / 2f, vanilla.Height - 8f);
                drawInfo.DrawDataCache.Add(new DrawData(vanilla, position, null, light, rotation, vanillaOrigin, headScale * size, effects, 0));
                return;
            }

            Vector2 grip = Mirror(Tune.GripPoint, stick.Value, flip);
            Vector2 pivot = Mirror(Tune.HeadPivot, head.Value, flip);
            drawInfo.DrawDataCache.Add(new DrawData(stick.Value, position, null, light, rotation, grip, stickScale * size, effects, 0));
            // The head rides on the stick: its pivot goes where the (stretched) stick carries that point.
            Vector2 onStick = ((pivot - grip) * stickScale * size).RotatedBy(rotation);
            drawInfo.DrawDataCache.Add(new DrawData(head.Value, position + onStick, null, light, rotation, pivot, headScale * size, effects, 0));
        }

        static Vector2 Mirror(Vector2 point, Texture2D texture, bool flip)
        {
            return flip ? new Vector2(texture.Width - point.X, point.Y) : point;
        }
    }
}