using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>
    /// The tunable numbers that belong to the Zombie Arm alone. The SWING is exactly the ore broadswords' (ZombieArmBladeProjectile uses
    /// OreSwordBladeTune, so a change in WoodenSwordTuning or OreSwordTuning changes the arm too); only the colors live here. Properties instead
    /// of fields, so hot reload can tweak them. The grabbing arm's numbers (reach, fatigue, throw) arrive with the patches that use them.
    /// </summary>
    public static class ZombieArmTuning
    {
        // ---- swing trail colors (additive, alpha 0: tip edge, middle, toward the hand) ----
        public static Color TrailCore => new Color(200, 225, 170, 0);
        public static Color TrailMid => new Color(120, 160, 95, 0);
        public static Color TrailDeep => new Color(60, 85, 50, 0);

        // ---- right click, held: the hold, the fatigue and the refractory (Z3) ----
        public static int MaxHoldTicks => 280;              // how long the hand can hold an enemy before it is tired out and lets go (3 s)
        public static int HoldMinTicks => 10;               // a quick tap still holds the enemy this long before a released button is noticed
        public static float HoldAimEase => 0.3f;            // how fast the arm turns toward the cursor while holding (share of the remaining angle per tick; lower = lazier)
        public static float HoldReachEase => 0.25f;         // how fast the hand moves to the cursor's distance (same idea)
        public static float HoldMinReachPx => 40f;          // the closest the hand comes to the player (player to hand tip)
        public static float HoldMaxReachPx => 50f;         // the farthest the hand reaches toward the cursor (player to hand tip)
        public static float HoldBreakPx => 70f;             // the enemy is kept this far from where the hand wants it (a wall in the way) ...
        public static int HoldBreakTicks => 20;             // ... for this long: the hand lets go
        public static float HoldShakePx => 2.8f;            // the arm's shake at full fatigue (grows with the square of the fatigue)
        public static Color TiredColor => new Color(235, 70, 60);   // the red of a tired arm
        public static float TiredTint => 0.8f;              // how red the arm is at full fatigue (0..1)
        public static int RefractoryMinTicks => 30;         // after a hold the arm cannot start again for this long (0.5 s) ...
        public static int FatigueDecayTicks => 60;          // after a hold that did not tire the arm out, the fatigue it reached stays and then fades to 0 at this pace (a full span = 1 s)
        public static int RefractoryTicksPerFatigue => 180; // ... plus this much times the fatigue reached (a full tire-out = 3.5 s in all); the arm is red and fades back over it

        // ---- right click, thrown: the throw (Z4); the flight, impacts and fly-through hits are Common/ThrownNPC's ----
        public static float ThrowMinAimSpeed => 0.12f;      // releasing right click while the arm turns at least this fast (radians per tick, a decaying peak) throws the enemy; slower just drops it
        public static float ThrowFullAimSpeed => 0.5f;      // at this arm speed the throw is at ThrowSpeedMax
        public static float ThrowSpeedMemory => 0.6f;       // how fast the arm's peak speed fades per tick (lower = only a release right at the flick throws)
        public static float ThrowSpeedMin => 10f;           // launch speed (pixels per tick) at ThrowMinAimSpeed ...
        public static float ThrowSpeedMax => 20f;           // ... and at ThrowFullAimSpeed
        public static int ThrowAiOffTicks => 25;            // the thrown enemy cannot steer or attack for this long (normal gravity and tile collision)
        public static float ThrowGravity => 0.3f;
        public static float ThrowMaxFall => 12f;
        public static float ThrowShake => 4f;               // camera punch at the throw

        // ---- the throw's damage (all of it, in one place): the thrown enemy and what it hits take the impact damage; the grab itself never does ----
        public static float ImpactReferenceSpeed => 15f;    // pixels per tick: an impact at this speed does ImpactDamageMultiplier x the weapon's damage
        public static float ImpactMinSpeed => 5f;           // pixels per tick lost to a tile; less than this does nothing
        public static float ImpactDamageMultiplier => 2f;   // scales with the speed lost
        public static float ImpactMaxMultiplier => 4f;
        public static int ImpactCooldownTicks => 6;
        public static float ImpactShake => 4f;              // camera punch at an impact (scales with the speed)
        public static float CollisionMinSpeed => 3f;        // a thrown enemy slower than this hurts nothing it touches
        public static float CollisionPadding => 4f;         // the flying enemy's box counts this much bigger (forgiving)
        public static float CollisionVictimDamageMultiplier => 1f;   // the enemy it flew into
        public static float CollisionThrownDamageMultiplier => 1f;   // the thrown enemy's own damage from that
        public static float CollisionKnockback => 5f;       // the enemy it flew into is pushed along the flight

        // ---- right click, held: where the enemy hangs (Z3b) ----
        public static float HoldGripAlongPx => -10f;          // how far beyond the hold distance (player's center to the arm's tip) along the arm the enemy's CENTER sits; negative = toward the player
        public static float GripPullEase => 0.3f;           // how fast the spot the enemy was caught at melts into the arm's line (share per tick; 1 = at once)
        public static bool GrabNeedsLineOfSight => true;    // the grab box does not reach an enemy behind a wall

        // ---- right click, the lift (Z5b): the arm grips an IMMOVABLE enemy or a boss; the PLAYER stays a fixed distance from the grip point (the pivot) and the mouse swings him around it ----
        // (the fatigue is the same as the hold's: MaxHoldTicks, the shake, the red and the refractory after a full tire-out)
        public static float LiftHangPx => 55f;             // the fixed distance from the grip point to the player's center; it starts as the distance at the grab and is reeled to this
        public static float LiftReelSpeedPx => 3f;         // how fast it is reeled (pixels per tick, in or out)
        public static float LiftAngleEase => 0.15f;        // how fast the player swings around the pivot toward the mouse (share of the remaining angle per tick; lower = heavier)
        public static float LiftMaxSpeedPx => 24f;         // the fastest the player moves on his way round (pixels per tick); also the speed he keeps when he lets go
        public static float LiftStuckPx => 10f;            // the player is this far from where the swing wants him (a wall in the way) ...
        public static int LiftStuckTicks => MaxHoldTicks;            // ... for this long: the hand lets go
        public static int LiftBlockGraceTicks => 3;        // the hand lets go when the line to the grip point has been blocked by tiles for more than this many ticks
        public static float LiftSnapPx => 220f;            // farther than this from the grip point (the boss flew off): the hand lets go
        public static float LiftAimEase => 0.5f;           // how fast the arm turns to the grip point (share of the remaining angle per tick)
        public static float LiftFlipCos => 0.3f;           // the player only turns to the other side when the grip point is this far (cosine) off straight up or down
        public static bool LiftThroughPlatforms => true;   // the swing passes through platforms and other top-solid blocks (solid blocks still stop it)
        public static float LiftMinReachPx => 45f;         // the hand never comes closer than this to the player's center (looks)

        // ---- swing hit sound (Assets/Sounds/Slap/Slap1..3) ----
        public static float SlapSoundVolume => 0.4f;
        public static float SlapPitchVariance => 0.2f; // each slap is a little higher or lower, up to this much
        public static int SlapMaxInstances => 1;        // how many slaps may overlap (a swing through a crowd)

        // ---- right click: the arm (ticks: 60 = 1 second, lengths in pixels) ----
        public static int WindupTicks => 8;         // the arm is drawn back and turns to the cursor
        public static int LungeTicks => 8;          // the jump forward
        public static int ClampTicks => 16;         // the hand stays shut at the apex (until Z3 replaces it with the hold)
        public static int RetractTicks => 12;       // the arm comes back to the ready pose
        public static int CooldownTicks => 5;      // after the arm is gone, until the next right click may start it (Z3 adds the refractory)
        public static float WindupPullPx => 20f;     // how far the arm is drawn back along the aim
        public static float LungeReachPx => 0f;    // how far the arm jumps beyond the hand (about 1 tile; this is the apex)
        public static float GrabWidthPx => 26f;     // thickness of the line the hand's tip sweeps: what it touches it clamps on
        public static float GrabTipFraction => 0.85f;  // where along the sprite the hand is (1 = the tip of the sprite)
        public static float GripMaxSize => 90f;     // the biggest enemy (width or height, px) a hand can hold; bigger ones count as immovable
        public static float GrabShake => 1.5f;      // camera punch when the hand clamps on an enemy; 0 = none
        public static bool ShowHitboxDebug => false; // true: a magenta line along the tip's path this tick and a cyan dot at the tip
    }
}