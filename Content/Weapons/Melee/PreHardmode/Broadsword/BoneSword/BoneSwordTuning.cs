using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// Every tunable number of the Bone Sword (ticks: 60 = 1 second, lengths in pixels). The sword has two swings, both through the shared charged
    /// blade (Common/ChargedBlade): the HEAVY one of the intact sword and the BROKEN one of the handle. BoneSwordBladeTune hands the right set to the
    /// blade; everything not listed here is the wooden swords' (WoodenSwordTuning). Properties instead of fields, so hot reload can tweak them.
    /// </summary>
    public static class BoneSwordTuning
    {
        // ---- the intact sword: one heavy, slow swing (about 40 ticks at 1x melee speed) ----
        public static float HeavySwingLowDeg => 80f;
        public static float HeavySwingHighDeg => -80f;
        public static int HeavyAnticipateTicks => 28;       // the long wind-up from the ready pose
        public static int HeavyChainAnticipateTicks => 30;  // the wind-up of a swing that flows out of the previous one
        public static float HeavyAnticipateDeg => 40f;
        public static float HeavyChainAnticipateDeg => 44f; // keep above HeavyOvershootDeg
        public static int HeavySwingTicks => 12;            // the slam
        public static int HeavyRecoverTicks => 30;
        public static float HeavySwingEasePower => 2.5f;
        public static float HeavyOvershootDeg => 12f;
        public static float HeavyAnticipateTiltDeg => 10f;
        public static float HeavyHitLengthScale => 1f;
        public static float HeavyHitWidth => 22f;
        public static int HeavySweepHitSteps => 6;          // the hit line is tested at this many poses between two ticks (a fast strike needs more)
        public static float HeavyDamageMultiplier => 1.8f;     // of the item's damage
        public static float HeavyKnockbackMultiplier => 1.6f;
        public static float HeavyHitShake => 6f;               // camera punch on a hit (the base scales it by 0.6)
        public static float HeavyTrailLagTicks => 0.5f;
        public static float HeavyTrailOuter => 1f;
        public static float HeavyTrailInnerLow => 0f;
        public static float HeavyTrailExpandBy => 0.8f;
        public static int HeavyTrailLifeTicks => 16;
        public static int HeavyTrailRails => 6;
        public static float HeavyTrailOpacity => 0.5f;

        // ---- the broken sword: only the handle, fast short swings ----
        public static float BrokenSwingLowDeg => 65f;
        public static float BrokenSwingHighDeg => -65f;
        public static int BrokenAnticipateTicks => 3;
        public static int BrokenChainAnticipateTicks => 5;
        public static float BrokenAnticipateDeg => 10f;
        public static float BrokenChainAnticipateDeg => 16f; // keep above BrokenOvershootDeg
        public static int BrokenSwingTicks => 8;
        public static int BrokenRecoverTicks => 6;
        public static float BrokenSwingEasePower => 2f;
        public static float BrokenOvershootDeg => 6f;
        public static float BrokenAnticipateTiltDeg => 6f;
        public static float BrokenHitLengthScale => 0.6f;     // of the full blade: the handle's reach
        public static float BrokenHitWidth => 16f;
        public static int BrokenSweepHitSteps => 6;         // the hit line is tested at this many poses between two ticks (a fast strike needs more)
        public static float BrokenDamageMultiplier => 1f;
        public static float BrokenKnockbackMultiplier => 0.8f;
        public static float BrokenHitShake => 0.5f;
        public static float BrokenTrailLagTicks => 0.3f;
        public static float BrokenTrailOuter => 0.55f;
        public static float BrokenTrailInnerLow => 0.15f;
        public static float BrokenTrailExpandBy => 0.8f;
        public static int BrokenTrailLifeTicks => 9;
        public static int BrokenTrailRails => 4;
        public static float BrokenTrailOpacity => 0.3f;

        // ---- hitbox debug (visual only, the same on every machine that draws it) ----
        // The hit is a LINE from the hand along the blade, BrokenHitLengthScale (or HeavyHitLengthScale) of the full blade long and
        // BrokenHitWidth (HeavyHitWidth) thick, tested at BrokenSweepHitSteps poses between two ticks. The debug draws:
        //   green line = the full blade (the sprite's reach), magenta rectangle = the hit line with its width (bright while the strike can hit,
        //   dim otherwise), faint magenta = the pose one tick ago with the tip's path between the two, green dot = the hand, magenta dot = the hit tip.
        // The set that is drawn follows the sword: the broken one while it is broken, the heavy one while it is intact.
        public static bool ShowBrokenHitboxDebug => false;
        public static bool ShowHeavyHitboxDebug => false;

        // ---- hand and light ----
        public static float GripOffset => 0f;       // pixels up from the end of the handle along the blade at scale 1 (visual only)
        public static float GripSideOffset => 0f;   // sideways grip (visual only)
        public static float SwingLight => 0.25f;

        // ---- trail look (bone white) ----
        public static float PixelSize => 2f;
        public static float TailLifeScale => 0.45f;
        public static Color TrailCore => new Color(255, 252, 238);
        public static Color TrailMid => new Color(228, 218, 186);
        public static Color TrailDeep => new Color(150, 135, 105);

        // ---- the break ----
        public static float BreakAlong => 0.6f;     // where along the blade the break dust bursts (0 = hand, 1 = tip)
        public static int BreakDustCount => 22;
        public static int BreakChipCount => 8;
        public static float BreakDustSpeed => 5f;
        public static float BreakShake => 5f;
        public static int BreakShakeFrames => 14;
        public static float BreakSoundVolume => 1f;

        // ---- dust and sound of the swings ----
        public static int HitSparkCount => 3;
        public static float SwingDustChance => 0.5f; // per tick of a heavy strike
        public static float HeavySwingSoundVolume => 0.9f;
        public static float HeavySwingSoundPitch => -0.45f;
        public static float BrokenSwingSoundVolume => 0.6f;
        public static float BrokenSwingSoundPitch => 0.35f;

        // ---- the bones (BoneProjectile): the numbers are the bone's own, nothing is shared with the Candy Cane Sword's ----
        public static float BoneChance => 1f / 3f;          // per broken-sword melee hit (a kill included) until one spurted; a swing spurts at most ONE bone
        public static int MaxBones => 12;                   // alive per player; one more makes the oldest break
        public static int BoneLifeTicks => 600;
        public static int BonesToRegrow => 5;               // bones picked up that regrow the edge
        public static int PickupDelayTicks => 25;           // a fresh bone cannot be picked up (or pulled) yet
        public static int PickupRange => 16;                // how far outside the player's box a bone is picked up
        public static float MagnetRange => 40f;             // a bone drifts toward its owner (holding the broken sword) inside this distance
        public static int BoneHitboxSize => 6;
        public static float BoneDrawScale => 1f;
        public static int PopInTicks => 6;                  // it grows from half size to full size this fast
        public static float BoneLight => 0.15f;
        public static float PopSpeedMin => 4.5f;            // upward speed of a spurting bone
        public static float PopSpeedMax => 7f;
        public static float PopSideSpeed => 2.5f;           // sideways speed, random both ways
        public static float BoneGravity => 0.28f;
        public static float BoneMaxFallSpeed => 12f;
        public static float BoneAirDrag => 0.995f;
        public static float BoneBounceKeep => 0.45f;
        public static float BoneGroundFriction => 0.86f;
        public static float BoneSettleSpeed => 1.2f;        // a bounce slower than this stops
        public static float BoneSpinMin => 0.06f;           // radians per tick in the air, random direction
        public static float BoneSpinMax => 0.22f;
        public static float BoneGroundSpinKeep => 0.85f;
        public static float BoneMagnetAccel => 0.9f;
        public static float BoneMagnetMaxSpeed => 10f;
        public static float BoneMagnetDamp => 0.96f;
        public static int BoneSpawnDustCount => 4;
        public static int BonePickupDustCount => 8;
        public static int BoneBreakDustCount => 6;
        public static float BoneSpawnSoundVolume => 0.35f;
        public static float BonePickupSoundVolume => 0.7f;
        public static float BoneBreakSoundVolume => 0.3f;

        // The bone's own numbers above, handed to the shared Common/PopPhysics.
        public static PopTune Pop => new PopTune
        {
            Gravity = BoneGravity,
            MaxFallSpeed = BoneMaxFallSpeed,
            AirDrag = BoneAirDrag,
            GroundFriction = BoneGroundFriction,
            GroundSpinKeep = BoneGroundSpinKeep,
            BounceKeep = BoneBounceKeep,
            SettleSpeed = BoneSettleSpeed,
            MagnetAccel = BoneMagnetAccel,
            MagnetDamp = BoneMagnetDamp,
            MagnetMaxSpeed = BoneMagnetMaxSpeed
        };

        // ---- the regrow (the 5th bone) ----
        public static int RegrowDustCount => 26;            // sparkle along the new edge
        public static int RegrowBurstCount => 10;           // flash burst at the tip
        public static float RegrowSoundVolume => 0.9f;
        public static int RegrowLightTicks => 14;           // the blade lights up and fades over this long
        public static float RegrowLight => 0.9f;

        // ---- the edge that snaps off (BoneSwordEdgeProjectile, purely visual) ----
        public static float EdgeThrowSpeedMin => 3f;        // thrown away from the hit, this fast ...
        public static float EdgeThrowSpeedMax => 5.5f;
        public static float EdgeThrowUp => 4f;              // ... and this much upward
        public static float EdgeGravity => 0.32f;
        public static float EdgeMaxFallSpeed => 12f;
        public static float EdgeAirDrag => 0.99f;
        public static float EdgeSpinMin => 0.15f;           // radians per tick while it tumbles
        public static float EdgeSpinMax => 0.3f;
        public static float EdgeWallBounce => 0.4f;         // speed kept when it hits a wall or a ceiling (it keeps falling)
        public static float EdgeWallReachPx => 10f;        // how far ahead of its middle the edge touches a wall (it bounces off)
        public static float EdgeFloorSnapPx => 20f;        // how far below the probed floor point the exact floor is searched (half blocks, slopes)
        public static int EdgeBoxPx => 6;                  // its size (hitbox size only: there is no tile collision, the flight probes the tiles)
        public static float EdgeTipFactor => 0.9f;          // the tip is this fraction of half the sprite's diagonal from its middle
        public static float EdgeEmbedPx => 6f;              // how deep the tip is driven below the floor
        public static float EdgeStuckTiltDeg => 25f;        // stuck, it leans up to this far either way from straight down
        public static float EdgeFallbackScale => 0.5f;      // the vanilla Bone Sword sprite is drawn this big while BrokenBoneSwordEdge.png is missing
        public static int EdgeFlightMaxTicks => 240;        // it fades away if it never lands
        public static int EdgeSnapTicks => 5;               // the plunge into the ground
        public static int EdgeRattleTicks => 44;            // the wobble dies out over this long
        public static float EdgeRattleAmpDeg => 22f;
        public static float EdgeRattlePeriodTicks => 3.5f;
        public static int EdgeStuckTicks => 180;             // it stays stuck this long after the rattle
        public static int EdgeFadeTicks => 60;
        public static float EdgeTrailChance => 0.35f;       // per tick in flight: a bone speck
        public static int EdgeLandDust => 8;
        public static float EdgeLandSoundVolume => 0.8f;
        public static float EdgeRattleSoundVolume => 0.6f;
        public static bool EdgeDrawBehindTiles => true;     // the edge is drawn behind the tiles, so the ground hides its buried part
        public static bool EdgeBehindTilesWhileFlying => true; // false: only once it is stuck (while it tumbles it is drawn in front)
    }
}