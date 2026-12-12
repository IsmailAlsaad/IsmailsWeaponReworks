using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>The burst rings of the Mandible Blade's snap. Every number comes from MandibleBladeTuning (hot reload works); anything not overridden is the BurstRingStyle default.</summary>
    public class MandibleSnapRingStyle : BurstRingStyle
    {
        static MandibleBladeTuning Tune => MandibleBladeProjectile.Tune;

        public override int LifeTicks => Tune.RingLife;
        public override float Speed => Tune.RingSpeed;
        public override float Drag => Tune.RingDrag;
        public override float StartSize => Tune.RingStartSize;
        public override float EndSize => Tune.RingEndSize;
        public override Vector2 Stretch => Tune.RingStretch;
    }
}