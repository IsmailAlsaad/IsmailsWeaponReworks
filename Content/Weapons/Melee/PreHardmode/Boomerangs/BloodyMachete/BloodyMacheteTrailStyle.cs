using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.BloodyMachete
{
    /// <summary>The trail of the fast return after the snap: red at the blade, white and thin at the tail.</summary>
    public class BloodyMacheteTrailStyle : PixelTrailStyle
    {
        public override int LifeTicks => BloodyMacheteTuning.TrailLifeTicks;
        public override int Layers => 2;

        public override float GetWidth(int layer, float age)
        {
            float width = BloodyMacheteTuning.TrailWidth * (1f - 0.8f * age);
            return layer == 0 ? width : width * 0.5f;
        }

        public override Color GetColor(int layer, float age)
        {
            Color color = Color.Lerp(BloodyMacheteTuning.TrailHeadColor, BloodyMacheteTuning.TrailTailColor, age);
            return color * ((layer == 0 ? 0.55f : 0.95f) * (1f - age * age));
        }
    }
}