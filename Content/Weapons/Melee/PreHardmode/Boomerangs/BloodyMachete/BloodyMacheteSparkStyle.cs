using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.BloodyMachete
{
    /// <summary>The shared metal sparks, white instead of orange: white, cooling to a steel grey.</summary>
    public class BloodyMacheteSparkStyle : MetalSparkStyle
    {
        public override Color ColorOverLife(Color color, float life)
        {
            return Color.Lerp(color, BloodyMacheteTuning.SparkEndColor, life * life);
        }
    }
}
