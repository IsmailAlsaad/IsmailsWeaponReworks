using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// The gust's cloud: the shared Common/CloudGore (vanilla chimney smoke pictures, no custom art) tinted purple-grey and moving the way
    /// BatBatTuning says (drag, rise, grow, spin, fade). Gore only exists on clients, nothing is synced.
    /// </summary>
    public abstract class BatBatCloudGore : CloudGore
    {
        protected override float Drag => BatBatTuning.CloudDrag;
        protected override float Rise => BatBatTuning.CloudRise;
        protected override float SpinMax => BatBatTuning.CloudSpinMax;
        protected override float GrowPerTick => BatBatTuning.CloudGrowPerTick;
        protected override int FadePerTick => BatBatTuning.CloudFadePerTick;
        protected override float LightInfluence => BatBatTuning.CloudLightInfluence;
        protected override Color Tint => BatBatTuning.CloudColor;
    }

    public class BatBatCloudGore1 : BatBatCloudGore { protected override int Variant => 0; }
    public class BatBatCloudGore2 : BatBatCloudGore { protected override int Variant => 1; }
    public class BatBatCloudGore3 : BatBatCloudGore { protected override int Variant => 2; }
}