using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>The trail a Bone Sword swing leaves (a SweepTrail): a bone-white fan, wide and long for the heavy swing, narrow and short for the broken one. Which swing it is is fixed when the trail is made.</summary>
    public class BoneSwordSweepTrailStyle : ChargedBladeTrailStyle
    {
        readonly bool broken;

        public BoneSwordSweepTrailStyle(bool broken)
        {
            this.broken = broken;
        }

        public override float Grid => BoneSwordTuning.PixelSize;
        public override int LifeTicks => broken ? BoneSwordTuning.BrokenTrailLifeTicks : BoneSwordTuning.HeavyTrailLifeTicks;
        public override int Rails => broken ? BoneSwordTuning.BrokenTrailRails : BoneSwordTuning.HeavyTrailRails;

        public override SweepFade Fade => SweepFade.TailFirst;
        public override float TailLifeScale => BoneSwordTuning.TailLifeScale;

        public override Color GetColor(float across, float age)
        {
            float opacity = broken ? BoneSwordTuning.BrokenTrailOpacity : BoneSwordTuning.HeavyTrailOpacity;
            float fade = Falloff(age) * opacity;
            Color color = ThreeStop(across, BoneSwordTuning.TrailCore, BoneSwordTuning.TrailMid, BoneSwordTuning.TrailDeep);
            return color * (fade * (1f - 0.6f * across));
        }
    }
}