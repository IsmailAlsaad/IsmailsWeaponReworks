using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// The trail behind each spine of the club, built like the Tentacle Spike's spike trails (its own copy with its own numbers, so the two weapons never
    /// depend on each other): additive, a bright core in the middle and a faint halo on both edges. Purple where it is laid, white at the tail.
    /// </summary>
    public class BatBatSpineTrailStyle : SweepTrailStyle
    {
        public override int LifeTicks => BatBatTuning.SpineTrailLifeTicks;
        public override int WidthRampTicks => BatBatTuning.SpineTrailRampTicks;

        public override Color GetColor(float across, float age)
        {
            float toWhite = MathHelper.Clamp(age / System.Math.Max(0.05f, BatBatTuning.SpineTrailWhiteAt), 0f, 1f);
            Color core = Color.Lerp(new Color(175, 75, 255, 0), new Color(255, 255, 255, 0), toWhite);
            float fromMiddle = System.Math.Abs(across * 2f - 1f); // 0 in the middle, 1 on either edge
            return ThreeStop(fromMiddle, core, core * 0.6f, core * 0.3f) * ((1f - age) * BatBatTuning.SpineTrailOpacity);
        }
    }
}