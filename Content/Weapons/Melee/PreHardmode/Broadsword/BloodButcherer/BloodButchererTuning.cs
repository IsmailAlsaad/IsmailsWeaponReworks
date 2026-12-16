using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BloodButcherer
{
    /// <summary>
    /// Every tunable number of the Blood Butcherer rework in one place (ticks: 60 = 1 second). Properties instead of fields, so hot
    /// reload can tweak them. All lengths are pixels at scale 1. The bite is one timeline (melee attack speed plays it faster or slower, see AttackSpeedInfluence):
    /// WINDUP (pull back) > THRUST (lunge along the aim) > OPEN (the jaws pivot open) > GAPE (hangs open, the forgiving part)
    /// > BITE (the jaws slam shut; the only part that damages and catches) > CLAMP (held shut, only when something was caught)
    /// > RECOVER (retract).
    /// </summary>
    public static class BloodButchererTuning
    {
        // ---- sword ----
        public static float BladeLength => 56f;       // hand to tip
        public static float HandleLength => 12f;      // hand to the jaw pivot; the jaws are the rest of the blade
        public static float SwordScale => 1f;

        // ---- timeline ----
        public static int WindupTicks => 8;
        public static int ThrustTicks => 6;
        public static int OpenTicks => 8;
        public static int GapeTicks => 3;
        public static int BiteTicks => 4;
        // ---- chomp (patch 3): an enemy that cannot be gripped (boss, worm, immovable, too big) is chewed: the jaws snap open and shut very fast ----
        public static int ChompCount => 6;
        public static int ChompTicks => 6;            // one open-and-shut cycle: it opens over the first half and slams shut over the second (the closing is the only part that damages)
        public static float ChompOpenAmount => 0.7f;  // how far the jaws open in a chomp (1 = the full gape of the bite)
        public static float ChompDamageMultiplier => 1f; // per close
        public static float ChompShake => 2.5f;       // a small camera punch per close
        public static int RecoverTicks => 12;
        public static int DecideWaitTicks => 20;      // another machine waits this long for the owner's catch decision, then assumes a miss (real ticks, not scaled)
        public static int HandoffWaitTicks => 6;      // another machine keeps a finished blade drawn this long while it waits for the owner's next bite to arrive (real ticks), so a held button never shows an empty frame

        // ---- attack speed (patch 4): the owner's melee attack speed plays the whole timeline faster or slower ----
        public static float AttackSpeedInfluence => 1f; // 1 = the timeline runs at exactly your melee attack speed, 0 = ignores it, 0.5 = half of the bonus
        public static float SpeedScaleMin => 0.6f;
        public static float SpeedScaleMax => 2.5f;    // keep it below the shortest damaging window (the 4-tick bite), or a tick could step over it

        // ---- grip, spin and launch (patch 2): an enemy that can be gripped is pinned in the shut jaws, spun a full circle and thrown at the cursor ----
        public static int PullTicks => 6;             // the blade drags the enemy in from where it was caught to the middle of the mouth
        public static int SpinTicks => 34;            // the ease-in: the blade gets faster for this long, ending in exactly one full circle at top speed (SpinTopSpeed); while the button is held it keeps that speed
        public static int LockTicks => 4;             // after the button is released the throw waits at least this many timeline ticks, so the other machines hear about it before it happens
        public static float SpinTopSpeed => 2f * MathHelper.TwoPi / System.Math.Max(1, SpinTicks); // radians per timeline tick once the ease-in is over (about 0.37); derived, so one full circle always ends the ease-in
        public static float ChompTurnSpeed => 0.6f;   // radians per tick the jaws turn toward the cursor after each chomp
        public static int WindDownTicks => 26;        // after the throw (or when the enemy dies first) the blade keeps spinning, slowing evenly to a stop, and comes back to the player
        public static int WindDownRecoverTicks => 4;  // a short pause with the blade back in the hand before the next bite can start
        public static int ReleaseHoldTicks => 6;      // the jaws stay open this long after they fly open, then close while the blade slows
        public static int ReleaseOpenTicks => 3;      // how fast they fly open
        public static float SpinOffset => 50f;        // how far the blade is pushed out from the hand while it spins
        public static float PinRatio => 0.6f;         // where in the shut jaws the enemy is pinned (0 = pivot, 1 = tips)
        public static float LaunchSpeed => 15f;       // pixels per tick toward the cursor
        public static int LaunchAiOffTicks => 25;    // the thrown enemy cannot steer or attack for this long (normal gravity and tile collision)
        public static float LaunchGravity => 0.3f;
        public static float LaunchMaxFall => 12f;
        public static float GripTickDamageMultiplier => 1f; // while it is held
        public static int GripTickInterval => 24;      // ticks between those hits
        public static float LaunchDamageMultiplier => 1.6f;   // the throw
        public static float MaxGrabSize => 120f;      // an enemy bigger than this (width or height) is clamped, not gripped
        public static float LaunchShake => 6f;
        public static float SpinWhooshPitchLow => 0f;
        public static float SpinWhooshPitchHigh => 0.7f;
        public static int JawTrailCutTicks => 3;      // when the spin starts, the two jaw lines left by the bite vanish within this many ticks and only the spin fan remains
        public static float SpinSweepDamageMultiplier => 1.3f; // the spinning blade cutting an enemy that is not the pinned one
        public static int SpinSweepHitInterval => 10; // ticks before the blade may cut the same enemy again
        public static float SpinSweepMinSpeed => 0.12f; // radians per tick: a blade slower than this no longer cuts
        public static float SpinSweepWidth => 16f;    // thickness of the blade's hit line

        // ---- a thrown enemy hitting a tile (patch 3): it takes damage from the speed it loses ----
        public static float ImpactMinSpeed => 5f;     // pixels per tick lost; less than this does nothing
        public static float ImpactDamageMultiplier => 2f; // damage multiplier when it loses LaunchSpeed (scales with the speed lost)
        public static float ImpactMaxMultiplier => 4f;
        public static float ImpactShake => 5f;        // camera punch when it loses LaunchSpeed (scales with the speed lost)
        public static int ImpactCooldownTicks => 6;

        // ---- a thrown enemy hitting other enemies (patch 6): it flies on through them; the enemy it hits and the thrown enemy both take the impact damage ----
        public static float CollisionMinSpeed => 3f;  // pixels per tick: a thrown enemy slower than this hurts nothing it touches
        public static float CollisionPadding => 4f;   // pixels: the flying enemy's hitbox counts this much bigger (forgiving)
        public static float CollisionThrownDamageMultiplier => 1f; // the thrown enemy's own damage (same speed scaling as a tile impact: ImpactDamageMultiplier, ImpactMaxMultiplier)
        public static float CollisionVictimDamageMultiplier => 1f; // the enemy it hit
        public static float CollisionKnockback => 5f; // the enemy it hit is pushed along the flight

        // ---- spin trail (patch 2b): a fan along the blade that fills it up as the blade speeds up and thins out as it slows down ----
        public static float TrailFullSpeed => 0.4f;   // the fan covers the whole blade at this angular speed (radians per tick)
        public static float TrailFillTo => 0.15f;     // fully expanded, the fan reaches down to this fraction of the blade length (0 = the hand)
        public static int SpinTrailLifeTicks => 16;
        public static int SpinTrailRails => 7;
        public static float SpinTrailOpacity => 0.9f;
        public static int SpinTrailSamplesPerTick => 5;
        public static float TrailOuter => 1f;         // the outer edge of the spin fan, as a fraction of the blade length (1 = the tip)
        public static float TrailLagTicks => 0f;      // how many ticks the spin fan runs BEHIND the blade (0 = exactly on it)

        // ---- blood tether (patch 2): a crimson strand from the player's real hand to the handle of the blade ----
        public static float TetherRestLength => ThrustDistance + BiteLungeDistance + 1f; // closer than this and the strand droops
        public static float TetherWidth => 5f;
        public static float TetherThinWidth => 5f;    // how thin it gets at full stretch
        public static float TetherSag => 1f;
        public static float TetherMaxSag => 12f;
        public static float TetherTrailing => 0f;    // a spinning blade drags the middle of the strand behind it: pixels per (radian per tick)
        public static float TetherMaxTrailing => 20f;
        public static float TetherWobble => 1.5f;
        public static int TetherSegments => 14;
        public static Color TetherDarkColor => new Color(105, 6, 16);    // opaque body
        public static Color TetherMidColor => new Color(190, 18, 30);    // opaque inner stripe
        public static Color TetherGlowColor => new Color(255, 90, 70, 0); // additive core

        // ---- movement ----
        public static float WindupPullback => 12f;    // how far the blade is pulled back along the aim before the thrust
        public static float ThrustDistance => 26f;    // how far it lunges forward along the aim
        public static float BiteLungeDistance => 6f;  // an extra push forward while the jaws slam shut
        public static float BiteAimEase => 0.12f;     // until the jaws slam, the blade closes this fraction of the gap to the cursor every tick (lower = lazier, 0 = locked)
        public static float BiteAimSyncStep => 0.05f; // radians the cursor must move before the new aim is sent to the other machines
        public static float JawOpenDeg => 34f;        // each jaw opens this far from the blade's axis

        // ---- catching and damage ----
        public static float CatchPadding => 10f;      // the catch wedge (the triangle between the pivot and the two open jaw tips) is this much more forgiving
        public static float BiteBodyWidth => 32f;     // the bite (and the catch) also covers a rectangle this wide from the player's center to the sword tip, so there is no blind spot right next to the player
        public static float BiteDamageMultiplier => 1f;   // the enemy the bite caught
        public static float OtherDamageMultiplier => 0.6f; // any other enemy inside the jaws
        public static float ClampShake => 5f;         // camera punch strength when the jaws clamp on something

        // ---- look ----
        public static float PixelSize => 2f;
        public static int TeethCount => 6;
        public static float ToothLength => 9f;
        public static int FlashTicks => 10;
        public static int TrailLifeTicks => 14;
        public static float TrailWidth => 6f;
        public static int TrailSamplesPerTick => 3;
        public static Color CrimsonColor => new Color(150, 10, 25, 0);
        public static Color BrightColor => new Color(255, 80, 60, 0);
        public static Color BoneColor => new Color(236, 228, 208);

        // Art (BloodButchererHandle / BloodButchererJawUpper / BloodButchererJawLower .png): drawn like a vanilla sword, tip to the upper right at 45 degrees. Every
        // sprite's pivot is the CENTRE of its own canvas, and that centre is placed on the jaw joint (where the handle meets the jaws), so pad each canvas
        // with transparent pixels until the joint is in the middle. Until all three exist the vanilla sprite is used. HandleLength below is the distance from
        // the joint back to the end of the handle (where the blood tether is tied), so match it to your handle art.
    }
}