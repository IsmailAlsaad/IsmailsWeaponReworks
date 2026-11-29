using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>
    /// The tunable numbers that belong to the Zombie Arm alone. The SWING is exactly the ore broadswords' (ZombieArmBladeProjectile uses
    /// OreSwordBladeTune, so a change in WoodenSwordTuning or OreSwordTuning changes the arm too); only the colors live here. Properties instead
    /// of fields, so hot reload can tweak them. The grabbing arm's numbers (reach, fatigue, throw) arrive with the patches that use them.
    /// </summary>
    public static class ZombieArmTuning
    {
        // ---- swing trail colors (additive, alpha 0: tip edge, middle, toward the hand) ----
        public static Color TrailCore => new Color(200, 225, 170, 0);
        public static Color TrailMid => new Color(120, 160, 95, 0);
        public static Color TrailDeep => new Color(60, 85, 50, 0);

        // ---- hit flare (the ore swords' SmallFlare, tinted toward this color) ----
        public static Color FlareColor => new Color(150, 195, 120);
        public static float FlareTint => 0.8f;   // 0 = white, 1 = fully FlareColor
    }
}