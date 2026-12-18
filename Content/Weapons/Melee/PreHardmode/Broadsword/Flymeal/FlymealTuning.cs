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
        public static float BladeLength => 46f;       // hand to tip, in pixels at scale 1
        public static float SwordScale => 1.1f;

        // ---- swing (the Starfury / Bee Keeper family; fixed ticks, NOT scaled by melee speed; about vanilla's use time of 17) ----
        public static int AnticipateTicks => 6;
        public static float AnticipateDeg => 20f;     // how far past the start of the arc the arm pulls back
        public static float AnticipateTiltDeg => 10f; // and the wrist (the blade tilt) the same way
        public static int SwingTicks => 6;            // the strike (the only part that damages)
        public static float SwingEasePower => 2.5f;   // 1 = even speed; higher = faster start and a longer deceleration
        public static float OvershootDeg => 3f;       // the strike carries this far past the end of the arc ...
        public static int RecoverTicks => 4;          // ... and settles back to the end of the arc over this long
        public static int SweepHitSteps => 4;         // the blade's hit test is checked at this many poses between two ticks
        public static float RestArmDeg => 10f;        // where a fresh combo starts (just before the high end of the arc)
        public static float SwingHighDeg => -70f;     // top of the arc
        public static float SwingLowDeg => 70f;       // bottom of the arc
        public static float TiltHighDeg => -40f;      // blade tilt relative to the arm at the top (wrist) ...
        public static float TiltLowDeg => 12f;        // ... and at the bottom
        public static int ComboTicks => 30;           // a swing started within this long after the last one continues the alternation
        public static float HitLengthScale => 1.3f;   // how far the sword HITS along the blade, as a fraction of BladeLength. Does not change what you see
        public static float HitWidth => 18f;          // how thick the hit line is (pixels at scale 1). Does not change what you see
        public static float HitShake => 0.5f;         // camera punch on a hit (pixels)

        // ---- stinky ----
        public static int StinkAddTicks => 120;       // every hit adds this much to the Stinky debuff's remaining time (2 seconds)
        public static int StinkCapTicks => 1200;      // the stacking never takes the remaining time above this (20 seconds)

        // ---- town NPCs (vanilla's Flymeal rules) ----
        public static float TownDamageMultiplier => 2f;
        public static float NurseDamageMultiplier => 4f;

        // ---- swing trail (a SweepTrail fan, drawn by the shared pixel line renderer) ----
        public static float PixelSize => 2f;
        public static int TrailLifeTicks => 22;
        public static float TrailOpacity => 0.5f;
        public static float TailLifeScale => 0.45f;   // the first point of a swing's trail lives this fraction as long as the last one
        public static int TrailRails => 7;            // parallel pixel lines that fill the fan
        public static float TrailExpandBy => 0.9f;    // the fan has fully expanded this far into the swing (0..1)
        public static float TrailInner => 0.55f;      // fully expanded, the fan reaches down the blade to this fraction of its length
        public static float TrailOuter => 1.3f;       // the outer edge of the fan, as a fraction of the blade length (1 = the tip)
        public static float TrailLagTicks => 0.4f;    // how many ticks the trail runs BEHIND the sprite
        public static int TrailSamplesPerTick => 8;   // trail points laid per tick
        public static Color CoreColor => new Color(225, 255, 150, 0);
        public static Color MidColor => new Color(150, 205, 55, 0);
        public static Color DeepColor => new Color(80, 120, 30, 0);
        public static Color SmokeColor => new Color(110, 150, 60);
    }
}