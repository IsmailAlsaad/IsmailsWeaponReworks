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

        // ---- right click: the arm (ticks: 60 = 1 second, lengths in pixels) ----
        public static int WindupTicks => 8;         // the arm is drawn back and turns to the cursor
        public static int LungeTicks => 5;          // the jump forward
        public static int ClampTicks => 16;         // the hand stays shut at the apex (until Z3 replaces it with the hold)
        public static int RetractTicks => 12;       // the arm comes back to the ready pose
        public static int CooldownTicks => 5;      // after the arm is gone, until the next right click may start it (Z3 adds the refractory)
        public static float WindupPullPx => 12f;     // how far the arm is drawn back along the aim
        public static float LungeReachPx => 0f;    // how far the arm jumps beyond the hand (about 1 tile; this is the apex)
        public static float GrabWidthPx => 26f;     // thickness of the line the hand's tip sweeps: what it touches it clamps on
        public static float GrabTipFraction => 1f;  // where along the sprite the hand is (1 = the tip of the sprite)
        public static float GripMaxSize => 90f;     // the biggest enemy (width or height, px) a hand can hold; bigger ones count as immovable
        public static float GrabShake => 1.5f;      // camera punch when the hand clamps on an enemy; 0 = none
        public static bool ShowHitboxDebug => true; // true: a magenta line along the tip's path this tick and a cyan dot at the tip
    }
}