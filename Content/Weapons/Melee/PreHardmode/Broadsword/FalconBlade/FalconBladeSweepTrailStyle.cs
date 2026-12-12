using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>The swing's fan: pale gold at the tip fading to steel blue toward the hand, tail first.</summary>
    public class FalconBladeSweepTrailStyle : ChargedBladeTrailStyle
    {
        public override float Grid => FalconBladeTuning.SwingTrailPixelSize;
        public override int LifeTicks => FalconBladeTuning.SwingTrailLifeTicks;
        public override int Rails => FalconBladeTuning.SwingTrailRails;
        public override SweepFade Fade => SweepFade.TailFirst;
        public override float TailLifeScale => FalconBladeTuning.SwingTrailTailLifeScale;

        public override Color GetColor(float across, float age)
        {
            float fade = Falloff(age) * FalconBladeTuning.SwingTrailOpacity;
            Color color = ThreeStop(across, FalconBladeTuning.SwingTrailCore, FalconBladeTuning.SwingTrailMid, FalconBladeTuning.SwingTrailDeep);
            return color * (fade * (1f - 0.6f * across));
        }
    }
}