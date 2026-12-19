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
        public static float HitLengthScale => 1.25f;       // where it ends (1 = the head tip, 1.3 = 30% of the club past it)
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

        // ---- the gust: flight (the aim is read when the slam begins; the gust leaves GustSpawnDelayTicks later, in the middle of the swing; passes through blocks) ----
        public static float GustSpawnDelayTicks => 5f;  // ticks after the slam begins (at 1x melee speed; the slam is SlamTicks long, so half of it is the middle)
        public static float GustRangePx => 320f;        // how far it flies (20 tiles)
        public static int GustLifeTicks => 32;          // how long it flies; the speed is the range over this
        public static float GustSpeedPx => GustRangePx / System.Math.Max(1, GustLifeTicks);
        public static float GustSpawnDistancePx => 48f; // it starts this far in front of the player, along the aim

        // ---- the gust's push on enemies (NO damage: the gust only knocks enemies away; each enemy is pushed once, along the aim) ----
        public static float GustPushSpeed => 20f;       // px per tick along the aim, for an enemy that takes full knockback (bosses and other knockback-immune enemies are not pushed)
        public static float GustPushLift => 5f;         // extra upward px per tick, so a grounded enemy leaves the ground
        public static int GustPushAiOffTicks => 12;     // the pushed enemy cannot steer back for this long
        public static float GustPushGravity => 0.35f;
        public static float GustPushMaxFall => 14f;
        // ---- hitbox (the gust; does not change what you see) ----
        public static float GustHitArcHalfDeg => 58f;   // half the angle of the arc that can hit
        public static float GustHitRadiusScale => 1f;   // 1 = the radius of the front crescent as drawn
        public static float GustHitReachPx => 22f;      // an enemy counts as hit when it is this close to the arc
        public static int GustHitPoints => 11;          // points tested along the arc
        public static bool ShowGustHitboxDebug => false; // magenta = the gust hit points and their reach

        // ---- the push on the player (set once per swing at the slam, on the owner's client, opposite the aim) ----
        public static float PlayerPushSpeed => 10f;      // px per tick added to the player's velocity, away from the aim
        public static float PlayerPushGroundFactor => 0.8f; // on the ground the push is this share of it
        public static float PlayerPushMaxSpeed => 12f;  // the push never takes the player faster than this (a player already faster is not slowed)

        // ---- the gust's crescents: 3 nested, each smaller and a little behind the one before; they expand and fade ----
        public static float GustPixelSize => 2f;        // the pixel grid of the crescents
        public static int GustCrescentCount => 2;
        public static float GustRadius => 46f;          // radius of the front crescent's circle at scale 1
        public static float GustThickness => 12f;       // thickness in the middle of the front crescent
        public static float GustArcHalfDeg => 62f;      // half the angle of the drawn arc
        public static float GustGrowth => 0.8f;         // the crescents end up this much bigger (1 + growth)
        public static int GustRampTicks => 4;           // a crescent starts as a thin line and is full thickness after this many ticks (0 = at once)
        public static float GustFadeStart => 0.55f;     // how far into its life (0..1) the fade begins
        public static float GustNestSpacingPx => 25f;   // each nested crescent sits this much further behind the one before
        public static float GustNestShrink => 0.18f;    // ... and its radius is smaller by this share per step
        public static float GustNestThinning => 0.2f;   // ... and thinner by this share per step
        public static float GustNestDelayTicks => 2f;   // ... and appears this many ticks later
        public static float GustNestDimming => 0.15f;   // ... and dimmer by this share per step
        public static float GustLight => 0.5f;
        public static Microsoft.Xna.Framework.Color GustHaloColor => new Microsoft.Xna.Framework.Color(150, 80, 235, 0);   // alpha 0 = additive
        public static Microsoft.Xna.Framework.Color GustMidColor => new Microsoft.Xna.Framework.Color(200, 140, 255, 0);
        public static Microsoft.Xna.Framework.Color GustCoreColor => new Microsoft.Xna.Framework.Color(245, 230, 255, 0);

        // ---- the gust's wind streaks (Common/Sparks) and dust ----
        public static int GustStreaksPerTick => 2;
        public static float StreakSpeedMin => 11f;      // px per tick (the gust itself flies at about 10, so the streaks run ahead of it)
        public static float StreakSpeedMax => 17f;
        public static float StreakSpreadDeg => 12f;     // how far a streak's direction strays from the aim
        public static float StreakLength => 12f;        // the length at rest; it stretches with speed
        public static float StreakThickness => 0.8f;
        public static int StreakLifeTicks => 14;
        public static float StreakDrag => 0.95f;
        public static float StreakStretchPerSpeed => 0.12f;
        public static float StreakOpacity => 0.9f;
        public static Microsoft.Xna.Framework.Color StreakColor => new Microsoft.Xna.Framework.Color(225, 190, 255);
        public static int GustDustPerTick => 3;         // vanilla smoke and cloud dust along the arc
        public static Microsoft.Xna.Framework.Color GustSmokeColor => new Microsoft.Xna.Framework.Color(120, 90, 160);

        // ---- the gust's cloud gore (BatBatCloudGore1-3 on Common/CloudGore): a burst when it is born, then a trickle along the arc ----
        public static int CloudBurstCount => 3;
        public static float CloudBurstSpeed => 5.5f;    // top starting speed along the aim (the gust outruns them, so they stay behind as a wake)
        public static float CloudBurstSpreadPx => 34f;  // the burst is scattered this far to each side of the aim
        public static float CloudTrickleChance => 0.45f; // chance per tick of one more cloud on the arc
        public static float CloudTrickleSpeed => 2f;
        public static float CloudScaleMin => 0.6f;
        public static float CloudScaleMax => 1.5f;
        public static int CloudStartAlphaMin => 60;     // 0 = solid, 255 = invisible
        public static int CloudStartAlphaMax => 140;
        public static float CloudGrowPerTick => 0.02f;
        public static float CloudSpinMax => 0.04f;
        public static float CloudDrag => 0.94f;
        public static float CloudRise => 0.02f;
        public static int CloudFadePerTick => 4;
        public static float CloudLightInfluence => 0.3f;
        public static Microsoft.Xna.Framework.Color CloudColor => new Microsoft.Xna.Framework.Color(176, 140, 214); // the tint (the vanilla smoke is grey)

        // ---- the gust's feel ----
        public static float GustShake => 7f;
        public static int GustShakeFrames => 14;
        public static float GustSoundVolume => 0.8f;

        // ---- feel ----
        public static float HitShake => 5f;
        public static float HitSoundVolume => 0.8f;
        public static float SlamSoundVolume => 0.7f;
        public static float FlapSoundVolume => 0.3f;
    }
}