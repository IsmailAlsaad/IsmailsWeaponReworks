using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>
    /// The thrown blade's trail, the Rotted Fork javelin's: a fan with a bright core in its middle (across 0.5) and a faint halo on both edges.
    /// </summary>
    public class FalconBladeThrownTrailStyle : SweepTrailStyle
    {
        public override float Grid => FalconBladeTuning.ThrownTrailPixelSize;
        public override int LifeTicks => FalconBladeTuning.ThrownTrailLifeTicks;
        public override int Rails => FalconBladeTuning.ThrownTrailRails;

        public override Color GetColor(float across, float age)
        {
            float fromMiddle = System.Math.Abs(across * 2f - 1f); // 0 in the middle, 1 on either edge
            return ThreeStop(fromMiddle, FalconBladeTuning.ThrownTrailCoreColor, FalconBladeTuning.ThrownTrailMidColor, FalconBladeTuning.ThrownTrailHaloColor)
                * (Falloff(age) * FalconBladeTuning.ThrownTrailOpacity);
        }
    }
}
