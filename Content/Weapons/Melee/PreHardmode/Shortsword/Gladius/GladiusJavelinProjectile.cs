using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>
    /// The ground javelin every 10th Gladius stab calls up. Spawned at the ground surface under the enemy (its Center at spawn is the ground
    /// point; ai[0] = a seed for its lean). Timeline, all from the projectile's age: FLARE (a flare shines on the ground, the javelin waits
    /// buried), RISE (it shoots up out of the ground: the only damaging ticks, a line from the ground to its tip, every enemy once), SETTLE
    /// (it overshoots, bounces and wobbles to a stop), PLANTED (it stands there) and SINK (it goes back under). It is drawn behind the tiles,
    /// so the ground hides its buried part. A cloth hangs from the shaft, drawn as one quad whose top edge is fixed while its bottom two
    /// corners swing (ClothQuad), and the tip has its own highlight.
    /// MULTIPLAYER: the owner's client spawns it and deals its damage (a normal synced projectile; no custom packets). Every machine derives
    /// the same pose from its own age counter; the flare, highlight, cloth, sounds, dust and shake are visual only and never synced. Other
    /// machines find the hits with RemoteHitTracker and only show the sparks.
    /// </summary>
    public class GladiusJavelinProjectile : ModProjectile
    {
        // A placeholder so the mod loads; the real sprite is GladiusJavelin.png, or the vanilla Bone Javelin until it exists (see PreDraw).
        public override string Texture => "Terraria/Images/Item_" + ItemID.BoneJavelin;

        // Per-machine state: counters and visuals, never synced.
        int age;
        bool started;
        Vector2 ground;     // the surface point it comes out of
        float tilt;         // radians off straight up, from the seed
        float wobble;       // extra sway while settling
        float visible;      // fraction of the length above the ground (negative = buried)
        Vector2 dir;        // the shaft's world direction, pointing at the tip
        Vector2 tip;
        Vector2 prevTip;
        Vector2 hitA;
        Vector2 hitB;
        Vector2 prevHitA;
        Vector2 prevHitB;
        bool hitActive;
        RemoteHitTracker remoteHits;

        int FlareEnd => GladiusTuning.FlareTicks;
        int RiseEnd => FlareEnd + GladiusTuning.RiseTicks;
        int SettleEnd => RiseEnd + GladiusTuning.SettleTicks;
        int PlantedEnd => SettleEnd + GladiusTuning.PlantedTicks;
        int SinkEnd => PlantedEnd + GladiusTuning.SinkTicks;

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
            Projectile.timeLeft = 10000; // ended by the AI, never by this countdown
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // every enemy once
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (GladiusTuning.DrawBehindTiles)
                behindNPCsAndTiles.Add(index);
        }

        public override void AI()
        {
            if (!started)
            {
                started = true;
                ground = Projectile.Center;
                float seed = (Projectile.ai[0] % 10000f) / 10000f;
                tilt = MathHelper.ToRadians(GladiusTuning.TiltDeg) * (seed * 2f - 1f);
                Pose(0);
                prevTip = tip;
                prevHitA = hitA;
                prevHitB = hitB;
                if (!Main.dedServ)
                    GladiusFx.FlareStart(ground);
            }

            if (age >= SinkEnd)
            {
                Projectile.Kill();
                return;
            }

            prevTip = tip;
            prevHitA = hitA;
            prevHitB = hitB;
            Pose(age);
            Projectile.Center = Vector2.Lerp(ground, tip, 0.5f);
            bool IsOwner = Projectile.owner == Main.myPlayer;

            hitActive = age >= FlareEnd && age <= RiseEnd;
            if (!Main.dedServ)
            {
                if (age < FlareEnd)
                    GladiusFx.FlareTick(ground, age);
                if (age == FlareEnd)
                    GladiusFx.StabStart(ground, tip);
                if (hitActive)
                    GladiusFx.RiseTick(tip, dir);
                if (!IsOwner && hitActive)
                    (remoteHits ??= new RemoteHitTracker()).Update(Projectile, 0, npc => FxHit(Contact.EntryPoint(hitA, hitB, npc.Hitbox)));
                if (age >= FlareEnd && age < SettleEnd)
                    Lighting.AddLight(tip, 1f * 0.45f, 0.9f * 0.45f, 0.55f * 0.45f);
            }

            age++;
        }

        // Where the javelin is at 'a' ticks: visible, wobble, dir, tip.
        void Pose(int a)
        {
            float planted = GladiusTuning.PlantedFraction;
            float peak = planted + GladiusTuning.Overshoot;
            float buried = -GladiusTuning.StartBuried;
            wobble = 0f;

            if (a < FlareEnd)
                visible = buried;
            else if (a < RiseEnd)
            {
                float t = (a - FlareEnd + 1f) / Math.Max(1, GladiusTuning.RiseTicks);
                float eased = 1f - (float)Math.Pow(1f - t, Math.Max(1f, GladiusTuning.RisePower));
                visible = MathHelper.Lerp(buried, peak, eased);
            }
            else if (a < SettleEnd)
            {
                float u = (a - RiseEnd + 1f) / Math.Max(1, GladiusTuning.SettleTicks);
                float damp = (1f - u) * (1f - u);
                visible = planted + GladiusTuning.Overshoot * damp * (float)Math.Cos(u * MathHelper.Pi * 1.5f);
                wobble = MathHelper.ToRadians(GladiusTuning.WobbleDeg) * damp * (float)Math.Sin(u * MathHelper.TwoPi * GladiusTuning.WobbleCycles);
            }
            else if (a < PlantedEnd)
                visible = planted;
            else
            {
                float s = (a - PlantedEnd + 1f) / Math.Max(1, GladiusTuning.SinkTicks);
                visible = MathHelper.Lerp(planted, buried, s * s);
            }

            float angle = tilt + wobble;
            dir = new Vector2((float)Math.Sin(angle), -(float)Math.Cos(angle));
            tip = ground + dir * (visible * GladiusTuning.JavelinLength);
            hitA = visible > 0f ? ground : tip;   // the part above the ground is the hit line
            hitB = tip;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!hitActive)
                return false;
            return SegmentHit.Sweep(targetHitbox, prevHitA, prevHitB, hitA, hitB, GladiusTuning.JavelinHitWidth, 2);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X >= ground.X ? 1 : -1;   // knocked away from the javelin
        }

        // The owner's real hit.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FxHit(Contact.EntryPoint(hitA, hitB, target.Hitbox));
        }

        // Every machine, for every hit it sees.
        void FxHit(Vector2 point)
        {
            if (Main.dedServ)
                return;
            GladiusFx.HitFlare(point);
            OreSwordFx.PlayHit(point, 0.5f, 0.6f, 0.2f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Main.dedServ || !started || visible <= 0f)
                return false;   // buried: nothing to draw

            GladiusArt art = ModContent.GetInstance<GladiusArt>();
            Texture2D sprite = art.Javelin();
            if (sprite == null)
            {
                Main.instance.LoadItem(ItemID.BoneJavelin);
                sprite = TextureAssets.Item[ItemID.BoneJavelin].Value;
            }

            float length = GladiusTuning.JavelinLength;
            float diagonal = (float)Math.Sqrt(sprite.Width * sprite.Width + sprite.Height * sprite.Height);
            float scale = length / Math.Max(1f, diagonal);
            Vector2 butt = tip - dir * length;
            float rotation = dir.ToRotation() - (float)Math.Atan2(-sprite.Height, sprite.Width);   // the sprite's tip is its top-right corner
            Main.EntitySpriteDraw(sprite, (tip + butt) * 0.5f - Main.screenPosition, null, lightColor, rotation, sprite.Size() * 0.5f, scale, SpriteEffects.None, 0);

            DrawCloth(art.Cloth(), lightColor, length);
            GladiusFx.DrawTipHighlight(art.JavelinHighlight(), tip, dir, scale, age - FlareEnd);
            return false;
        }

        // One quad hung from the shaft: its two top corners stay put on the javelin, its two bottom corners swing, so it looks like it flaps in the wind.
        void DrawCloth(Texture2D cloth, Color light, float length)
        {
            if (cloth == null)
                return;

            float size = GladiusTuning.ClothSize;
            int side = GladiusTuning.ClothSide >= 0 ? 1 : -1;
            Vector2 near = tip - dir * (length * GladiusTuning.ClothAnchor);   // tied to the shaft here
            Vector2 far = near + new Vector2(side * size, 0f);                 // the top edge is level, reaching out from the shaft

            // Strong while the javelin shoots up and just after, then it calms to a small flutter.
            float activity = age < RiseEnd ? 1f : MathHelper.Clamp(1f - (age - RiseEnd) / (float)Math.Max(1, GladiusTuning.SettleTicks * 2), 0f, 1f);
            float amplitude = MathHelper.Lerp(GladiusTuning.ClothIdleAmplitude, GladiusTuning.ClothStabAmplitude, activity);
            float drag = Math.Max(0f, prevTip.Y - tip.Y) * GladiusTuning.ClothDrag;   // the cloth lags below the shaft while it rises

            Vector2 nearBottom = near + BottomOffset(0f, GladiusTuning.ClothSpeed, amplitude * GladiusTuning.ClothNearAmplitude, side, size, drag);
            Vector2 farBottom = far + BottomOffset(GladiusTuning.ClothFarPhase, GladiusTuning.ClothSpeed * GladiusTuning.ClothFarSpeed, amplitude, side, size, drag);

            Color color = light * (visible > 0f ? 1f : 0f);
            if (side > 0)
                ClothQuad.Draw(cloth, near, far, nearBottom, farBottom, color);
            else
                ClothQuad.Draw(cloth, far, near, farBottom, nearBottom, color);   // hanging off the left: the picture is mirrored
        }

        // Where a bottom corner is, relative to the top corner above it: it swings sideways with the wind and its drop shortens as it swings
        // (the cloth keeps its length), plus the drag below the shaft.
        Vector2 BottomOffset(float phase, float speed, float amplitude, int side, float size, float drag)
        {
            float t = age * speed;
            float wave = (float)(Math.Sin(t + phase) + 0.3 * Math.Sin(t * 2.2 + phase * 1.7));
            float dx = side * (GladiusTuning.ClothWindBias + amplitude * wave) * size;
            dx = MathHelper.Clamp(dx, -0.95f * size, 0.95f * size);
            float dy = (float)Math.Sqrt(size * size - dx * dx) + drag;
            return new Vector2(dx, dy);
        }
    }
}