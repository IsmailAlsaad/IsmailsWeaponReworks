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
        public const int Idle = 4;      // closed and waiting for a press (MB3)
        public const int Closing = 5;   // a charge was let go before it was full: the jaws lock slowly back shut (MB3)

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
        float flash;        // 1 at full charge, fading out
        float outline;      // 0..1, in while loaded
        int breath;         // ticks since full charge, drives the outline's breathing
        Asset<Texture2D> handle, topJaw, bottomJaw;
        bool requested;

        Player Owner => Main.player[Projectile.owner];
        public int State => (int)Projectile.ai[0];
        public float Aim => Projectile.ai[1];

        bool tileLaunched;  // this snap already found a tile (per machine, reset when a snap starts)

        public float OpenAngle => MathHelper.ToRadians(Tune.OpenAngleDeg);

        // 0 = shut, 1 = fully open (this machine's animation).
        public float OpenFraction => OpenAngle > 0f ? MathHelper.Clamp(open / OpenAngle, 0f, 1f) : 0f;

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
            Projectile.usesLocalNPCImmunity = true;   // every enemy once per snap (the local immunity is cleared when a snap starts)
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool ShouldUpdatePosition() => false;

        // Only the closing jaws hurt.
        public override bool? CanDamage() => State == Snapping;

        public override bool? CanCutTiles() => false;

        // Where the hinge and the two tips are in the world, for a given aim and opening.
        public void Jaws(Player owner, float aim, float opening, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip)
        {
            Wedge(owner, aim, opening, Tune.JawLength, Vector2.Zero, out hinge, out topTip, out bottomTip);
        }

        // The same for any blade length and a hinge shifted by 'offset' (X along the aim, Y across it): the hitboxes use their own lengths.
        public void Wedge(Player owner, float aim, float opening, float length, Vector2 offset, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip)
        {
            float size = Projectile.scale * Tune.DrawScale;
            Vector2 direction = HeldAim.ToWorldDirection(owner, aim);
            float side = owner.direction * owner.gravDir < 0f ? -1f : 1f;
            Vector2 across = direction.RotatedBy(MathHelper.PiOver2 * side);
            hinge = HeldSwordPose.HandWorld(owner, aim) + direction * Vector2.Distance(Tune.GripPoint, Tune.HingePoint) * size + (direction * offset.X + across * offset.Y) * size;
            topTip = hinge + direction.RotatedBy(-opening * side) * length * size;
            bottomTip = hinge + direction.RotatedBy(opening * side) * length * size;
        }

        // The wedge the closing jaws bite with.
        void BiteWedge(Player owner, float aim, float opening, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip)
        {
            Wedge(owner, aim, opening + MathHelper.ToRadians(Tune.BiteExtraDeg), Tune.BiteLengthPx, Tune.BiteOffsetPx, out hinge, out topTip, out bottomTip);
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
                case Idle:
                    open = MathHelper.Lerp(open, 0f, Tune.IdleEase);
                    if (open < 0.002f)
                        open = 0f;
                    break;
                case Closing:
                    float closeSpan = Math.Max(1f, Tune.CloseBackTicks * (OpenAngle > 0f ? openAtSnap / OpenAngle : 0f));
                    float closeT = MathHelper.Clamp(stateTicks / closeSpan, 0f, 1f);
                    open = openAtSnap * (1f - closeT * closeT * (3f - 2f * closeT));
                    if (entered)
                        MandibleBladeFx.Release(hinge);
                    if (stateTicks == (int)closeSpan && openAtSnap > 0.01f)
                        MandibleBladeFx.Lock(hinge);
                    break;
                case Loaded:
                    open = OpenAngle;
                    jitter = Main.rand.NextFloat(-1f, 1f) * MathHelper.ToRadians(Tune.LoadedJitterDeg);
                    if (entered)
                        MandibleBladeFx.Loaded(hinge);
                    break;
                case Snapping:
                    if (entered)
                    {
                        // A machine that joins or lags may never have seen it open.
                        openAtSnap = open > 0f ? open : OpenAngle;
                        MandibleBladeFx.SnapStart(hinge);
                        tileLaunched = false;
                        SegmentHit.ClearLocalImmunity(Projectile);
                        if (Projectile.owner == Main.myPlayer)
                            owner.GetModPlayer<MandibleBladePlayer>().BeginSnap();
                    }
                    float k = MathHelper.Clamp((stateTicks + 1) / (float)Math.Max(1, Tune.SnapTicks), 0f, 1f);
                    open = openAtSnap * (1f - k * k);
                    ProbeTiles(owner, aim);
                    break;
                case Shut:
                    float t = MathHelper.Clamp(stateTicks / (float)Math.Max(1, Tune.ShutBounceTicks), 0f, 1f);
                    open = MathHelper.ToRadians(Tune.ShutBounceDeg) * (float)Math.Sin(MathHelper.Pi * t) * (1f - t * 0.5f);
                    if (entered)
                    {
                        Jaws(owner, aim, 0f, out _, out Vector2 closedTip, out _);
                        MandibleBladeFx.Clack(closedTip, owner.Center, HeldAim.ToWorldDirection(owner, aim));
                    }
                    break;
            }

            // Full charge: a brief flash, then a breathing outline while it stays loaded. Every machine animates it from the state.
            if (entered && State == Loaded)
            {
                flash = 1f;
                breath = 0;
            }
            flash = Math.Max(0f, flash - 1f / Math.Max(1, Tune.FlashTicks));
            float fadeStep = 1f / Math.Max(1, Tune.OutlineFadeTicks);
            outline = State == Loaded ? Math.Min(1f, outline + fadeStep) : Math.Max(0f, outline - fadeStep);
            breath++;

            Projectile.Center = hinge;
            stateTicks++;
        }

        void Charge(Vector2 hinge, Vector2 topTip, Vector2 bottomTip)
        {
            // Resumes from where the jaws were (a released charge locks back slowly, pressing again picks it up).
            float chargeFrom = OpenAngle > 0f ? openAtSnap / OpenAngle : 0f;
            float span = Math.Max(1f, Tune.ChargeTicks * (1f - chargeFrom));
            float progress = MathHelper.Clamp(stateTicks / span, 0f, 1f);
            open = MathHelper.Lerp(openAtSnap, OpenAngle, progress * progress * (3f - 2f * progress));
            float charge = OpenFraction;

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
                MandibleBladeFx.Sand(Main.rand.NextBool() ? topTip : bottomTip,hinge);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // The blade itself is drawn by BehindHandLayer (AddBehindHandDrawData), over the body and under the hand.
            if (posed && Tune.ShowHitboxDebug)
                DrawHitboxes();
            return false;
        }

        // The magenta overlay: the touch lines (faint), the bite wedge (strong) and the tile probe lines (thin), all at the opening shown now.
        void DrawHitboxes()
        {
            Player owner = Owner;
            BiteWedge(owner, Aim, open, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip);
            DrawLine(hinge, topTip, Tune.BiteEdgeThicknessPx, 0.55f);
            DrawLine(hinge, bottomTip, Tune.BiteEdgeThicknessPx, 0.55f);
            DrawLine(topTip, bottomTip, Tune.BiteEdgeThicknessPx, 0.55f);

            Wedge(owner, Aim, open, Tune.TileProbeLengthPx, Vector2.Zero, out hinge, out topTip, out bottomTip);
            DrawLine(hinge + (topTip - hinge).SafeNormalize(Vector2.UnitX) * Tune.TileProbeStartPx, topTip, 2f, 0.9f);
            DrawLine(hinge + (bottomTip - hinge).SafeNormalize(Vector2.UnitX) * Tune.TileProbeStartPx, bottomTip, 2f, 0.9f);
        }

        static void DrawLine(Vector2 from, Vector2 to, float width, float alpha)
        {
            Vector2[] points = { from, to };
            PixelLine.Draw(points, new float[2], 2, 2f, t => Math.Max(2f, width), t => Color.Magenta * alpha);
        }

        // ---- Tiles: the blades against a solid tile when the jaws shut. Every machine finds it (the effects), only the owner is launched. ----
        void ProbeTiles(Player owner, float aim)
        {
            if (tileLaunched)
                return;
            Wedge(owner, aim, open, Tune.TileProbeLengthPx, Vector2.Zero, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip);
            Vector2 sum = Vector2.Zero;
            int hits = 0;
            ProbeBlade(hinge, topTip, ref sum, ref hits);
            ProbeBlade(hinge, bottomTip, ref sum, ref hits);
            if (hits == 0)
                return;

            tileLaunched = true;
            Vector2 contact = sum / hits;
            Vector2 away = hinge - contact;
            away = away.LengthSquared() < 1f ? -HeldAim.ToWorldDirection(owner, aim) : Vector2.Normalize(away);
            MandibleBladeFx.TileSnap(contact, away);
            if (Projectile.owner == Main.myPlayer)
                owner.GetModPlayer<MandibleBladePlayer>().Kick(away * Tune.TileLaunchSpeed + new Vector2(0f, -Tune.TileLaunchLift * owner.gravDir));
        }

        // The first solid tile along the blade from TileProbeStartPx outward (adds its point to 'sum').
        static void ProbeBlade(Vector2 hinge, Vector2 tip, ref Vector2 sum, ref int hits)
        {
            Vector2 along = (tip - hinge).SafeNormalize(Vector2.UnitX);
            float length = Vector2.Distance(hinge, tip);
            for (float d = Tune.TileProbeStartPx; d <= length; d += Math.Max(1f, Tune.TileProbeStepPx))
            {
                Vector2 point = hinge + along * d;
                if (!SolidAt(point))
                    continue;
                sum += point;
                hits++;
                return;
            }
        }

        static bool SolidAt(Vector2 point)
        {
            int x = (int)(point.X / 16f);
            int y = (int)(point.Y / 16f);
            if (!WorldGen.InWorld(x, y, 10))
                return false;
            Tile tile = Main.tile[x, y];
            return tile.HasTile && !tile.IsActuated && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType];
        }

        // ---- The bite: everything inside the wedge (and on the blades) takes the hit. ----
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (State != Snapping)
                return false;
            BiteWedge(Owner, Aim, open, out Vector2 hinge, out Vector2 topTip, out Vector2 bottomTip);
            Rectangle box = targetHitbox;
            int padding = (int)Tune.BitePaddingPx;
            box.Inflate(padding, padding);
            float thickness = Tune.BiteEdgeThicknessPx;
            if (SegmentHit.Overlaps(box, hinge, topTip, thickness) || SegmentHit.Overlaps(box, hinge, bottomTip, thickness) || SegmentHit.Overlaps(box, topTip, bottomTip, thickness))
                return true;
            // A box that sits entirely inside the wedge touches none of its edges: its center is inside.
            return InTriangle(box.Center.ToVector2(), hinge, topTip, bottomTip);
        }

        static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Side(p, a, b);
            float d2 = Side(p, b, c);
            float d3 = Side(p, c, a);
            bool negative = d1 < 0f || d2 < 0f || d3 < 0f;
            bool positive = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(negative && positive);
        }

        static float Side(Vector2 p, Vector2 a, Vector2 b)
        {
            return (p.X - b.X) * (a.Y - b.Y) - (a.X - b.X) * (p.Y - b.Y);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Tune.DamageMultiplier;
            modifiers.Knockback *= 0f;   // the fling moves it (ThrownNPC), vanilla knockback would fight it
            modifiers.HitDirectionOverride = HeldAim.ToWorldDirection(Owner, Aim).X >= 0f ? 1 : -1;
        }

        // Owner's client only (vanilla runs OnHitNPC there). Flings what can be flung, recoils the player, and tells the other machines.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player owner = Owner;
            Vector2 direction = HeldAim.ToWorldDirection(owner, Aim);
            Vector2 point = Contact.EntryPoint(Projectile.Center, target.Center, target.Hitbox);

            // Bosses, knockback immune enemies, worm segments and the dead are bitten but not flung.
            bool movable = target.life > 0 && !target.boss && !target.immortal && target.knockBackResist > 0f && target.realLife < 0;
            Vector2 velocity = Vector2.Zero;
            if (movable)
            {
                float resist = MathHelper.Lerp(Tune.FlingResistFloor, 1f, MathHelper.Clamp(target.knockBackResist, 0f, 1f));
                velocity = direction * Tune.FlingSpeed * resist + new Vector2(0f, -Tune.FlingLift * owner.gravDir);
            }

            MandibleBladeNet.Bite(owner, target, point, velocity, Projectile.damage);
            owner.GetModPlayer<MandibleBladePlayer>().Bitten(-direction * Tune.RecoilSpeed);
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

            // The parts, back to front: (texture, position, rotation, pivot).
            (Texture2D texture, Vector2 at, float turn, Vector2 pivot)[] parts = new (Texture2D, Vector2, float, Vector2)[3];
            int count = 0;
            if (hasArt && !Tune.HandleOnTop)
                parts[count++] = (handle.Value, position, rotation, grip);
            parts[count++] = (bottom, hingeAt, rotation + open * side, hinge);
            parts[count++] = (top, hingeAt, rotation - open * side, hinge);
            if (hasArt && Tune.HandleOnTop)
                parts[count++] = (handle.Value, position, rotation, grip);

            // The orange outline behind everything: each part's silhouette shifted in the eight directions, breathing in and out.
            if (outline > 0.01f)
            {
                int width = (int)Math.Round(PixelOutline.Pulse(breath, Tune.OutlineBreathTicks, Tune.OutlineWidthMin, Tune.OutlineWidthMax));
                Color tint = Tune.OutlineColor * (outline * PixelOutline.Pulse(breath, Tune.OutlineBreathTicks, Tune.OutlineAlphaMin, 1f));
                for (int p = 0; p < count; p++)
                {
                    Texture2D shape = SpriteSilhouette.Of(parts[p].texture);
                    if (shape == null)
                        continue;
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                            if (dx != 0 || dy != 0)
                                drawInfo.DrawDataCache.Add(new DrawData(shape, parts[p].at + new Vector2(dx, dy) * width, null, tint, parts[p].turn, parts[p].pivot, size, effects, 0));
                }
            }

            for (int p = 0; p < count; p++)
                drawInfo.DrawDataCache.Add(new DrawData(parts[p].texture, parts[p].at, null, light, parts[p].turn, parts[p].pivot, size, effects, 0));

            // The flash on top: the silhouettes in whitish yellow, fading fast.
            if (flash > 0.01f)
            {
                Color glow = Tune.FlashColor * (flash * Tune.FlashStrength);
                for (int p = 0; p < count; p++)
                {
                    Texture2D shape = SpriteSilhouette.Of(parts[p].texture);
                    if (shape != null)
                        drawInfo.DrawDataCache.Add(new DrawData(shape, parts[p].at, null, glow, parts[p].turn, parts[p].pivot, size, effects, 0));
                }
            }
        }

        static Vector2 Mirror(Vector2 point, Texture2D texture, bool flip)
        {
            return flip ? new Vector2(texture.Width - point.X, point.Y) : point;
        }
    }
}