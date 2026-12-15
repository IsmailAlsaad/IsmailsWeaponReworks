using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>One of the narrow smooth trails: pale at the leading edge, deep purple behind.</summary>
    public class TentacleSpikeTrailStyle : SweepTrailStyle
    {
        public override int LifeTicks => TentacleSpikeTuning.TrailLifeTicks;
        public override float TaperFraction => TentacleSpikeTuning.TrailTaper;
        public override float SoftFeatherPx => TentacleSpikeTuning.TrailFeatherPx;

        public override Color GetColor(float across, float age)
        {
            Color color = ThreeStop(across, new Color(222, 205, 255), new Color(165, 120, 225), new Color(105, 70, 165));
            return color * (TentacleSpikeTuning.TrailOpacity * Falloff(age));
        }
    }
}