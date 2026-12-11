using System;
using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>
    /// The held Mandible Blade: a handle and two jaws, always out while the item is held, pointing at the cursor.
    /// MULTIPLAYER: spawned by the owner; ai[0] = state, ai[1] = aim (the player's own frame), both written by MandibleBladePlayer.
    /// Every machine runs its own state clock, animation and effects from those two. No damage yet (patch MB2).
    /// </summary>
    public class MandibleBladeProjectile : ModProjectile, IBehindHandDrawer
    {
        public const int Charging = 0;
        public const int Loaded = 1;
        public const int Snapping = 2;
        public const int Shut = 3;

        const string Folder = "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/MandibleBlade/";

        public static MandibleBladeTuning Tune { get; } = new MandibleBladeTuning();

        public override string Texture => "Terraria/Images/Item_" + ItemID.AntlionClaw;

        // Per-machine state, never synced.
        int shownState;
        int stateTicks;
        int creakIn;
        bool posed;
        float open;         // radians, each jaw
        float openAtSnap;
        float jitter;
        Asset<Texture2D> handle, topJaw, bottomJaw;
        bool requested;

        Player Owner => Main.player[Projectile.owner];
        public int State => (int)Projectile.ai[0];
        public float Aim => Projectile.ai[1];

        float OpenAngle => MathHelper.ToRadians(Tune.OpenAngleDeg);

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
            Projectile.netImportant = true;
            Projectile.timeLeft = 2;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => false;

        public override bool? CanCutTiles() => false;

        // Where the hinge and the two tips are in the world, for a given aim and opening.
        public void Jaws(Player owner, float aim, float opening, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip)
        {
            float size = Projectile.scale * Tune.DrawScale;
            Vector2 direction = HeldAim.ToWorldDirection(owner, aim);
            float side = owner.direction * owner.gravDir < 0f ? -1f : 1f;
            hinge = HeldSwordPose.HandWorld(owner, aim) + direction * Vector2.Distance(Tune.GripPoint, Tune.HingePoint) * size;
            topTip = hinge + direction.RotatedBy(-opening * side) * Tune.JawLength * size;
            bottomTip = hinge + direction.RotatedBy(opening * side) * Tune.JawLength * size;
        }

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.CCed || owner.noItems || !ReworkToggle.Holds(owner, ItemID.AntlionClaw))
            {
                // Other machines wait for the owner's kill: their copy of the held item can lag a moment behind.
                if (Projectile.owner == Main.myPlayer || !owner.active || owner.dead)
                    Projectile.Kill();
                else
                    Projectile.timeLeft = 2;
                return;
            }
            Projectile.timeLeft = 2;

            float aim = Aim;
            Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem);
            owner.direction = HeldAim.Facing(aim);
            owner.heldProj = Projectile.whoAmI;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, aim - MathHelper.PiOver2);
            Projectile.spriteDirection = owner.direction;

            bool entered = !posed || State != shownState;
            if (entered)
            {
                posed = true;
                shownState = State;
                stateTicks = 0;
                openAtSnap = open;
            }

            Jaws(owner, aim, open, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip);
            jitter = 0f;

            switch (State)
            {
                case Charging:
                    Charge(hinge, topTip, bottomTip);
                    break;
                case Loaded:
                    open = OpenAngle;
                    jitter = Main.rand.NextFloat(-1f, 1f) * MathHelper.ToRadians(Tune.LoadedJitterDeg);
                    if (entered)
                        MandibleBladeFx.Loaded(hinge, topTip, bottomTip);
                    break;
                case Snapping:
                    if (entered)
                    {
                        // A machine that joins or lags may never have seen it open.
                        openAtSnap = open > 0f ? open : OpenAngle;
                        MandibleBladeFx.SnapStart(hinge);
                    }
                    float k = MathHelper.Clamp((stateTicks + 1) / (float)Math.Max(1, Tune.SnapTicks), 0f, 1f);
                    open = openAtSnap * (1f - k * k);
                    break;
                case Shut:
                    float t = MathHelper.Clamp(stateTicks / (float)Math.Max(1, Tune.ShutBounceTicks), 0f, 1f);
                    open = MathHelper.ToRadians(Tune.ShutBounceDeg) * (float)Math.Sin(MathHelper.Pi * t) * (1f - t * 0.5f);
                    if (entered)
                    {
                        Jaws(owner, aim, 0f, out _, out Vector2 closedTip, out _);
                        MandibleBladeFx.Clack(closedTip, owner.Center);
                    }
                    break;
            }

            Projectile.Center = hinge;
            stateTicks++;
        }

        void Charge(Vector2 hinge, Vector2 topTip, Vector2 bottomTip)
        {
            float charge = MathHelper.Clamp(stateTicks / (float)Math.Max(1, Tune.ChargeTicks), 0f, 1f);
            open = OpenAngle * charge * charge * (3f - 2f * charge);

            if (charge > Tune.TrembleStart)
            {
                float strength = (charge - Tune.TrembleStart) / Math.Max(0.01f, 1f - Tune.TrembleStart);
                jitter = Main.rand.NextFloat(-1f, 1f) * MathHelper.ToRadians(Tune.TrembleDeg) * strength;
            }

            if (stateTicks == 0)
                creakIn = Tune.CreakEveryTicksStart;
            else if (--creakIn <= 0 && charge < 1f)
            {
                MandibleBladeFx.Creak(hinge, charge);
                creakIn = (int)MathHelper.Lerp(Tune.CreakEveryTicksStart, Tune.CreakEveryTicksEnd, charge);
            }

            if (stateTicks % Math.Max(1, Tune.SandEveryTicks) == 0 && charge < 1f)
                MandibleBladeFx.Sand(Main.rand.NextBool() ? topTip : bottomTip);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // The blade itself is drawn by BehindHandLayer (AddBehindHandDrawData), over the body and under the hand.
            if (posed && Tune.ShowHitboxDebug)
            {
                Jaws(Owner, Aim, open, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip);
                DrawLine(hinge, topTip);
                DrawLine(hinge, bottomTip);
            }
            return false;
        }

        static void DrawLine(Vector2 from, Vector2 to)
        {
            Vector2[] points = { from, to };
            PixelLine.Draw(points, new float[2], 2, 2f, t => 3f, t => Color.Magenta * 0.6f);
        }

        void Request()
        {
            if (requested)
                return;
            requested = true;
            ModContent.RequestIfExists(Folder + "MandibleBladeHandle", out handle, AssetRequestMode.ImmediateLoad);
            ModContent.RequestIfExists(Folder + "MandibleBladeJawTop", out topJaw, AssetRequestMode.ImmediateLoad);
            ModContent.RequestIfExists(Folder + "MandibleBladeJawBottom", out bottomJaw, AssetRequestMode.ImmediateLoad);
        }

        // Called by BehindHandLayer on every machine.
        public void AddBehindHandDrawData(ref PlayerDrawSet drawInfo)
        {
            if (!posed)
                return;
            Request();
            Player owner = Owner;
            Vector2 direction = HeldAim.ToWorldDirection(owner, Aim);
            bool flip = owner.direction * owner.gravDir < 0f;
            float side = flip ? -1f : 1f;
            float art = MathHelper.ToRadians(Tune.ArtAngleDeg);
            float rotation = direction.ToRotation() - (flip ? MathHelper.Pi - art : art) + jitter;
            float size = Projectile.scale * Tune.DrawScale;
            // Floored like the player's own sprite, so it does not shake against the body while moving.
            Vector2 position = (HeldSwordPose.HandWorld(owner, Aim) - Main.screenPosition).Floor();
            Color light = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            SpriteEffects effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            bool hasArt = handle != null && topJaw != null && bottomJaw != null;
            Texture2D top, bottom;
            if (hasArt)
            {
                top = topJaw.Value;
                bottom = bottomJaw.Value;
            }
            else
            {
                // A PNG is missing: two copies of the vanilla sprite, so the animation still shows.
                Main.instance.LoadItem(ItemID.AntlionClaw);
                top = bottom = TextureAssets.Item[ItemID.AntlionClaw].Value;
            }

            Vector2 grip = Mirror(Tune.GripPoint, top, flip);
            Vector2 hinge = Mirror(Tune.HingePoint, top, flip);
            Vector2 hingeAt = position + ((hinge - grip) * size).RotatedBy(rotation);

            if (hasArt && !Tune.HandleOnTop)
                drawInfo.DrawDataCache.Add(new DrawData(handle.Value, position, null, light, rotation, grip, size, effects, 0));
            drawInfo.DrawDataCache.Add(new DrawData(bottom, hingeAt, null, light, rotation + open * side, hinge, size, effects, 0));
            drawInfo.DrawDataCache.Add(new DrawData(top, hingeAt, null, light, rotation - open * side, hinge, size, effects, 0));
            if (hasArt && Tune.HandleOnTop)
                drawInfo.DrawDataCache.Add(new DrawData(handle.Value, position, null, light, rotation, grip, size, effects, 0));
        }

        static Vector2 Mirror(Vector2 point, Texture2D texture, bool flip)
        {
            return flip ? new Vector2(texture.Width - point.X, point.Y) : point;
        }
    }
}