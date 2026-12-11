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
        public static float SparkStartWhite => 0.5f;    // how white a new spark is: 0 = the flare's color, 1 = white
        public static float SparkEndShade => 0.4f;      // brightness of a dying spark: 0 = black, 1 = the flare's color
    }

    /// <summary>The hot metal-on-metal sparks thrown out of the hit flare: bright, then the spawn color, then a darker shade of it.</summary>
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
            Color start = Color.Lerp(color, Color.White, MetalSparkTuning.SparkStartWhite);
            Color end = Color.Lerp(Color.Black, color, MetalSparkTuning.SparkEndShade);
            return life < 0.3f
                ? Color.Lerp(start, color, life / 0.3f)
                : Color.Lerp(color, end, (life - 0.3f) / 0.7f);
        }
    }

    /// <summary>Metal on metal sparks sprayed from a hit, away from the attacker. Visual only: call it on every machine that sees the hit.</summary>
    public static class MetalSparks
    {
        public static void Burst(Vector2 contact, Vector2 attacker, Color flare, int count = -1)
        {
            if(count == -1)
            {
                count = MetalSparkTuning.SparkCount;
            }

            Vector2 away = (contact - attacker).SafeNormalize(Vector2.UnitX);
            away.Y -= MetalSparkTuning.SparkUpBias;
            Sparks.Burst<MetalSparkStyle>(contact, away, MathHelper.ToRadians(MetalSparkTuning.SparkSpreadDegrees), count,
                MetalSparkTuning.SparkMinSpeed, MetalSparkTuning.SparkMaxSpeed, flare);
        }
    }
}