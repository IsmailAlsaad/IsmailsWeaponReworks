using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The streak a thrust leaves, as a SweepTrail style: the tip edge is the palette's bright core, the middle its body color and the
    /// side toward the hand its faint halo, fading from the tail. The numbers are captured when the style is made (once per thrust), so a
    /// hot reload applies from the next thrust on.
    /// </summary>
    public class ThrustTrailStyle : SweepTrailStyle
    {
        readonly ThrustPalette palette;
        readonly int life;
        readonly int rails;
        readonly float grid;
        readonly float opacity;
        readonly float taper;
        readonly bool centered;   // a strip with the bright core down its middle (a thrust along its own travel line)

        public ThrustTrailStyle(ThrustPalette palette, int lifeTicks, int rails, float grid, float opacity, float taper = 0f, bool centered = false)
        {
            this.centered = centered;
            this.palette = palette;
            life = lifeTicks;
            this.rails = rails;
            this.grid = grid;
            this.opacity = opacity;
            this.taper = taper;
        }

        public override float Grid => grid;
        public override int LifeTicks => life;
        public override int Rails => rails;
        public override float TaperFraction => taper;

        // Centred strip: both edges stay where they are as it ages (it only fades).
        public override float RibbonShrink => centered ? 0f : 1f;

        public override Color GetColor(float across, float age)
        {
            float fromCore = centered ? System.Math.Abs(across * 2f - 1f) : across; // centred: bright in the middle, faint on both sides
            Color color = ThreeStop(fromCore, palette.Core, palette.Mid, palette.Halo);
            return color * (Falloff(age) * opacity * (1f - 0.5f * fromCore));
        }
    }
}