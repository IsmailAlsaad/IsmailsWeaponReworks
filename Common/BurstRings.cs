using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>One flying ring. Plain data: its style moves and colors it.</summary>
    public class BurstRing
    {
        public BurstRingStyle Style;
        public Vector2 Position;
        public Vector2 Velocity;
        public float Rotation;      // the direction it points (radians, 0 = right), the art's "pointing right" turned to the flight direction
        public float SizeScale = 1f;   // a caller can make one ring bigger or smaller right after Spawn
        public float Size;          // random size multiplier picked at spawn
        public int Age;
        public int Life;
        public Color Color;
        public string TexturePath;

        public float Progress => MathHelper.Clamp(Age / (float)Life, 0f, 1f);

        // The ring's height (across its flight) in world px right now: what is drawn, and what a weapon that gives it a hitbox tests.
        public float CurrentSize => MathHelper.Lerp(Style.StartSize, Style.EndSize, 1f - (float)Math.Pow(1f - Progress, Math.Max(0.1f, Style.ExpandPower))) * SizeScale * Size;
    }

    /// <summary>
    /// How burst rings look and move. Subclass once per use and override only what differs (read the weapon's Tuning in the overrides, so hot reload
    /// works); the defaults here are a plain air burst. The art is a half ring squished to look 3D and it POINTS RIGHT in the PNG: the ring is turned
    /// to its flight direction. Sizes are world pixels, speeds pixels per tick, 'life' runs from 0 (born) to 1 (gone).
    /// </summary>
    public abstract class BurstRingStyle
    {
        public virtual string TexturePath => "IsmailsWeaponReworks/Assets/Effects/HalfRingAirBurst";

        // ---- size ----
        public virtual float StartSize => 12f;        // the texture's HEIGHT (across the flight) scaled to this at birth; its proportions are kept, whatever the PNG's size
        public virtual float EndSize => 48f;          // ... and at the end of its life
        public virtual float ExpandPower => 2f;       // 1 = steady growth, 2 = fast first then slowing, 3 = even more so
        public virtual Vector2 Stretch => Vector2.One;   // extra stretch: X along the flight, Y across
        public virtual float SizeVariation => 0.1f;
        public virtual Vector2 Anchor => new Vector2(0.5f, 0.5f);   // which point of the texture sits on the position (0..1 on each axis)
        public virtual float RotationOffset => 0f;    // turns the art if it does not point right

        // ---- life and motion ----
        public virtual int LifeTicks => 18;
        public virtual float LifeVariation => 0.15f;
        public virtual float Speed => 8f;             // the first speed along the direction
        public virtual float SpeedVariation => 0.15f;
        public virtual float Drag => 0.88f;           // velocity kept per tick (the deceleration)

        // ---- look ----
        public virtual float Opacity => 1f;
        public virtual float FadeInFraction => 0.1f;  // fraction of its life it takes to fade in (0 = at once)
        public virtual float FadePower => 1.5f;       // it fades out as (1 - life) to this power: 1 = linear, higher = stays bright longer
        public virtual bool Additive => true;         // glow: black adds nothing
        public virtual bool PointSampling => true;    // crisp pixels (false = smoothed)
        public virtual bool DrawInFront => true;      // true: over enemies, projectiles and players; false: behind them
        public virtual float Light => 0f;
        public virtual Color ColorOverLife(Color color, float life) => color;

        // ---- hook ----
        public virtual void Update(BurstRing ring) { }   // every tick
    }

    /// <summary>The plain look, for a weapon that needs no style of its own: BurstRings.Spawn&lt;DefaultBurstRingStyle&gt;(...).</summary>
    public class DefaultBurstRingStyle : BurstRingStyle { }

    /// <summary>
    /// The shared burst ring system (squished half rings that expand, fly off in a direction while slowing down, and fade). Spawn and forget: it ticks,
    /// draws and removes every ring itself. Visual only and never synced: call it on every machine that should see the effect.
    /// BurstRings.Spawn&lt;MyStyle&gt;(position, direction, color); pass 'speed' or 'texture' (asset path without .png) to change them for that call.
    /// A missing PNG draws a plain dotted arc. Default art: Assets/Effects/HalfRingAirBurst.png, pointing right.
    /// </summary>
    public class BurstRings : ModSystem
    {
        readonly List<BurstRing> rings = new List<BurstRing>();
        readonly Dictionary<Type, BurstRingStyle> styles = new Dictionary<Type, BurstRingStyle>();
        readonly Dictionary<string, PremultipliedTexture> textures = new Dictionary<string, PremultipliedTexture>();

        static int MaxRings => 150;

        static BurstRingStyle StyleOf<T>() where T : BurstRingStyle, new()
        {
            BurstRings system = ModContent.GetInstance<BurstRings>();
            if (!system.styles.TryGetValue(typeof(T), out BurstRingStyle style))
                system.styles[typeof(T)] = style = new T();
            return style;
        }

        /// <summary>'direction' is where the ring flies (any length, it is normalized); 'speed' replaces the style's. Returns the ring so a caller can adjust it, or null on a server.</summary>
        public static BurstRing Spawn<T>(Vector2 position, Vector2 direction, Color color, float? speed = null, string texture = null) where T : BurstRingStyle, new()
        {
            return Spawn(StyleOf<T>(), position, direction, color, speed, texture);
        }

        public static BurstRing Spawn(BurstRingStyle style, Vector2 position, Vector2 direction, Color color, float? speed = null, string texture = null)
        {
            if (Main.dedServ || style == null)
                return null;

            direction = direction.SafeNormalize(Vector2.UnitX);
            float launch = speed ?? style.Speed * (1f + Main.rand.NextFloat(-style.SpeedVariation, style.SpeedVariation));
            BurstRing ring = new BurstRing
            {
                Style = style,
                Position = position,
                Velocity = direction * launch,
                Rotation = direction.ToRotation() + style.RotationOffset,
                Size = 1f + Main.rand.NextFloat(-style.SizeVariation, style.SizeVariation),
                Life = Math.Max(1, (int)(style.LifeTicks * (1f + Main.rand.NextFloat(-style.LifeVariation, style.LifeVariation)))),
                Color = color,
                TexturePath = texture ?? style.TexturePath
            };

            BurstRings system = ModContent.GetInstance<BurstRings>();
            system.rings.Add(ring);
            if (system.rings.Count > MaxRings)
                system.rings.RemoveAt(0);
            return ring;
        }

        public override void Load()
        {
            if (!Main.dedServ)
                On_Main.DrawDust += DrawFront;
        }

        public override void Unload()
        {
            if (!Main.dedServ)
                On_Main.DrawDust -= DrawFront;
            rings.Clear();
            styles.Clear();
            foreach (PremultipliedTexture texture in textures.Values)
                texture.Dispose();
            textures.Clear();
        }

        public override void OnWorldUnload() => rings.Clear();

        public override void PostUpdateEverything()
        {
            if (Main.dedServ || Main.gameMenu || Main.gamePaused)
                return;

            for (int i = rings.Count - 1; i >= 0; i--)
            {
                BurstRing ring = rings[i];
                BurstRingStyle style = ring.Style;
                ring.Age++;
                ring.Velocity *= style.Drag;
                ring.Position += ring.Velocity;
                style.Update(ring);
                if (style.Light > 0f)
                    Lighting.AddLight(ring.Position, ring.Color.ToVector3() * (style.Light * (1f - ring.Progress)));
                if (ring.Age >= ring.Life)
                    rings.RemoveAt(i);
            }
        }

        public override void PostDrawTiles() => DrawLayer(false);

        void DrawFront(On_Main.orig_DrawDust orig, Main self)
        {
            orig(self);
            DrawLayer(true);
        }

        void DrawLayer(bool front)
        {
            if (Main.gameMenu || rings.Count == 0)
                return;

            for (int pass = 0; pass < 2; pass++)
            {
                bool point = pass == 0;
                if (!rings.Exists(r => r.Style.DrawInFront == front && r.Style.PointSampling == point))
                    continue;
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, point ? SamplerState.PointClamp : SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
                for (int i = 0; i < rings.Count; i++)
                    if (rings[i].Style.DrawInFront == front && rings[i].Style.PointSampling == point)
                        DrawRing(rings[i]);
                Main.spriteBatch.End();
            }
        }

        void DrawRing(BurstRing ring)
        {
            BurstRingStyle style = ring.Style;
            float life = ring.Progress;
            float size = ring.CurrentSize;
            if (size <= 0.01f)
                return;

            float fadeIn = style.FadeInFraction > 0f ? MathHelper.Clamp(life / style.FadeInFraction, 0f, 1f) : 1f;
            float alpha = fadeIn * (float)Math.Pow(1f - life, Math.Max(0.1f, style.FadePower)) * style.Opacity;
            Color color = style.ColorOverLife(ring.Color, life) * alpha;
            if (style.Additive)
                color.A = 0;

            if (!textures.TryGetValue(ring.TexturePath, out PremultipliedTexture entry))
                textures[ring.TexturePath] = entry = new PremultipliedTexture(ring.TexturePath, ring.TexturePath);
            Texture2D texture = entry.Texture();
            Vector2 position = ring.Position - Main.screenPosition;

            if (texture != null)
            {
                float fit = size / texture.Height;
                Vector2 scale = new Vector2(fit * style.Stretch.X, fit * style.Stretch.Y);
                Vector2 origin = new Vector2(texture.Width * style.Anchor.X, texture.Height * style.Anchor.Y);
                Main.spriteBatch.Draw(texture, position, null, color, ring.Rotation, origin, scale, SpriteEffects.None, 0f);
                return;
            }

            // No PNG yet: a dotted arc bulging forward, squished the same way.
            const int dots = 9;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            for (int i = 0; i < dots; i++)
            {
                float angle = MathHelper.Lerp(-1.2f, 1.2f, i / (float)(dots - 1));
                Vector2 local = new Vector2((float)Math.Cos(angle) * size * 0.25f * style.Stretch.X, (float)Math.Sin(angle) * size * 0.5f * style.Stretch.Y);
                Main.spriteBatch.Draw(pixel, position + local.RotatedBy(ring.Rotation), new Rectangle(0, 0, 1, 1), color, ring.Rotation, new Vector2(0.5f), new Vector2(2f, 2f), SpriteEffects.None, 0f);
            }
        }
    }
}