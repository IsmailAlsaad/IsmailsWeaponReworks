using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// Every tunable number of the Flymeal rework in one place (ticks: 60 = 1 second). Properties instead of fields, so hot reload can tweak
    /// them. Swing arm angles are for a player facing right and RELATIVE TO THE AIM (the direction to the cursor when the swing starts):
    /// 0 = at the cursor, negative = above it, positive = below it.
    /// </summary>
    public static class FlymealTuning
    {
        // ---- sword ----
        // The swing itself (the arm, the chained chops, the idle pose, the hit line, the blade length) is exactly the wooden / ore swords':
        // FlymealBladeTune forwards it to WoodenSwordTuning. Only what is below belongs to the Flymeal.
        public static float GripOffset => 5f;         // where the hand holds the sword: pixels back along the blade from the hilt (visual only; positive slides the sword back through the hand, negative pushes it forward), at scale 1
        public static float GripSideOffset => 0f;     // sideways: positive slides the sprite toward the lower side of the blade, negative toward the upper side (visual only)

        // ---- stinky ----
        public static int StinkAddTicks => 120;       // every hit adds this much to the Stinky debuff's remaining time (2 seconds)
        public static int StinkCapTicks => 1200;      // the stacking never takes the remaining time above this (20 seconds)

        // ---- town NPCs (vanilla's Flymeal rules: 2x, and 4x on the Nurse to beat her self-healing) ----
        public static float TownDamageMultiplier => 2f;
        public static float NurseDamageMultiplier => 4f;

        // ---- swing trail geometry (the ore swords' numbers) ----
        public static int TrailSamplesPerTick => 8;   // trail points laid per tick
        public static float TrailLagTicks => 0.4f;    // how many ticks the trail runs BEHIND the sprite (0 = exactly on it)
        public static float TrailOuter => 0.9f;       // the outer edge of the fan, as a fraction of the blade length (1 = the tip)
        public static float TrailInnerLow => 0.7f;    // fully expanded, the fan reaches down the blade to this fraction of its length
        public static float TrailInnerHigh => 0.2f;   // (only a charged blade uses this one; the Flymeal has no charge)
        public static float TrailExpandBy => 0.8f;    // the fan has fully expanded this far into the strike (0..1)

        // ---- swing trail look ----
        public static float PixelSize => 2f;
        public static int TrailLifeTicks => 12;
        public static float TailLifeScale => 0.45f;   // the first point of a swing's trail lives this fraction as long as the last one
        public static int TrailRails => 6;            // parallel pixel lines that fill the fan
        public static float TrailOpacity => 0.28f;    // faint
        public static Color CoreColor => new Color(225, 255, 150, 0);
        public static Color MidColor => new Color(150, 205, 55, 0);
        public static Color DeepColor => new Color(80, 120, 30, 0);
        public static Color SmokeColor => new Color(110, 150, 60);
        public static float SwingLight => 0.6f;       // brightness of the green light at the blade tip while swinging

        // ---- hit ----
        public static float HitShake => 2f;           // camera punch on every hit (the blade scales it by 0.6 without a charge)
    }
}