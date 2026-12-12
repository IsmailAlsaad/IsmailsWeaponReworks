using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>The Mandible Blade's fling as Common/ThrownNPC reads it: every number comes from MandibleBladeTuning, the effects from MandibleBladeFx.</summary>
    public class MandibleBladeThrowTune : IThrownNpcTuning
    {
        static MandibleBladeTuning Tune => MandibleBladeProjectile.Tune;

        public int AiOffTicks => Tune.ThrowAiOffTicks;
        public float Gravity => Tune.ThrowGravity;
        public float MaxFall => Tune.ThrowMaxFall;
        public float ImpactReferenceSpeed => Tune.ImpactReferenceSpeed;
        public float ImpactMinSpeed => Tune.ImpactMinSpeed;
        public int ImpactCooldownTicks => Tune.ImpactCooldownTicks;
        public float ImpactDamageMultiplier => Tune.ImpactDamageMultiplier;
        public float ImpactMaxMultiplier => Tune.ImpactMaxMultiplier;
        public float ImpactShake => Tune.ImpactShake;
        public float CollisionMinSpeed => Tune.CollisionMinSpeed;
        public float CollisionPadding => Tune.CollisionPadding;
        public float CollisionVictimDamageMultiplier => Tune.CollisionVictimDamageMultiplier;
        public float CollisionThrownDamageMultiplier => Tune.CollisionThrownDamageMultiplier;
        public float CollisionKnockback => Tune.CollisionKnockback;

        public void ImpactFx(Vector2 point, Vector2 normal, float speed)
        {
            MandibleBladeFx.WallImpact(point, normal, speed);
        }
    }
}