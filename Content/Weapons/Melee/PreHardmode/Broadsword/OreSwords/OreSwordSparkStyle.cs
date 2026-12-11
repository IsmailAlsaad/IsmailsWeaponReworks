using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords
{
    /// <summary>The hot metal-on-metal sparks thrown out of the hit flare: white hot, then the spawn color, then a dying red.</summary>
    public class OreSwordSparkStyle : SparkStyle
    {
        public override float Length => OreSwordTuning.SparkLength;
        public override float Thickness => OreSwordTuning.SparkThickness;
        public override int LifeTicks => OreSwordTuning.SparkLifeTicks;
        public override float Gravity => OreSwordTuning.SparkGravity;
        public override float Drag => OreSwordTuning.SparkDrag;
        public override bool Stretch => true;
        public override float StretchPerSpeed => OreSwordTuning.SparkStretchPerSpeed;
        public override SparkTileMode TileMode => SparkTileMode.Bounce;
        public override float Bounciness => OreSwordTuning.SparkBounciness;
        public override float Light => OreSwordTuning.SparkLight;

        public override Color ColorOverLife(Color color, float life)
        {
            return life < 0.3f
                ? Color.Lerp(OreSwordTuning.SparkStartColor, color, life / 0.3f)
                : Color.Lerp(color, OreSwordTuning.SparkEndColor, (life - 0.3f) / 0.7f);
        }
    }
}