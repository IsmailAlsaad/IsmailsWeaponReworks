using IsmailsWeaponReworks.Common.Chain;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    public static class ChainKnifeTuning
    {
        // ---- idle ----
        public static float IdleChainPx => 30f;        // chain from the hand to the head's center
        public static float IdleArmDeg => 40f;         // the arm while idle (0 = forward, 90 = straight down)
        public static int DrawOutTicks => 12;          // the knife grows out of the hand

        // ---- windup (arm lift and back spin) ----
        public static int WindupTicks => 32;           // at 100% melee speed
        public static float SpinMinDeg => 360f;        // the head turns at least this far (up to 360 more, by the aim)
        public static float SpinRadiusPx => 44f;
        public static float SpinEndSpeed => 1.6f;      // 1 = average speed at the release, higher = whips faster at the end
        public static float SpinCarryMax => 0.15f;     // how much of the idle swing's speed (radians per tick) the spin keeps
        public static float ArmLiftPart => 0.35f;      // part of the windup spent lifting the arm
        public static float ArmSwingStart => 0.72f;    // from here the arm swings down to the aim
        public static float WindupArmDeg => -120f;     // the raised arm (-90 = straight up, below that = up and behind)
        public static float ArmWobbleDeg => 14f;       // the arm circling with the spin
        public static float ArmFollow => 0.3f;         // how fast the arm follows the head after the throw

        // ---- throw, fall, reel ----
        public static float ReachPx => 352f;           // 22 tiles
        public static float ThrowSpeed => 21f;
        public static float ThrowGravity => 0.35f;
        public static float AimLift => 1f;             // 1 = the arc passes through the aim line at full reach, 0 = thrown straight
        public static float SpinHeadSettleTicks => 6f; // ticks for the head to turn fully outward in the spin
        public static int MaxFlightTicks => 90;
        public static float JerkKeep => 0.45f;         // speed kept when the chain snaps tight
        public static float TileBounce => 0.25f;
        public static int FallTicks => 16;             // hanging after a miss, before the reel
        public static float FallDrag => 0.97f;
        public static float HitBounce => 0.2f;
        public static int HitHangTicks => 6;           // hanging after a hit, before the reel
        public static float HitThicknessPx => 16f;
        public static float ReelStartSpeed => 6f;
        public static float ReelAccel => 1.6f;
        public static float ReelMaxSpeed => 30f;
        public static float ReelCarry => 0.15f;        // how much reel speed the caught head swings on with
        public static float FlightSlackPx => 4f;
        public static int AttackIterations => 40;      // higher = the long chain stretches less
        public static float FlightHeadTurn => 0.7f;

        // ---- tile impulse hook ----
        public static float HookSpeed => 14f;          // the one impulse toward the point the head hit (px per tick)
        public static float HookSpeedMax => 19f;       // never faster than this (kept momentum and the lift included)
        public static float HookLift => 1f;            // 1 = lobbed up so gravity drops the player onto the point, 0 = straight at it
        public static float HookMinPx => 64f;          // a hit closer than this gives no pull
        public static int HookStreakTicks => 18;       // dust trailing the pulled player
        public static float HookBuryPx => 10f;          // how much of the tip sinks into the tile (hidden)
        public static float HookDownMin => 0.25f;      // a pull this much downward (0 = level, 1 = straight down) goes through platforms
        public static float HookArrivePx => 28f;       // a downward pull ends this close to the hit point
        public static float HookKeep => 0.3f;          // part of the speed kept after a downward pull
        public static float SpinAimFollow => 0.3f;     // how fast the spin follows the cursor in the windup

        // ---- latch and whip, enemy and tile (tick counts are at 100% melee speed) ----
        public static int LatchPauseTicks => 10;       // the knife bites and the arm rears back
        public static float WhipWaveSpeed => 34f;      // px per tick, from the hand to the enemy
        public static int WhipMinTicks => 5;           // the whip never arrives sooner than this
        public static float WhipWaveHeightPx => 26f;   // height of the loop running down the chain
        public static float WhipWaveWidthPx => 34f;
        public static float WhipArmBackDeg => 100f;    // the arm rears back this far above the chain
        public static float WhipArmThroughDeg => 30f;  // and snaps through to this far below it
        public static float SnapDamageMult => 1.5f;
        public static float SnapPopSpeed => 9f;        // the head ripped out of the enemy (px per tick)
        public static float LatchBuryPx => 10f;         // how much of the tip is hidden in the enemy
        public static float LatchBreakMult => 1.6f;    // the knife tears free beyond this many reaches
        public static float SlackPullInPx => 30f;      // a head beyond reach comes back this fast while hanging

        // ---- throw wave ----
        public static float WaveAmplitudePx => 5f;
        public static float WaveLengthPx => 56f;
        public static float WaveWidthPx => 60f;        // how much of the chain shakes at once
        public static float WaveSpeed => 14f;          // px per tick, from the hand to the head
        public static int WaveLifeTicks => 28;

        // ---- chain physics ----
        public static float Gravity => 0.45f;
        public static float Damping => 0.975f;         // part of the speed kept per tick; lower = settles sooner, but trails more while running
        public static float HeadMass => 3f;
        public static int Iterations => 8;
        public static int HeadBoxPx => 8;              // the driven head's tile box (attack)
        public static float Friction => 0.8f;          // part of the sliding speed the head keeps on a tile, per tick
        public static float WaterDamping => 0.9f;      // replaces Damping while the head is in liquid

        // ---- scraping ----
        public static float ScrapeSpeed => 0.8f;       // the head must slide faster than this (px per tick) to spark
        public static float ScrapeSparksPerPx => 0.22f;
        public static int ScrapeSoundTicks => 8;       // ticks between scrape sounds
        public static float ScrapeSparkLength => 6f;
        public static int ScrapeSparkLifeTicks => 14;
        public static float ScrapeSparkMinSpeed => 1f;
        public static float ScrapeSparkMaxSpeed => 4f;
        public static float ScrapeSparkSpreadDegrees => 60f;
        public static Color ScrapeSparkColor => new Color(255, 170, 60);

        // ---- look ----
        public static float LinkOverlapPx => 0f;       // links are this much shorter than the chain sprite
        public static float HeadRotationDeg => 90f;    // added to the chain direction (the vanilla head sprite points up)
        public static float HeadTurn => 0.35f;         // how fast the head turns to the chain's direction
        public static float HeadScale => 1f;
        public static float HeadAlignPx => 60f;        // chain this close behind the head lines up with it, fading out (drawn only)
        public static float HeadAlignStrength => 1f;   // 0 = off, 1 = fully in line right at the head
        public static float ClinkSpeed => 3.5f;

        public static VerletChainSettings Chain(float gravDir, bool wet) => new VerletChainSettings
        {
            Gravity = Gravity,
            Damping = wet ? WaterDamping : Damping,
            HeadMass = HeadMass,
            Iterations = Iterations,
            GravDir = gravDir,
            HeadBoxPx = HeadBoxPx,
            Friction = Friction
        };
    }
}