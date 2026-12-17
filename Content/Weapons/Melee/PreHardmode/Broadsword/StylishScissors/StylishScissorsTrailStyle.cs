using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// The line each blade tip leaves (a PixelTrail, see Common/PixelTrail.cs): one line per tip from the start of the thrust to the end of
    /// the snip, a wide glow under a narrower bright core that shrinks away from its tail. Every number reads StylishScissorsTuning live.
    /// </summary>
    public class StylishScissorsTrailStyle : PixelTrailStyle
    {
        public override float Grid => StylishScissorsTuning.PixelSize;
        public override int LifeTicks => StylishScissorsTuning.TrailLifeTicks;
        public override int Layers => 2;

        public override float GetWidth(int layer, float age)
        {
            return StylishScissorsTuning.TrailWidth * (layer == 0 ? 1f : 0.45f) * (1f - age);
        }

        public override Color GetColor(int layer, float age)
        {
            Color color = layer == 0 ? StylishScissorsTuning.TrailColor : StylishScissorsTuning.TrailCoreColor;
            return color * ((1f - age * age) * (layer == 0 ? 0.6f : 0.9f)); // alpha stays 0: additive
        }
    }
}