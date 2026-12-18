using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using IsmailsWeaponReworks.Common;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// The pop's cloud: the shared Common/CloudGore (vanilla chimney smoke pictures, no custom art) tinted green and moving the way
    /// PurpleClubberfishTuning says (drag, rise, grow, spin, fade). Gore only exists on clients, nothing is synced.
    /// </summary>
    public abstract class PurpleClubberfishCloudGore : CloudGore
    {
        protected override float Drag => PurpleClubberfishTuning.PopCloudDrag;
        protected override float Rise => PurpleClubberfishTuning.PopCloudRise;
        protected override float SpinMax => PurpleClubberfishTuning.PopCloudSpinMax;
        protected override float GrowPerTick => PurpleClubberfishTuning.PopCloudGrowPerTick;
        protected override int FadePerTick => PurpleClubberfishTuning.PopCloudFadePerTick;
        protected override float LightInfluence => PurpleClubberfishTuning.PopCloudLightInfluence;
        protected override Color Tint => PurpleClubberfishTuning.PopCloudColor;
    }

    public class PurpleClubberfishCloudGore1 : PurpleClubberfishCloudGore { protected override int Variant => 0; }
    public class PurpleClubberfishCloudGore2 : PurpleClubberfishCloudGore { protected override int Variant => 1; }
    public class PurpleClubberfishCloudGore3 : PurpleClubberfishCloudGore { protected override int Variant => 2; }
}