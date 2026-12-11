using Microsoft.Xna.Framework;
using Terraria;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>The numbers of the hot metal sparks, shared by every weapon that uses them (Assets/Effects/LineParticle.png).</summary>
    public static class MetalSparkTuning
    {
        public static int SparkCount => 4;
        public static float SparkMinSpeed => 3f;
        public static float SparkMaxSpeed => 9f;
        public static float SparkSpreadDegrees => 120f;
        public static float SparkUpBias => 0.35f;       // tips the spray upward
        public static float SparkLength => 10f;         // world pixels, before stretching
        public static float SparkThickness => 1f;
        public static int SparkLifeTicks => 22;
        public static float SparkGravity => 0.3f;
        public static float SparkDrag => 0.96f;
        public static float SparkStretchPerSpeed => 0.22f;
        public static float SparkBounciness => 0.5f;
        public static float SparkLight => 0.15f;
        public static Color SparkStartColor => new Color(255, 250, 220);
        public static Color SparkHotColor => new Color(255, 170, 50);
        public static Color SparkEndColor => new Color(170, 40, 10);
        public static float SparkMetalTint => 0.2f;     // 0 = pure orange, 1 = the metal's color
    }

    /// <summary>The hot metal-on-metal sparks thrown out of the hit flare: white hot, then the spawn color, then a dying red.</summary>
    public class MetalSparkStyle : SparkStyle
    {
        public override float Length => MetalSparkTuning.SparkLength;
        public override float Thickness => MetalSparkTuning.SparkThickness;
        public override int LifeTicks => MetalSparkTuning.SparkLifeTicks;
        public override float Gravity => MetalSparkTuning.SparkGravity;
        public override float Drag => MetalSparkTuning.SparkDrag;
        public override bool Stretch => true;
        public override float StretchPerSpeed => MetalSparkTuning.SparkStretchPerSpeed;
        public override SparkTileMode TileMode => SparkTileMode.Bounce;
        public override float Bounciness => MetalSparkTuning.SparkBounciness;
        public override float Light => MetalSparkTuning.SparkLight;

        public override Color ColorOverLife(Color color, float life)
        {
            return life < 0.3f
                ? Color.Lerp(MetalSparkTuning.SparkStartColor, color, life / 0.3f)
                : Color.Lerp(color, MetalSparkTuning.SparkEndColor, (life - 0.3f) / 0.7f);
        }
    }

    /// <summary>Metal on metal sparks sprayed from a hit, away from the attacker. Visual only: call it on every machine that sees the hit.</summary>
    public static class MetalSparks
    {
        public static void Burst(Vector2 contact, Vector2 attacker, Color metal, int count = -1)
        {
            if(count == -1)
            {
                count = MetalSparkTuning.SparkCount;
            }

            Vector2 away = (contact - attacker).SafeNormalize(Vector2.UnitX);
            away.Y -= MetalSparkTuning.SparkUpBias;
            Sparks.Burst<MetalSparkStyle>(contact, away, MathHelper.ToRadians(MetalSparkTuning.SparkSpreadDegrees), count,
                MetalSparkTuning.SparkMinSpeed, MetalSparkTuning.SparkMaxSpeed, Color.Lerp(MetalSparkTuning.SparkHotColor, metal, MetalSparkTuning.SparkMetalTint));
        }
    }
}