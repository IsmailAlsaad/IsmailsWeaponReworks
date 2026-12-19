using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// The fart cloud's smoke: the shared Common/CloudGore (vanilla chimney smoke pictures, no custom art) tinted green-yellow and moving the way
    /// FlymealTuning says (drag, rise, grow, spin, fade). Gore only exists on clients, nothing is synced.
    /// </summary>
    public abstract class FlymealCloudGore : CloudGore
    {
        protected override float Drag => FlymealTuning.CloudGoreDrag;
        protected override float Rise => FlymealTuning.CloudGoreRise;
        protected override float SpinMax => FlymealTuning.CloudGoreSpinMax;
        protected override float GrowPerTick => FlymealTuning.CloudGoreGrowPerTick;
        protected override int FadePerTick => FlymealTuning.CloudGoreFadePerTick;
        protected override float LightInfluence => FlymealTuning.CloudGoreLightInfluence;
        protected override Color Tint => FlymealTuning.CloudGoreColor;
    }

    public class FlymealCloudGore1 : FlymealCloudGore { protected override int Variant => 0; }
    public class FlymealCloudGore2 : FlymealCloudGore { protected override int Variant => 1; }
    public class FlymealCloudGore3 : FlymealCloudGore { protected override int Variant => 2; }
}