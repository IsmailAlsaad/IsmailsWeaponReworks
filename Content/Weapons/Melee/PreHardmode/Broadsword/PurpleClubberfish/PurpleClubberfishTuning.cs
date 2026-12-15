namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// Every number of the Purple Clubberfish. Angles are degrees for a player facing right: 0 = forward, positive = down, -90 = straight up.
    /// "Arm" is the arm, "Blade" the direction the handle of the fish points. Times are ticks at 1x melee speed (hit stops are real ticks).
    /// Properties, so hot reload can tweak them.
    /// </summary>
    public static class PurpleClubberfishTuning
    {
        // ---- poses ----
        public static float RestArmDeg => 60f;          // where a swing starts and ends: the fish hangs forward and down
        public static float RestBladeDeg => 80f;
        public static float RaiseArmDeg => -125f;       // the end of the wind-up: the fish is raised behind the head
        public static float RaiseBladeDeg => -150f;
        public static float CockDeg => -10f;            // how much further back it creeps during the hold
        public static float SlamArmDeg => 40f;          // the end of the slam
        public static float SlamBladeDeg => 75f;
        public static float BounceArmDeg => -20f;       // where the fish is kicked back to after it hits a tile
        public static float BounceBladeDeg => -25f;
        public static float AimTiltMaxDeg => 40f;       // how far the swing tilts toward the cursor

        // ---- timing: slow wind-up, hold, fast slam, long recovery (about 58 ticks, vanilla is 35) ----
        public static int GrowTicks => 6;               // the fish appears in the hand at the start of the first swing (a chained swing has it already)
        public static int WindUpTicks => 22;
        public static int HoldTicks => 6;
        public static int SlamTicks => 8;
        public static int RecoverTicks => 22;           // the fish eases back to hanging (a swing that hit nothing)
        public static int BounceTicks => 8;             // after a tile impact: the fish springs back off the tile
        public static int BurpTicks => 10;              // ... holds at the top (the mouth opens and the bubble leaves here, in C2)
        public static int BounceRecoverTicks => 16;     // ... and eases back to hanging
        public static int PutAwayTicks => 8;            // only when the button was let go: the fish shrinks away and the arm drops
        public static int ArmDropTicks => 6;            // the start of the put-away: the arm eases to hanging, then is the player's own again
        public static float SlamPeak => 0.8f;           // when in the slam the hand is fastest (0..1): higher = a later, harder snap
        public static float MinHitSize => 0.25f;        // smaller than this it can't hit

        // ---- the bend ----
        public static float LagTicks => 4f;             // how far behind the handle the head is
        public static float LagPower => 1.2f;           // 1 = the delay grows evenly along the fish; higher = the handle half stays stiffer
        public static float MaxBendDeg => 95f;          // the head never bends further than this from the handle
        public static float CurlDeg => 0f;              // not used by the fish
        public static int Segments => 12;               // cross sections of the bent mesh

        // ---- the fish and its swing hit ----
        public static float FishScale => 1.15f;
        public static float GripOffset => 5f;          // how far up the handle the hand holds it (sprite pixels)
        public static float HitStart => 0.3f;           // the part of the length that hits (0 = hand, 1 = head)
        public static float HitWidth => 30f;
        public static int SweepHitSteps => 6;           // poses tested across one tick's motion
        public static float SwingDamageMultiplier => 1f;
        public static bool ShowHitboxDebug => false;    // magenta = the swing hit can hit, grey = can't, cyan = the part that touches tiles

        // ---- vanilla's Confused on hit (put on by the owner's client) ----
        public static float ConfusedChance => 0.5f;
        public static int ConfusedMinSeconds => 1;
        public static int ConfusedMaxSeconds => 3;

        // ---- tile contact: the head part of the fish enters a solid tile during the slam, once per swing ----
        public static float TileHitFromAlong => 0.55f;  // the head part runs from here to the tip
        public static float TileHitRadius => 9f;        // how wide the head is for the tile test (pixels)
        public static int TileProbeSteps => 10;         // points tested along the head
        public static int TileSweepSteps => 6;          // poses tested across one tick's motion

        // ---- feel ----
        public static float EnemyHitShake => 4f;
        public static float TileShake => 12f;
        public static int TileShakeFrames => 24;
        public static float HitSoundVolume => 0.8f;
        public static float ThudVolume => 0.6f;
        public static int TileDustCount => 22;
        public static float FlingMinSpeed => 12f;       // the head flings purple dust while it moves faster than this (pixels per tick)

        // ---- the trail: wide, from the head toward the middle of the fish ----
        public static float TrailOuter => 1f;           // the two edges, 0 = hand, 1 = tip
        public static float TrailInner => 0.4f;
        public static int TrailSamplesPerTick => 6;
        public static int TrailLifeTicks => 10;
        public static float TrailOpacity => 0.5f;
        public static float TrailWhiteAt => 0.7f;       // how far down the trail (0..1) the purple has turned fully white
    }
}