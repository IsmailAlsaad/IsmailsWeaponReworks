using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// Every tunable number of the Stylish Scissors rework in one place (ticks: 60 = 1 second). Properties instead of fields, so hot reload can
    /// tweak them. All lengths are pixels at scale 1. A snip is one timeline (melee attack speed plays it faster or slower):
    /// WINDUP (pull back; the blades come out OPEN) > THRUST (lunge along the aim, still open) > HOLD (hangs open, the forgiving part)
    /// > SNIP (the blades slam shut; the only part that damages) > RECOVER (retract).
    /// </summary>
    public static class StylishScissorsTuning
    {
        // ---- damage ----
        public static float SnipDamageMultiplier => 1f;      // every enemy inside the open blades when they close, once per snip
        public static float SnipKnockbackMultiplier => 1f;
        public static float TripleDamageMultiplier => 1f;    // each of the triple's snips (on top of SnipDamageMultiplier)
        public static float TripleEarlyKnockback => 0.3f;    // knockback fraction of every snip of the triple except the last

        // ---- combo (hold: snip, snip, triple snip) ----
        public static int NormalSnips => 2;                  // single snips before the triple
        public static int TripleSnips => 3;                  // fast snips in the last step
        public static int ShutTicks => 1;                    // the triple: stays shut this long after a snip
        public static int ReopenTicks => 3;                  // the triple: springs open again this fast
        public static bool ReaimBetweenSnips => true;        // the triple follows the cursor while reopening (false = locks at the first snip)
        public static int ComboResetTicks => 30;             // button up this long restarts the cycle

        public static float ThrowDamageMultiplier => 1f;     // the thrown scissors on the way out; coming back never hurts
        public static float ThrowKnockbackMultiplier => 1f;

        // ---- right click: the throw ----
        public static int RightClickBufferTicks => 12;       // a right click during a snip is remembered this long
        public static int ThrowWindupTicks => 9;
        public static int ThrowSnapTicks => 6;               // released on the last tick
        public static int ThrowRecoverTicks => 10;
        public static float ThrowRestArmDeg => 25f;
        public static float ThrowRaisedArmDeg => -110f;
        public static float ThrowAvgSpeed => 12f;            // lower = a higher, slower arc
        public static int ThrowMinFlightTicks => 12;
        public static float ThrowMaxSpeed => 26f;
        public static float ThrowGravity => 0.35f;
        public static float ThrowMaxFallSpeed => 18f;
        public static float SpinPerSpeed => 0.035f;          // radians per tick for every pixel per tick of speed
        public static int ThrownHitboxPx => 30;
        public static float ThrownTipPx => 22f;              // screw to the tip in the art
        public static float WallBounce => 0.5f;
        public static float BounceMinSpeed => 1.5f;
        public static float SinkPx => 10f;                   // how far the tip sinks into the floor
        public static int RattleTicks => 28;
        public static float RattleDeg => 13f;
        public static float RattleSpeed => 1.9f;
        public static float ImpactShake => 2.5f;
        public static float ReturnStartSpeed => 6f;
        public static float ReturnAcceleration => 1.1f;
        public static float ReturnMaxSpeed => 22f;
        public static float ReturnCatchDistance => 28f;
        public static int ReturnTurnTicks => 7;
        public static int ReturnTimeoutTicks => 600;
        public static float ThrownMaxDistancePx => 2400f;    // farther than this it returns by itself

        // ---- stuck in an enemy ----
        public static float StickSinkPx => 10f;              // how far the tip sits inside the enemy
        public static int StickShudderTicks => 20;
        public static int BleedTicks => 45;                  // Bleeding put on ...
        public static int BleedRefreshTicks => 20;           // ... this often while stuck (damage per second: Common/BleedNPC)
        public static int DripIntervalTicks => 10;
        public static int BleedSoundIntervalTicks => 60;     // a wet squelch this often while the enemy Bleeds
        public static float BleedSoundVolume => 0.5f;
        public static float BleedSoundPitch => -0.3f;
        public static float DropPopSpeed => 2f;              // the little hop when the enemy is gone

        // ---- the tear-out (right click while stuck; looks only) ----
        public static float SnapReturnStartSpeed => 18f;
        public static float SnapReturnAcceleration => 3f;
        public static float SnapReturnMaxSpeed => 40f;
        public static float TearShake => 7f;
        public static int RecallTrailLifeTicks => 14;
        public static float RecallTrailWidth => 10f;
        public static Color RecallTrailHeadColor => new Color(255, 255, 255);
        public static Color RecallTrailTailColor => new Color(150, 150, 150);

        // ---- hitbox (does not change what you see) ----
        public static float BladeLength => 40f;       // hand to the blade tips; the art should measure about this
        public static float HandleLength => 14f;      // hand to the screw (the pivot of both halves)
        public static float OpenDeg => 30f;           // each blade opens this far from the aim
        public static float HitLengthScale => 1.1f;   // how far the wedge reaches along the blades, as a fraction of the blades (screw to tips)
        public static float HitSpreadScale => 1f;     // how wide the wedge is, as a fraction of OpenDeg (1.3 = 30% wider than the open blades)
        public static float BodyWidth => 24f;         // the snip also covers a rectangle this wide from the player's center to the tips (no blind spot next to the player)
        public static float HitPadding => 6f;         // every enemy's hitbox counts this much bigger (forgiving)
        public static bool DebugHitbox => false;       // magenta overlay of the wedge and the body rectangle (bright while it can hit); turn off after tuning

        // ---- timeline ----
        public static int WindupTicks => 5;
        public static int ThrustTicks => 4;
        public static int HoldTicks => 2;
        public static int SnipTicks => 3;
        public static int RecoverTicks => 6;
        public static float OpenWindupFraction => 0.6f; // the blades finish opening this far into the windup
        public static int HandoffWaitTicks => 6;      // another machine keeps a finished snip drawn this long while it waits for the owner's next one (real ticks), so a held button never shows an empty frame

        // ---- attack speed: the owner's melee attack speed plays the whole timeline faster or slower ----
        public static float AttackSpeedInfluence => 1f; // 1 = exactly your melee attack speed, 0 = ignores it
        public static float SpeedScaleMin => 0.6f;
        public static float SpeedScaleMax => 2.5f;    // keep it below the shortest damaging window (the snip), or a tick could step over it

        // ---- movement ----
        public static float WindupPullback => 20f;    // how far the scissors are pulled back along the aim before the thrust
        public static float ThrustDistance => 0f;    // how far they lunge forward along the aim
        public static float SnipLungeDistance => 3f;  // an extra push forward while the blades slam shut
        public static float AimEase => 0.2f;          // until the snip, the scissors close this fraction of the gap to the cursor every tick (lower = lazier, 0 = locked)
        public static float AimSyncStep => 0.05f;     // radians the cursor must move before the new aim is sent to the other machines

        // ---- look ----
        public static float SwordScale => 1f;
        public static int FlashTicks => 0;
        public static Color GlowColor => new Color(100, 100, 100, 0); // the snip flash, drawn expanded from the center of each half

        // ---- trail (a line per blade tip) ----
        public static float PixelSize => 2f;
        public static int TrailLifeTicks => 12;
        public static float TrailWidth => 5f;
        public static int TrailSamplesPerTick => 3;
        public static float TrailOuter => 1f;         // where along the blade the trail is laid, as a fraction of the blade (1 = the tip)
        public static float TrailLagTicks => 0f;      // how many ticks the trail runs BEHIND the blades (0 = exactly on them)
        public static Color TrailColor => new Color(190, 200, 215, 0);     // additive glow
        public static Color TrailCoreColor => new Color(255, 255, 255, 0); // additive core

        // ---- sound ----
        public static float LungeSoundVolume => 0.5f;
        public static float SnapPitchStep => 0.12f;   // each further snip of the triple sounds this much higher
        public static float SnapSoundVolume => 1.5f;    // ScissorsSnap1-3
        public static float HitSoundVolume => 0.8f;   // ScissorSwingHit1-3, when a snip lands on an enemy

        // Art (StylishScissors_UpperHalf.png and StylishScissors_LowerHalf.png in this folder): drawn like a vanilla sword, tip to the upper
        // right at 45 degrees; each sprite's pivot is the CENTRE of its canvas and that centre is placed on the screw, so pad each canvas with
        // transparent pixels until the screw is in the middle. The upper half is the one on the upper-left side of the diagonal. Until both
        // exist, the vanilla sprite is drawn twice, splayed on the screw.
    }
}