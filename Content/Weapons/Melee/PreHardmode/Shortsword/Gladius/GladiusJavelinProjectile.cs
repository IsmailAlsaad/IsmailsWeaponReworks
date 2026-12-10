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
    /// point, which stays its Center; ai[0] = a seed for its lean, ai[1] = how many times it has been told to stab again, ai[2] = which side of the player it came up on). One STAB CYCLE:
    /// wait buried (the first) or retract and pause underground (the later ones), RISE (the only damaging ticks, a line from the ground to
    /// its tip, every enemy once per stab, a flare riding the tip), SETTLE, then it stands PLANTED. While an enemy is near it starts a new
    /// cycle. After LifeTicks it SINKs away. It is drawn behind the tiles, so the ground hides its buried part. A cloth hangs from the shaft,
    /// drawn as one quad (ClothQuad), and the tip has its own highlight.
    /// MULTIPLAYER: the owner's client spawns it, deals its damage and decides when it stabs again (raises ai[1], netUpdate; no custom
    /// packets). Every machine plays the cycle from its own tick counter; the flares, highlight, cloth, sounds, dust and shake are visual
    /// only. Other machines find the hits with RemoteHitTracker and only show the sparks.
    /// </summary>
    public class GladiusJavelinProjectile : ModProjectile
    {
        // A placeholder so the mod loads; the real sprite is GladiusJavelin.png, or the vanilla Bone Javelin until it exists (see PreDraw).
        public override string Texture => "Terraria/Images/Item_" + ItemID.BoneJavelin;

        // Per-machine state: counters and visuals, never synced.
        int age;
        int cycle;          // the ai[1] this machine is playing
        int cycleAge;       // ticks since that stab cycle began
        int sinkAge = -1;   // -1 = not sinking yet
        FlareParticleSet tipFlare;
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

        int RiseStart => cycle == 0 ? GladiusTuning.FirstStabDelayTicks : GladiusTuning.RetractTicks + GladiusTuning.BuriedTicks;
        int RiseEnd => RiseStart + GladiusTuning.RiseTicks;
        int SettleEnd => RiseEnd + GladiusTuning.SettleTicks;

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
            Projectile.hide = GladiusTuning.DrawBehindTiles;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (GladiusTuning.DrawBehindTiles)
                behindNPCsAndTiles.Add(index);
        }

        public override void AI()
        {
            bool isOwner = Projectile.owner == Main.myPlayer;
            if (!started)
            {
                started = true;
                ground = Projectile.Center;
                Projectile.hide = GladiusTuning.DrawBehindTiles;   // DrawBehind is only asked for hidden projectiles
                float seed = (Projectile.ai[0] % 10000f) / 10000f;
                float side = Projectile.ai[2] < 0f ? -1f : 1f;
                tilt = MathHelper.ToRadians(GladiusTuning.TiltDeg) * (seed * 2f - 1f) + MathHelper.ToRadians(GladiusTuning.LeanDeg) * side;
                Pose();
                prevTip = tip;
                prevHitA = hitA;
                prevHitB = hitB;
                GladiusFx.SpawnSound(ground);
            }

            // Owner only: stab again when it has stood long enough, there is time left for the stab and an enemy is near.
            if (isOwner && sinkAge < 0 && cycleAge >= SettleEnd + GladiusTuning.RestabDelayTicks
                && age + GladiusTuning.RetractTicks + GladiusTuning.BuriedTicks + GladiusTuning.RiseTicks < GladiusTuning.LifeTicks
                && EnemyNearby())
            {
                Projectile.ai[1] += 1f;
                Projectile.netUpdate = true;
            }

            // Every machine: a new stab cycle begins.
            if ((int)Projectile.ai[1] != cycle)
            {
                cycle = (int)Projectile.ai[1];
                cycleAge = 0;
                sinkAge = -1;
                tipFlare = null;
                SegmentHit.ClearLocalImmunity(Projectile);
            }

            if (sinkAge < 0 && age >= GladiusTuning.LifeTicks && cycleAge >= SettleEnd)
                sinkAge = 0;
            if (sinkAge >= GladiusTuning.SinkTicks)
            {
                Projectile.Kill();
                return;
            }

            prevTip = tip;
            prevHitA = hitA;
            prevHitB = hitB;
            Pose();

            hitActive = sinkAge < 0 && cycleAge >= RiseStart && cycleAge <= RiseEnd;
            if (!Main.dedServ)
            {
                if (cycleAge < RiseStart)
                    GladiusFx.FlareTick(ground, cycleAge);
                if (cycleAge == RiseStart)
                {
                    GladiusFx.StabStart(ground, tip, cycle == 0 ? GladiusTuning.ShakeStrength : GladiusTuning.RestabShakeStrength);
                    tipFlare = GladiusFx.TipFlare(tip);
                }
                tipFlare?.MoveTo(tip);
                if (hitActive)
                    GladiusFx.RiseTick(tip, dir);
                if (!isOwner && hitActive)
                    (remoteHits ??= new RemoteHitTracker()).Update(Projectile, cycle, npc => FxHit(Contact.EntryPoint(hitA, hitB, npc.Hitbox)));
                if (cycleAge >= RiseStart && cycleAge < SettleEnd)
                    Lighting.AddLight(tip, 1f * 0.45f, 0.9f * 0.45f, 0.55f * 0.45f);
            }

            age++;
            cycleAge++;
            if (sinkAge >= 0)
                sinkAge++;
        }

        bool EnemyNearby()
        {
            float range = GladiusTuning.NearbyRange;
            float height = GladiusTuning.NearbyHeight;
            Rectangle zone = new Rectangle((int)(ground.X - range), (int)(ground.Y - height), (int)(range * 2f), (int)height);
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && (npc.CanBeChasedBy(Projectile) || npc.type == NPCID.TargetDummy) && npc.Hitbox.Intersects(zone))
                    return true;
            }
            return false;
        }

        // Where the javelin is this tick: visible, wobble, dir, tip.
        void Pose()
        {
            float planted = GladiusTuning.PlantedFraction;
            float peak = planted + GladiusTuning.Overshoot;
            float buried = -GladiusTuning.StartBuried;
            wobble = 0f;
            float retracted = MathHelper.Min(GladiusTuning.RetractedFraction, planted);

            if (sinkAge >= 0)
            {
                float s = (sinkAge + 1f) / Math.Max(1, GladiusTuning.SinkTicks);
                visible = MathHelper.Lerp(planted, buried, s * s);
            }
            else if (cycleAge < RiseStart)
            {
                float r = cycle == 0 ? 1f : MathHelper.Clamp((cycleAge + 1f) / Math.Max(1, GladiusTuning.RetractTicks), 0f, 1f);
                visible = cycle == 0 ? buried : MathHelper.Lerp(planted, retracted, r * r);
            }
            else if (cycleAge < RiseEnd)
            {
                float t = (cycleAge - RiseStart + 1f) / Math.Max(1, GladiusTuning.RiseTicks);
                float eased = 1f - (float)Math.Pow(1f - t, Math.Max(1f, GladiusTuning.RisePower));
                visible = MathHelper.Lerp(cycle == 0 ? buried : retracted, peak, eased);
            }
            else if (cycleAge < SettleEnd)
            {
                float u = (cycleAge - RiseEnd + 1f) / Math.Max(1, GladiusTuning.SettleTicks);
                float damp = (1f - u) * (1f - u);
                visible = planted + GladiusTuning.Overshoot * damp * (float)Math.Cos(u * MathHelper.Pi * 1.5f);
                wobble = MathHelper.ToRadians(GladiusTuning.WobbleDeg) * damp * (float)Math.Sin(u * MathHelper.TwoPi * GladiusTuning.WobbleCycles);
            }
            else
                visible = planted;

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
            if (GladiusTuning.JavelinHitFlare)
                GladiusFx.HitFlare(point);
            OreSwordFx.PlayHit(point, 0.5f, 0.6f, 0.2f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Main.dedServ || !started || visible <= 0f)
                return false;   // buried: nothing to draw

            GladiusArt art = ModContent.GetInstance<GladiusArt>();
            Texture2D sprite = art.Javelin();
            bool upright = sprite != null;   // GladiusJavelin.png points straight up; the Bone Javelin stand-in is a diagonal
            if (!upright)
            {
                Main.instance.LoadItem(ItemID.BoneJavelin);
                sprite = TextureAssets.Item[ItemID.BoneJavelin].Value;
            }

            float length = GladiusTuning.JavelinLength;
            lightColor = Lighting.GetColor((tip - dir * (length * 0.3f)).ToTileCoordinates());   // the Center is on the ground tile, which can be dark
            float fade = sinkAge < 0 ? 1f : MathHelper.Clamp(1f - sinkAge / (float)Math.Max(1, GladiusTuning.SinkTicks), 0f, 1f);
            lightColor *= fade;   // sprite and cloth fade out while it sinks
            float artLength = upright ? sprite.Height : (float)Math.Sqrt(sprite.Width * sprite.Width + sprite.Height * sprite.Height);
            float scale = length / Math.Max(1f, artLength);
            Vector2 butt = tip - dir * length;
            float rotation = dir.ToRotation() + (upright ? MathHelper.PiOver2 : -(float)Math.Atan2(-sprite.Height, sprite.Width));
            Main.EntitySpriteDraw(sprite, (tip + butt) * 0.5f - Main.screenPosition, null, lightColor, rotation, sprite.Size() * 0.5f, scale, SpriteEffects.None, 0);

            DrawCloth(art.Cloth(), lightColor, length);
            GladiusFx.DrawTipHighlight(art.JavelinHighlight(), tip, dir, scale, cycleAge - 1 - RiseStart, upright);
            return false;
        }

        // One quad hung from the shaft: its two top corners stay put on the javelin, its two bottom corners swing, so it looks like it flaps in the wind.
        void DrawCloth(Texture2D cloth, Color light, float length)
        {
            if (cloth == null)
                return;

            float size = GladiusTuning.ClothSize;
            int side = GladiusTuning.ClothSide >= 0 ? 1 : -1;
            Vector2 near = tip - dir * (length * GladiusTuning.ClothAnchor) - Vector2.Normalize(dir.RotatedBy(90f)) * 1.75f;   // tied to the shaft here
            float lean = (float)Math.Atan2(dir.X, -dir.Y);                     // the shaft's angle off straight up; the whole cloth turns with it
            Vector2 far = near + new Vector2(side * size, 0f).RotatedBy(lean); // the top edge stands square to the shaft

            // Strong while the javelin shoots up and just after, then it calms to a small flutter.
            float activity = cycleAge < RiseEnd ? 1f : MathHelper.Clamp(1f - (cycleAge - RiseEnd) / (float)Math.Max(1, GladiusTuning.SettleTicks * 2), 0f, 1f);
            float amplitude = MathHelper.Lerp(GladiusTuning.ClothIdleAmplitude, GladiusTuning.ClothStabAmplitude, activity);
            float drag = Math.Max(0f, prevTip.Y - tip.Y) * GladiusTuning.ClothDrag;   // the cloth lags below the shaft while it rises

            Vector2 nearBottom = near + BottomOffset(0f, GladiusTuning.ClothSpeed, amplitude * GladiusTuning.ClothNearAmplitude, side, size, drag).RotatedBy(lean);
            Vector2 farBottom = far + BottomOffset(GladiusTuning.ClothFarPhase, GladiusTuning.ClothSpeed * GladiusTuning.ClothFarSpeed, amplitude, side, size, drag).RotatedBy(lean);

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