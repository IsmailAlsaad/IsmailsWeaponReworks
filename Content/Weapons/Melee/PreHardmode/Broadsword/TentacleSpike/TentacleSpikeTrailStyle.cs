using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>
    /// The trail behind each spike, built like the thrown Falcon Blade's: additive, a bright core in the middle and a faint halo on both
    /// edges. Purple where it leaves the spike, white at the tail.
    /// </summary>
    public class TentacleSpikeTrailStyle : SweepTrailStyle
    {
        // How visible every trail using this style is (0..1): the tentacle's size, set by its projectile each tick.
        public float Strength = 1f;

        public override int LifeTicks => TentacleSpikeTuning.TrailLifeTicks;

        public override Color GetColor(float across, float age)
        {
            float toWhite = MathHelper.Clamp(age / System.Math.Max(0.05f, TentacleSpikeTuning.TrailWhiteAt), 0f, 1f);
            Color core = Color.Lerp(new Color(175, 75, 255, 0), new Color(255, 255, 255, 0), toWhite);
            float fromMiddle = System.Math.Abs(across * 2f - 1f); // 0 in the middle, 1 on either edge
            // A gentler fade than Falloff, so the white tail can still be seen.
            return ThreeStop(fromMiddle, core, core * 0.6f, core * 0.3f) * ((1f - age) * TentacleSpikeTuning.TrailOpacity * Strength);
        }
    }
}