using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>The Zombie Arm's throw as Common/ThrownNPC reads it: every number comes from ZombieArmTuning, the effects from ZombieArmFx.</summary>
    public class ZombieArmThrowTune : IThrownNpcTuning
    {
        public int AiOffTicks => ZombieArmTuning.ThrowAiOffTicks;
        public float Gravity => ZombieArmTuning.ThrowGravity;
        public float MaxFall => ZombieArmTuning.ThrowMaxFall;
        public float ImpactReferenceSpeed => ZombieArmTuning.ImpactReferenceSpeed;
        public float ImpactMinSpeed => ZombieArmTuning.ImpactMinSpeed;
        public int ImpactCooldownTicks => ZombieArmTuning.ImpactCooldownTicks;
        public float ImpactDamageMultiplier => ZombieArmTuning.ImpactDamageMultiplier;
        public float ImpactMaxMultiplier => ZombieArmTuning.ImpactMaxMultiplier;
        public float ImpactShake => ZombieArmTuning.ImpactShake;
        public float CollisionMinSpeed => ZombieArmTuning.CollisionMinSpeed;
        public float CollisionPadding => ZombieArmTuning.CollisionPadding;
        public float CollisionVictimDamageMultiplier => ZombieArmTuning.CollisionVictimDamageMultiplier;
        public float CollisionThrownDamageMultiplier => ZombieArmTuning.CollisionThrownDamageMultiplier;
        public float CollisionKnockback => ZombieArmTuning.CollisionKnockback;

        public void ImpactFx(Vector2 point, Vector2 normal, float speed)
        {
            ZombieArmFx.ThrowImpact(point, normal, speed, ZombieArmTuning.ImpactReferenceSpeed);
        }
    }
}