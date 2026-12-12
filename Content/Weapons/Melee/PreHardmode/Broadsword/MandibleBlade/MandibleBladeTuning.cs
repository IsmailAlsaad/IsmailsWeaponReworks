using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>Every number of the Mandible Blade.</summary>
    public class MandibleBladeTuning
    {
        // Timing (ticks).
        public int ChargeTicks = 60;
        public int SnapTicks = 3;
        public int ShutTicks = 24;

        // Jaws.
        public float OpenAngleDeg = 55f;      // each jaw
        public float TrembleStart = 0.7f;     // charge fraction where the trembling starts
        public float TrembleDeg = 3f;
        public float LoadedJitterDeg = 1.2f;
        public float ShutBounceDeg = 7f;      // the little rebound after the snap
        public int ShutBounceTicks = 8;

        // Art: all three PNGs share one 34x34 canvas. Pixel positions on that canvas.
        public Vector2 GripPoint = new Vector2(3f, 30f);   // where the hand holds it
        public Vector2 HingePoint = new Vector2(11f, 22f); // what the jaws turn around
        public float ArtAngleDeg = -45f;      // where the closed blades point in the PNG (-45 = up right)
        public float DrawScale = 1f;
        public bool HandleOnTop = true;

        // Hinge to tip, for the effects (and the hits of patch MB2).
        public float JawLength = 28f;

        // Charge feedback.
        public int CreakEveryTicksStart = 14;
        public int CreakEveryTicksEnd = 5;
        public int SandEveryTicks = 4;

        // ---- Damage and fling (MB2) ----
        public float DamageMultiplier = 4f;      // everything between the jaws takes this x the weapon's damage
        public float FlingSpeed = 18f;           // px per tick along the aim, for an enemy with full knockback
        public float FlingLift = 2.5f;           // a little upward so they leave the floor
        public float FlingResistFloor = 0.35f;   // an enemy with very little knockback is still flung at least this fraction of FlingSpeed

        // ---- The player (MB2) ----
        public float RecoilSpeed = 16f;           // pushed back against the aim after a bite (bosses included)
        public int RecoilTicks = 8;
        public float TileLaunchSpeed = 12f;      // blades touching a tile when the jaws shut: launched away from it
        public float TileLaunchLift = 2f;
        public int SnapImmuneTicks = 15;         // about 0.25 s of no damage after a snap that bit or hit a tile

        // ---- Shake (MB2) ----
        public float ClackShake = 3f;
        public float BiteShake = 3f;

        // ---- The flung enemy, as Common/ThrownNPC reads it (MB2) ----
        public int ThrowAiOffTicks = 30;
        public float ThrowGravity = 0.35f;
        public float ThrowMaxFall = 14f;
        public float ImpactReferenceSpeed = 16f;
        public float ImpactMinSpeed = 5f;
        public int ImpactCooldownTicks = 8;
        public float ImpactDamageMultiplier = 1.5f;   // a wall hit: extra damage, scales with the speed lost
        public float ImpactMaxMultiplier = 3f;
        public float ImpactShake = 5f;
        public float CollisionMinSpeed = 6f;
        public float CollisionPadding = 4f;
        public float CollisionVictimDamageMultiplier = 0.5f;
        public float CollisionThrownDamageMultiplier = 0.5f;
        public float CollisionKnockback = 3f;

        // ---- Hitboxes (MB2): every size and position the touch, the bite and the tile probe use ----
        // Touch (loaded): an enemy touching either blade between TouchStartPx and TouchLengthPx from the hinge snaps the jaws shut by itself.
        public bool TouchSnaps = true;
        public float TouchStartPx = 8f;
        public float TouchLengthPx = 30f;
        public float TouchThicknessPx = 8f;
        public float TouchPaddingPx = 0f;        // the enemy's box counts this much bigger
        public bool TileTouchSnaps = false;      // true: a tile against the blades fires the snap by itself (false: a tile only counts when the snap happens)
        // Bite (snapping): the wedge between the jaws, as they close, plus the blades themselves.
        public float BiteLengthPx = 32f;         // hinge to tip of the wedge
        public float BiteExtraDeg = 8f;          // the wedge counts this much wider on each side
        public float BiteEdgeThicknessPx = 8f;   // the two blades and the tip to tip line hit this thick
        public float BitePaddingPx = 2f;         // the enemy's box counts this much bigger
        public Vector2 BiteOffsetPx = Vector2.Zero;   // moves the wedge's hinge: X along the aim, Y across it
        // Tile probe: points along each blade (from TileProbeStartPx to TileProbeLengthPx) that look for a solid tile.
        public float TileProbeStartPx = 10f;
        public float TileProbeLengthPx = 30f;
        public float TileProbeStepPx = 4f;

        public bool ShowHitboxDebug = false;     // magenta overlay: touch lines (faint), bite wedge (strong), tile probe lines (thin)
    }
}