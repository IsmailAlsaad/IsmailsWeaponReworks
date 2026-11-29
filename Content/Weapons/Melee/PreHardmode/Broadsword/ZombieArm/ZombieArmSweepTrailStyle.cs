using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>The trail a Zombie Arm swing leaves (a SweepTrail): the ore swords' faint fan (same geometry and fade, from OreSwordTuning) in sickly greens (ZombieArmTuning).</summary>
    public class ZombieArmSweepTrailStyle : ChargedBladeTrailStyle
    {
        public override float Grid => OreSwordTuning.PixelSize;
        public override int LifeTicks => OreSwordTuning.TrailLifeTicks;
        public override int Rails => OreSwordTuning.TrailRails;

        public override SweepFade Fade => SweepFade.TailFirst;
        public override float TailLifeScale => OreSwordTuning.TailLifeScale;

        public override Color GetColor(float across, float age)
        {
            float fade = Falloff(age) * OreSwordTuning.TrailOpacity;
            Color color = ThreeStop(across, ZombieArmTuning.TrailCore, ZombieArmTuning.TrailMid, ZombieArmTuning.TrailDeep);
            return color * (fade * (1f - 0.6f * across));
        }
    }
}