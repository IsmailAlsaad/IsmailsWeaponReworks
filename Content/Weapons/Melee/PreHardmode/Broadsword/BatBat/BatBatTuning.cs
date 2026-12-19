namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// Every number of the Bat Bat. Angles are degrees for a player facing right: 0 = forward, positive = down, -90 = straight up.
    /// "Arm" is the arm, "Blade" the direction the handle of the club points. Times are ticks at 1x melee speed.
    /// Properties, so hot reload can tweak them.
    /// </summary>
    public static class BatBatTuning
    {
        // ---- poses ----
        public static float RestArmDeg => 60f;          // where a swing starts and ends: the club hangs forward and down
        public static float RestBladeDeg => 80f;
        public static float RaiseArmDeg => -130f;       // the end of the wind-up: the club is raised behind the head (the wing spreads)
        public static float RaiseBladeDeg => -155f;
        public static float CockDeg => -12f;            // how much further back it creeps during the hold
        public static float SlamArmDeg => 45f;          // the end of the slam
        public static float SlamBladeDeg => 80f;
        public static float AimTiltMaxDeg => 40f;       // how far the swing tilts toward the cursor

        // ---- timing: slow raise, hold, fast slam, long recovery (about 56 ticks) ----
        public static int GrowTicks => 6;               // the club appears in the hand at the start of the first swing (a chained swing has it already)
        public static int WindUpTicks => 24;
        public static int HoldTicks => 8;
        public static int SlamTicks => 10;              // longer than the Clubberfish slam, so the hand slows down gradually and the bend stays smooth
        public static int RecoverTicks => 18;           // the club eases back to hanging
        public static int PutAwayTicks => 8;            // only when the button was let go: the club shrinks away and the arm drops
        public static int ArmDropTicks => 6;            // the start of the put-away: the arm eases to hanging, then is the player's own again
        public static float SlamPeak => 0.4f;           // when in the slam the hand is fastest (0..1): lower = the hand is fastest early and slows down smoothly (the Tentacle Spike down swing uses 0.35)
        public static float MinHitSize => 0.25f;        // smaller than this it can't hit

        // ---- the wing brake: a falling player is slowed from the first wind-up tick until the slam starts ----
        public static float FlapFallSpeed => 1.6f;      // the fastest fall allowed while winding up (px per tick; vanilla's top speed is 10)
        public static float FlapBrakePerTick => 0.8f;   // how much faster than that is shaved off per tick

        // ---- the bend ----
        public static float LagTicks => 7f;             // how far behind the handle the head is
        public static float LagPower => 1.3f;           // 1 = the delay grows evenly along the club; higher = the handle half stays stiffer (the Tentacle Spike uses 1.3)
        public static float MaxBendDeg => 115f;         // the head never bends further than this from the handle (the Tentacle Spike uses 115)
        public static float CurlDeg => 0f;              // how curled it is while tiny (0 = never)
        public static int Segments => 12;               // cross sections of the bent mesh

        // ---- the club ----
        public static float BatScale => 1.2f;
        public static float GripOffset => 6f;           // how far up the handle the hand holds it (sprite pixels)

        // ---- damage (the club's own hit; the item's stats stay vanilla) ----
        public static float SwingDamageMultiplier => 1f;
        public static float SwingKnockbackMultiplier => 1f;
        public static int HealPerHit => 1;              // life the owner gets back per enemy hit (vanilla Bat Bat heals 1 per hit); 0 = off

        // ---- hitbox (does not change what you see) ----
        public static float HitStart => 0.25f;          // where along the club the hit begins (0 = hand, 1 = head)
        public static float HitLengthScale => 1f;       // where it ends (1 = the head tip, 1.3 = 30% of the club past it)
        public static float HitWidth => 28f;            // how thick the hit line is (pixels at scale 1)
        public static int SweepHitSteps => 6;           // poses tested across one tick's motion
        public static bool ShowHitboxDebug => false;    // magenta = the swing hit can hit, grey = can't

        // ---- the two spines on the club (the places are NOT read from the art: line them up with the sprite here) ----
        public static float Spine1Along => 0.5f;        // 0 = hand, 1 = tip
        public static float Spine1AcrossPx => 0f;       // sideways from the middle of the club (pixels at scale 1; the sign follows the way the sprite faces)
        public static float Spine2Along => 1f;
        public static float Spine2AcrossPx => 0f;
        public static bool ShowSpineDebug => false;     // a marker on each spine place (yellow = spine 1, cyan = spine 2)

        // ---- one trail per spine, in the look of the Tentacle Spike's spike trails ----
        public static float SpineTrailOuterPx => 5f;    // the trail's edge toward the club's tip sits this far past the spine place (pixels at scale 1)
        public static float SpineTrailInnerPx => 5f;    // ... and its edge toward the hand this far before it
        public static float SpineTrailLagTicks => 3f;   // how many ticks the trail runs BEHIND the spine (0 = exactly on it)
        public static int SpineTrailSamplesPerTick => 6;
        public static int SpineTrailLifeTicks => 16;
        public static float SpineTrailOpacity => 0.85f;
        public static float SpineTrailWhiteAt => 0.75f; // how far down the trail (0..1) the purple has turned fully white
        public static float SpineTrailMinSpeed => 14f;  // a trail is only laid while the spine moves faster than this (pixels per tick)
        public static int SpineTrailRampTicks => 6;    // the spine trail starts as a point and is full width after this many ticks (0 = full width at once)
        public static bool SpineTrailsInWindUp => false; // false = the spine trails are only laid from the slam on, not while the club is raised

        // ---- the wide swing trail: a fan behind the club during the slam, on a clean circle around the hand (not the bent sprite), living shorter than the spine trails ----
        public static float SwingTrailOuterPx => 60f;   // the outer edge sits this far from the base of the club along the straight club direction (pixels at scale 1)
        public static float SwingTrailInner => 0.3f;    // the inner edge, as a fraction of SwingTrailOuterPx (0 = the base)
        public static float SwingTrailLagTicks => 3f;   // how many ticks the trail runs BEHIND the club (0 = exactly on it)
        public static int SwingTrailLifeTicks => 10;    // shorter than SpineTrailLifeTicks
        public static float SwingTrailOpacity => 0.5f;
        public static float SwingTrailWhiteAt => 0.7f;  // how far down the trail (0..1) the purple has turned fully white
        public static int SwingTrailRampTicks => 8;     // the wide trail starts as a point and is full width after this many ticks (0 = full width at once)

        // ---- feel ----
        public static float HitShake => 5f;
        public static float HitSoundVolume => 0.8f;
        public static float SlamSoundVolume => 0.7f;
        public static float FlapSoundVolume => 0.3f;
    }
}