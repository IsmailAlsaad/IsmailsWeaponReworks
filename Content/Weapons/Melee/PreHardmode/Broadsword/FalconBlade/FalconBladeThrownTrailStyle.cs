using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>The thrown blade's trail: one line that fans out from thin to wide with age, a bright core inside a soft outer layer.</summary>
    public class FalconBladeThrownTrailStyle : PixelTrailStyle
    {
        public override int LifeTicks => FalconBladeTuning.ThrownTrailLifeTicks;
        public override int Layers => 2;

        public override float GetWidth(int layer, float age)
        {
            float width = MathHelper.Lerp(FalconBladeTuning.ThrownTrailHeadWidth, FalconBladeTuning.ThrownTrailTailWidth, age);
            return layer == 0 ? width : width * 0.4f;
        }

        public override Color GetColor(int layer, float age)
        {
            Color color = Color.Lerp(FalconBladeTuning.ThrownTrailHeadColor, FalconBladeTuning.ThrownTrailTailColor, age);
            float left = 1f - age;
            return color * (FalconBladeTuning.ThrownTrailOpacity * left * (layer == 0 ? 0.45f : 1f));
        }
    }
}