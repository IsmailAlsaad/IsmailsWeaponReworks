using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// The wide trail behind the club during the slam: additive, a bright purple on the outer edge and a deep purple toward the hand, turning white as it ages.
    /// It lives shorter than the spine trails (SwingTrailLifeTicks).
    /// </summary>
    public class BatBatSwingTrailStyle : SweepTrailStyle
    {
        public override int LifeTicks => BatBatTuning.SwingTrailLifeTicks;
        public override int WidthRampTicks => BatBatTuning.SwingTrailRampTicks;

        public override Color GetColor(float across, float age)
        {
            float toWhite = MathHelper.Clamp(age / System.Math.Max(0.05f, BatBatTuning.SwingTrailWhiteAt), 0f, 1f);
            Color tip = Color.Lerp(new Color(205, 120, 255, 0), new Color(255, 255, 255, 0), toWhite);
            Color mid = Color.Lerp(new Color(150, 55, 235, 0), new Color(235, 210, 255, 0), toWhite);
            Color inner = Color.Lerp(new Color(80, 20, 150, 0), new Color(190, 150, 235, 0), toWhite);
            return ThreeStop(across, tip, mid, inner) * ((1f - age) * BatBatTuning.SwingTrailOpacity);
        }
    }
}