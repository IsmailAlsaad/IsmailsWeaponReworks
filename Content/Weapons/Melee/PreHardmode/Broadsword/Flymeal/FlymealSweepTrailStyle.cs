using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using Microsoft.Xna.Framework;
using System;
using Terraria;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// The trail a Flymeal swing leaves (a SweepTrail): a fan that starts as a thin line at the tip and widens down the blade; pale yellow-green
    /// on the tip edge, sickly green in the middle, deep olive toward the hand, fading from its tail.
    /// </summary>
    public class FlymealSweepTrailStyle : ChargedBladeTrailStyle
    {
        public override float Grid => FlymealTuning.PixelSize;
        public override int LifeTicks => FlymealTuning.TrailLifeTicks;
        public override int Rails => FlymealTuning.TrailRails;

        public override SweepFade Fade => SweepFade.TailFirst;
        public override float TailLifeScale => FlymealTuning.TailLifeScale;

        public override Color GetColor(float across, float age)
        {
            float fade = Falloff(age) * FlymealTuning.TrailOpacity;
            Color color = ThreeStop(across, FlymealTuning.CoreColor, FlymealTuning.MidColor, FlymealTuning.DeepColor);
            return color * (fade * (1f - 0.6f * across));
        }
    }
}