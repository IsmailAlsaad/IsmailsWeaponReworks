using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// The wide trail behind the fish's head: additive, a bright purple at the head edge and a deep purple toward the middle of the fish,
    /// turning white as it ages.
    /// </summary>
    public class PurpleClubberfishTrailStyle : SweepTrailStyle
    {
        public override int LifeTicks => PurpleClubberfishTuning.TrailLifeTicks;
        public override int WidthRampTicks => PurpleClubberfishTuning.TrailRampTicks;

        public override Color GetColor(float across, float age)
        {
            float toWhite = MathHelper.Clamp(age / System.Math.Max(0.05f, PurpleClubberfishTuning.TrailWhiteAt), 0f, 1f);
            Color tip = Color.Lerp(new Color(205, 120, 255, 0), new Color(255, 255, 255, 0), toWhite);
            Color mid = Color.Lerp(new Color(150, 55, 235, 0), new Color(235, 210, 255, 0), toWhite);
            Color inner = Color.Lerp(new Color(80, 20, 150, 0), new Color(190, 150, 235, 0), toWhite);
            return ThreeStop(across, tip, mid, inner) * ((1f - age) * PurpleClubberfishTuning.TrailOpacity);
        }
    }
}