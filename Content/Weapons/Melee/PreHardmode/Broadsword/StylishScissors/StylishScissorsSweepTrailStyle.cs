using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>The one-half swing's trail: the ore swords' faint fan (geometry and fade from OreSwordTuning) in the scissors' silver.</summary>
    public class StylishScissorsSweepTrailStyle : ChargedBladeTrailStyle
    {
        public override float Grid => OreSwordTuning.PixelSize;
        public override int LifeTicks => OreSwordTuning.TrailLifeTicks;
        public override int Rails => OreSwordTuning.TrailRails;
        public override SweepFade Fade => SweepFade.TailFirst;
        public override float TailLifeScale => OreSwordTuning.TailLifeScale;

        public override Color GetColor(float across, float age)
        {
            float fade = Falloff(age) * OreSwordTuning.TrailOpacity;
            Color color = Color.Lerp(StylishScissorsTuning.TrailCoreColor, StylishScissorsTuning.TrailColor, across);
            return color * (fade * (1f - 0.6f * across));
        }
    }
}
