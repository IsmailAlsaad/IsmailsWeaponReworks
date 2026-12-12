using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ExoticScimitar
{
    /// <summary>The heavy white trail: a wide, nearly solid fan, brightest at the tip.</summary>
    public class ExoticScimitarTrailStyle : SweepTrailStyle
    {
        public override float Grid => ExoticScimitarTuning.TrailPixel;
        public override int LifeTicks => ExoticScimitarTuning.TrailLifeTicks;
        public override int Rails => ExoticScimitarTuning.TrailRails;

        public override Color GetColor(float across, float age)
        {
            Color color = ThreeStop(across, Color.White, new Color(228, 232, 240), new Color(180, 188, 205));
            return color * (ExoticScimitarTuning.TrailOpacity * Falloff(age) * (1f - ExoticScimitarTuning.TrailInnerFade * across));
        }
    }
}