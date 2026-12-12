using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>The air ring's shove as ThrownNPC reads it: the AI is off for a moment so the push is not cancelled; no impact or collision damage.</summary>
    public class MandibleRingPushTune : IThrownNpcTuning
    {
        static MandibleBladeTuning Tune => MandibleBladeProjectile.Tune;

        public int AiOffTicks => Tune.RingPushAiOffTicks;
        public float Gravity => Tune.ThrowGravity;
        public float MaxFall => Tune.ThrowMaxFall;
        public float ImpactReferenceSpeed => Tune.ImpactReferenceSpeed;
        public float ImpactMinSpeed => float.MaxValue;       // never counts as an impact
        public int ImpactCooldownTicks => 0;
        public float ImpactDamageMultiplier => 0f;
        public float ImpactMaxMultiplier => 0f;
        public float ImpactShake => 0f;
        public float CollisionMinSpeed => float.MaxValue;    // hurts nothing it touches
        public float CollisionPadding => 0f;
        public float CollisionVictimDamageMultiplier => 0f;
        public float CollisionThrownDamageMultiplier => 0f;
        public float CollisionKnockback => 0f;

        public void ImpactFx(Vector2 point, Vector2 normal, float speed) { }
    }
}