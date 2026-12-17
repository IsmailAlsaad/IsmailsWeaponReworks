using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Tune = IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors.StylishScissorsTuning;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>The trail of the tear-out: red at the scissors, white and thin at the tail.</summary>
    public class StylishScissorsRecallTrailStyle : PixelTrailStyle
    {
        public override int LifeTicks => Tune.RecallTrailLifeTicks;
        public override int Layers => 2;

        public override float GetWidth(int layer, float age)
        {
            return Tune.RecallTrailWidth * (1f - 0.8f * age) * (layer == 0 ? 1f : 0.5f);
        }

        public override Color GetColor(int layer, float age)
        {
            Color color = Color.Lerp(Tune.RecallTrailHeadColor, Tune.RecallTrailTailColor, age);
            return color * ((layer == 0 ? 0.55f : 0.95f) * (1f - age * age));
        }
    }
}