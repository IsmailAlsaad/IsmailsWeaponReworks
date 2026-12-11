using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    public enum SparkTileMode { Pass, Die, Bounce, Stick }

    /// <summary>One flying particle. Plain data: its style moves and colors it.</summary>
    public class Spark
    {
        public SparkStyle Style;
        public Vector2 Position;
        public Vector2 Velocity;
        public float Rotation;      // the direction it faces (radians, 0 = right)
        public float Spin;          // only used when the style does not face its velocity
        public float Size;          // random size multiplier picked at spawn
        public int Age;
        public int Life;
        public Color Color;
        public string TexturePath;
        public bool Stuck;
        public bool Dead;           // no longer drawn; kept only while its trail drains
        public readonly List<Vector2> History = new List<Vector2>();

        public float Progress => MathHelper.Clamp(Age / (float)Life, 0f, 1f);
    }

    /// <summary>
    /// How sparks look and move. Subclass once per look and read the weapon's Tuning in the overrides, so hot reload works.
    /// Lengths are world pixels, speeds pixels per tick, 'life' runs from 0 (born) to 1 (gone). Textures point UPWARD.
    /// </summary>
    public abstract class SparkStyle
    {
        public virtual string TexturePath => "IsmailsWeaponReworks/Assets/Effects/LineParticle";

        // ---- size and look ----
        public virtual float Length => 10f;          // the texture is scaled to this length (its proportions are kept), whatever the PNG's size
        public virtual float Thickness => 1f;        // extra width multiplier
        public virtual float SizeVariation => 0.25f;
        public virtual float Anchor => 0.5f;         // which part of the texture sits on the position: 0 = the front end, 0.5 = the middle, 1 = the back end
        public virtual float Opacity => 1f;
        public virtual bool Additive => true;        // glow: black adds nothing
        public virtual float CoreScale => 0f;        // above 0: a second, smaller copy on top (a hot core)
        public virtual Color CoreColor => Color.White;
        public virtual float Light => 0f;
        public virtual bool DrawInFront => true;     // true: over enemies, projectiles and players; false: behind them

        // ---- facing and stretch ----
        public virtual bool FaceVelocity => true;
        public virtual float SpinMax => 0.2f;        // only when FaceVelocity is false
        public virtual bool Stretch => false;        // length follows speed
        public virtual float StretchPerSpeed => 0.2f;
        public virtual float MinStretch => 0.5f;
        public virtual float MaxStretch => 2.5f;

        // ---- life and motion ----
        public virtual int LifeTicks => 24;
        public virtual float LifeVariation => 0.3f;
        public virtual float Gravity => 0f;
        public virtual float Drag => 1f;             // velocity kept per tick
        public virtual float MaxFallSpeed => 16f;
        public virtual SparkTileMode TileMode => SparkTileMode.Pass;
        public virtual float Bounciness => 0.5f;

        // ---- trail (a pixel line behind the spark) ----
        public virtual int TrailTicks => 0;          // 0 = no trail
        public virtual float TrailGrid => 2f;
        public virtual float TrailWidth(float along) => 2f * (1f - along);                 // along: 0 at the spark, 1 at the tail
        public virtual Color TrailColor(Color color, float along) => color * (1f - along); // gets the spark's current color

        public virtual float ScaleOverLife(float life) => 1f - life * life;
        public virtual Color ColorOverLife(Color color, float life) => color;

        // ---- hooks ----
        public virtual void Update(Spark spark) { }  // every tick: homing, swirls, shedding dust
        public virtual void OnDeath(Spark spark) { } // once: pop, split
    }

    /// <summary>
    /// The shared flying particle system. Spawn and forget: it ticks, draws and removes every spark itself.
    /// Visual only and never synced: call it on every machine that should see the effect (hit hooks run on the attacker only).
    /// Spawn&lt;MyStyle&gt;(position, velocity, color) or Burst&lt;MyStyle&gt;(...); pass 'texture' (asset path without .png) to
    /// use another sprite for that call. A missing PNG draws a plain streak.
    /// </summary>
    public class Sparks : ModSystem
    {
        readonly List<Spark> sparks = new List<Spark>();
        readonly Dictionary<Type, SparkStyle> styles = new Dictionary<Type, SparkStyle>();
        readonly Dictionary<string, PremultipliedTexture> textures = new Dictionary<string, PremultipliedTexture>();
        Vector2[] points = new Vector2[32];
        float[] along = new float[32];

        static int MaxSparks => 600;

        static SparkStyle StyleOf<T>() where T : SparkStyle, new()
        {
            Sparks system = ModContent.GetInstance<Sparks>();
            if (!system.styles.TryGetValue(typeof(T), out SparkStyle style))
                system.styles[typeof(T)] = style = new T();
            return style;
        }

        public static Spark Spawn<T>(Vector2 position, Vector2 velocity, Color color, string texture = null) where T : SparkStyle, new()
        {
            return Spawn(StyleOf<T>(), position, velocity, color, texture);
        }

        /// <summary>'direction' is the middle of the cone, 'spread' its full angle in radians (TwoPi = every direction).</summary>
        public static void Burst<T>(Vector2 position, Vector2 direction, float spread, int count, float minSpeed, float maxSpeed, Color color, string texture = null) where T : SparkStyle, new()
        {
            if (Main.dedServ)
                return;
            SparkStyle style = StyleOf<T>();
            float middle = direction.ToRotation();
            for (int i = 0; i < count; i++)
            {
                float angle = middle + Main.rand.NextFloat(-0.5f, 0.5f) * spread;
                Spawn(style, position, angle.ToRotationVector2() * Main.rand.NextFloat(minSpeed, maxSpeed), color, texture);
            }
        }

        /// <summary>Returns the spark so a caller can adjust it, or null on a server.</summary>
        public static Spark Spawn(SparkStyle style, Vector2 position, Vector2 velocity, Color color, string texture = null)
        {
            if (Main.dedServ || style == null)
                return null;

            Sparks system = ModContent.GetInstance<Sparks>();
            Spark spark = new Spark
            {
                Style = style,
                Position = position,
                Velocity = velocity,
                Rotation = style.FaceVelocity ? velocity.ToRotation() : Main.rand.NextFloat(MathHelper.TwoPi),
                Spin = Main.rand.NextFloat(-style.SpinMax, style.SpinMax),
                Size = 1f + Main.rand.NextFloat(-style.SizeVariation, style.SizeVariation),
                Life = Math.Max(1, (int)(style.LifeTicks * (1f + Main.rand.NextFloat(-style.LifeVariation, style.LifeVariation)))),
                Color = color,
                TexturePath = texture ?? style.TexturePath
            };
            if (style.TrailTicks > 0)
                spark.History.Add(position);
            system.sparks.Add(spark);
            if (system.sparks.Count > MaxSparks)
                system.sparks.RemoveAt(0);
            return spark;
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
            sparks.Clear();
            styles.Clear();
            foreach (PremultipliedTexture texture in textures.Values)
                texture.Dispose();
            textures.Clear();
        }

        public override void OnWorldUnload() => sparks.Clear();

        public override void PostUpdateEverything()
        {
            if (Main.dedServ || Main.gameMenu || Main.gamePaused)
                return;

            for (int i = sparks.Count - 1; i >= 0; i--)
            {
                Spark spark = sparks[i];
                if (spark.Dead)
                {
                    // the trail catches up with where the spark ended
                    spark.History.RemoveAt(0);
                    if (spark.History.Count < 2)
                        sparks.RemoveAt(i);
                    continue;
                }

                Tick(spark);
                if (!spark.Dead)
                    continue;
                spark.Style.OnDeath(spark);
                if (spark.History.Count < 2)
                    sparks.Remove(spark);
            }
        }

        static void Tick(Spark spark)
        {
            SparkStyle style = spark.Style;
            spark.Age++;

            if (!spark.Stuck)
            {
                spark.Velocity *= style.Drag;
                spark.Velocity.Y = Math.Min(spark.Velocity.Y + style.Gravity, style.MaxFallSpeed);
                Move(spark);
                if (!style.FaceVelocity)
                    spark.Rotation += spark.Spin;
                else if (spark.Velocity.LengthSquared() > 0.01f)
                    spark.Rotation = spark.Velocity.ToRotation();
            }
            style.Update(spark);

            if (style.TrailTicks > 0)
            {
                spark.History.Add(spark.Position);
                while (spark.History.Count > style.TrailTicks + 1)
                    spark.History.RemoveAt(0);
            }

            if (style.Light > 0f)
                Lighting.AddLight(spark.Position, spark.Color.ToVector3() * (style.Light * (1f - spark.Progress)));

            if (spark.Age >= spark.Life)
                spark.Dead = true;
        }

        // Moves in small steps so a fast spark does not skip through a block.
        static void Move(Spark spark)
        {
            SparkTileMode mode = spark.Style.TileMode;
            if (mode == SparkTileMode.Pass || Solid(spark.Position))
            {
                spark.Position += spark.Velocity;
                return;
            }

            int steps = Math.Max(1, (int)Math.Ceiling(spark.Velocity.Length() / 8f));
            for (int s = 0; s < steps; s++)
            {
                Vector2 step = spark.Velocity / steps;
                if (!Solid(spark.Position + step))
                {
                    spark.Position += step;
                    continue;
                }

                if (mode == SparkTileMode.Die)
                    spark.Dead = true;
                else if (mode == SparkTileMode.Stick)
                {
                    spark.Stuck = true;
                    spark.Velocity = Vector2.Zero;
                }
                else
                {
                    bool hitX = Solid(spark.Position + new Vector2(step.X, 0f));
                    bool hitY = Solid(spark.Position + new Vector2(0f, step.Y));
                    if (hitX || !hitY)
                        spark.Velocity.X *= -spark.Style.Bounciness;
                    if (hitY || !hitX)
                        spark.Velocity.Y *= -spark.Style.Bounciness;
                }
                return;
            }
        }

        static bool Solid(Vector2 position) => Collision.SolidCollision(position - Vector2.One, 2, 2);

        public override void PostDrawTiles() => DrawLayer(false);

        void DrawFront(On_Main.orig_DrawDust orig, Main self)
        {
            orig(self);
            DrawLayer(true);
        }

        void DrawLayer(bool front)
        {
            if (Main.gameMenu || !sparks.Exists(s => s.Style.DrawInFront == front))
                return;

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            for (int i = 0; i < sparks.Count; i++)
                if (sparks[i].Style.DrawInFront == front)
                    DrawSpark(sparks[i]);
            Main.spriteBatch.End();
        }

        void DrawSpark(Spark spark)
        {
            SparkStyle style = spark.Style;
            float life = spark.Progress;
            Color color = style.ColorOverLife(spark.Color, life) * style.Opacity;
            if (style.Additive)
                color.A = 0;

            DrawTrail(spark, color);
            if (spark.Dead)
                return;

            float size = spark.Size * style.ScaleOverLife(life);
            if (size <= 0.01f)
                return;

            float stretch = style.Stretch
                ? MathHelper.Clamp(spark.Velocity.Length() * style.StretchPerSpeed, style.MinStretch, style.MaxStretch)
                : 1f;

            if (!textures.TryGetValue(spark.TexturePath, out PremultipliedTexture entry))
                textures[spark.TexturePath] = entry = new PremultipliedTexture(spark.TexturePath, spark.TexturePath);
            Texture2D texture = entry.Texture();

            Rectangle source;
            Vector2 scale;
            if (texture != null)
            {
                source = texture.Bounds;
                float fit = style.Length * size / texture.Height;
                scale = new Vector2(fit * style.Thickness, fit * stretch);
            }
            else
            {
                texture = TextureAssets.MagicPixel.Value;
                source = new Rectangle(0, 0, 1, 1);
                scale = new Vector2(2f * style.Thickness * size, style.Length * size * stretch);
            }

            Vector2 origin = new Vector2(source.Width * 0.5f, source.Height * style.Anchor);
            Vector2 position = spark.Position - Main.screenPosition;
            float rotation = spark.Rotation + MathHelper.PiOver2; // the art points up
            Main.spriteBatch.Draw(texture, position, source, color, rotation, origin, scale, SpriteEffects.None, 0f);

            if (style.CoreScale > 0f)
            {
                Color core = style.CoreColor * (style.Opacity * (1f - life));
                if (style.Additive)
                    core.A = 0;
                Main.spriteBatch.Draw(texture, position, source, core, rotation, origin, scale * style.CoreScale, SpriteEffects.None, 0f);
            }
        }

        void DrawTrail(Spark spark, Color color)
        {
            int count = spark.History.Count;
            if (count < 2)
                return;
            if (points.Length < count)
            {
                points = new Vector2[count + 16];
                along = new float[count + 16];
            }
            // newest first: along is 0 at the spark
            for (int i = 0; i < count; i++)
            {
                points[i] = spark.History[count - 1 - i];
                along[i] = i / (float)(count - 1);
            }
            SparkStyle style = spark.Style;
            PixelLine.Draw(points, along, count, style.TrailGrid, style.TrailWidth, a => style.TrailColor(color, a));
        }
    }
}