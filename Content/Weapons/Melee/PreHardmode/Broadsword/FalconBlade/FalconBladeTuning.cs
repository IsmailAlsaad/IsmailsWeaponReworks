using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>
    /// Every number of the Falcon Blade rework that is worth tuning (ticks: 60 = 1 second, lengths in pixels: 16 = 1 tile). The swing's charge,
    /// stab and outline knobs are unused by this weapon and come from WoodenSwordTuning (FalconBladeTune). Properties, so hot reload works.
    /// </summary>
    public static class FalconBladeTuning
    {
        // ==== DAMAGE ====
        public static float ThrownDamageMultiplier => 1f;     // a thrown blade, of the item's damage
        public static float ThrownKnockbackMultiplier => 1f;

        // ==== THROWN HITBOX (does not change what you see) ====
        public static float ThrownHitLength => 44f;           // the hit line along the flying blade, centered on it
        public static float ThrownHitWidth => 16f;            // its thickness
        public static float ThrownHitOffset => 0f;            // slides the line toward the tip (+) or the hilt (-)
        public static int ThrownTileSize => 16;               // the square that hits blocks (a new throw picks up a change)
        public static int ThrownSweepSteps => 4;

        // ==== DEBUG ====
        public static bool ShowHitboxDebug => false;          // magenta: thrown hit line, thrown block box

        // ==== swing and pose (angles: 0 = at the cursor, negative = above it) ====
        public static float ReadyArmDeg => 30f;
        public static float ReadyTiltDeg => -60f;
        public static float SwingLowDeg => 70f;
        public static float SwingHighDeg => -70f;
        public static float TiltLowDeg => 14f;
        public static float TiltHighDeg => -14f;
        public static int ChainAnticipateTicks => 9;
        public static int AnticipateTicks => 5;
        public static float ChainAnticipateDeg => 24f;
        public static float AnticipateDeg => 18f;
        public static int SwingTicks => 10;
        public static int RecoverTicks => 7;
        public static float SwingEasePower => 2f;
        public static float OvershootDeg => 8f;
        public static float AnticipateTiltDeg => 10f;
        public static float SwordScale => 1f;
        public static float GripOffset => 0f;
        public static float BladeLengthFactor => 1f;          // blade length = the item sprite's diagonal times this
        public static float BladeLengthFallback => 50f;
        public static float AttackSpeedInfluence => 1f;
        public static float MinSpeed => 0.3f;
        public static float MaxSpeed => 6f;

        // ==== colors and light ====
        public static Color SparkColor => new Color(255, 215, 130);
        public static float SwingLight => 0f;

        // ==== the new blade growing in the hand (ticks at normal swing speed, after the throw) ====
        public static int GrowDelayTicks => 3;                // the hand stays empty this long
        public static int GrowTicks => 16;                    // then the blade grows from 0 to full size

        // ==== the throw ====
        public static float ReleaseProgress => 0.33f;         // part of the strike's time when the copy leaves (0.33 = the blade crosses the aim)
        public static float ThrowSpeed => 14f;                // pixels per tick
        public static int StraightTicks => 20;               // no gravity for this long
        public static float Gravity => 0.35f;
        public static float MaxFallSpeed => 15f;
        public static float TumbleDegPerTick => 17f;
        public static int TumbleEaseTicks => 18;              // the spin builds up over this long
        public static int LifeTicks => 420;
        public static float ThrownScale => 1f;
        public static float ThrownLight => 0f;
        public static int ReleaseFlashTicks => 12;
        public static float ReleaseFlashGrow => 0.45f;        // the flash is this much bigger than the sprite, fading
        public static int ReleaseDustCount => 10;
        public static float FlyDustChance => 0.25f;           // per tick
        public static int ShatterDustCount => 18;
        public static int ShatterSparkCount => 8;
        public static float ShatterShake => 2f;
        public static float ThrownHitShake => 2f;

        // ==== bounce off an enemy ====
        public static float BounceSpeed => 6f;                // away from the enemy
        public static float BounceLift => 4f;                 // plus this much upward
        public static float BounceSpreadDeg => 20f;           // random turn either way

        // ==== blade knocks blade ====
        public static int KnockTargetSize => 36;              // the square around a tumbling blade that another one can hit
        public static int KnockReadyTicks => 4;               // a fresh bounce cannot be knocked for this long
        public static float KnockedSpeed => 14f;              // the hit blade
        public static float KnockFollowSpeed => 12f;          // the blade that hit it
        public static int KnockStraightTicks => 20;           // the hit blade flies without gravity this long
        public static float KnockSeekTiles => 20f;            // how far the hit blade looks for an enemy
        public static float KnockShake => 2f;

        // ==== stuck in a block ====
        public static float SinkPx => 12f;                    // how far the tip sinks into the block
        public static float MinStickAngleDeg => 25f;          // a grazing hit is tipped into the surface at least this much
        public static int VibrateTicks => 28;
        public static float VibrateDeg => 13f;
        public static float VibrateSpeed => 1.9f;             // radians of the shake cycle per tick
        public static float VibrateJitterPx => 1f;
        public static int StuckHoldTicks => 30;               // rests still after the rattle
        public static int FadeTicks => 45;                    // then fades out over this long
        public static float FadeDustChance => 0f;           // per tick while fading
        public static int StickSparkCount => 5;
        public static float StickShake => 1f;

        // ==== thrown trail (the Rotted Fork javelin's, laid on the blade) ====
        public static int ThrownTrailLifeTicks => 16;
        public static int ThrownTrailRails => 6;
        public static float ThrownTrailOpacity => 0.8f;
        public static float ThrownTrailPixelSize => 2f;
        public static float ThrownTrailWidth => 10f;          // straight flight: the width across the flight path
        public static float ThrownTrailAlong => 11f;          // the trail's middle, this far from the sprite's middle toward the tip
        public static float ThrownTrailBladeLength => 28f;    // tumbling: the length of blade that sweeps the trail
        public static int ThrownTrailSamplesPerTick => 4;     // more = a rounder trail while spinning
        public static Color ThrownTrailCoreColor => new Color(255, 235, 180, 0);
        public static Color ThrownTrailMidColor => new Color(215, 175, 100, 0) * 0.6f;
        public static Color ThrownTrailHaloColor => new Color(90, 125, 200, 0) * 0.3f;
    }
}