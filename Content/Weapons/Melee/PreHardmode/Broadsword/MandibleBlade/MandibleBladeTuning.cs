using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>Every number of the Mandible Blade.</summary>
    public class MandibleBladeTuning
    {
        // Timing (ticks).
        public int ChargeTicks => 120;
        public int SnapTicks => 3;
        public int ShutTicks => 24;

        // Jaws.
        public float OpenAngleDeg => 55f;      // each jaw
        public float TrembleStart => 0.7f;     // charge fraction where the trembling starts
        public float TrembleDeg => 3f;
        public float LoadedJitterDeg => 1.2f;
        public float ShutBounceDeg => 7f;      // the little rebound after the snap
        public int ShutBounceTicks => 8;

        // Art: all three PNGs share one 34x34 canvas. Pixel positions on that canvas.
        public Vector2 GripPoint => new Vector2(3f, 30f);   // where the hand holds it
        public Vector2 HingePoint => new Vector2(11f, 22f); // what the jaws turn around
        public float ArtAngleDeg => -45f;      // where the closed blades point in the PNG (-45 = up right)
        public float DrawScale => 1f;
        public bool HandleOnTop => true;

        // Hinge to tip, for the effects (and the hits of patch MB2).
        public float JawLength => 28f;

        // Charge feedback.
        public float ChargeSoundVolume => 0.8f;   // the ratchet clip
        public int ChargeSoundFadeTicks => 30;    // fade out when the charge is dropped (30 = 0.5 s)
        public int ChargeSoundFullFadeTicks => 15;   // fade out of whatever is left once the charge is full (15 = 0.25 s)
        public int CreakEveryTicksStart => 14;
        public int CreakEveryTicksEnd => 5;
        public int SandEveryTicks => 6;

        // ---- Damage and fling (MB2) ----
        public float DamageMultiplier => 8f;      // everything between the jaws takes this x the weapon's damage
        public float FlingSpeed => 18f;           // px per tick along the aim, for an enemy with full knockback
        public float FlingLift => 2.5f;           // a little upward so they leave the floor
        public float FlingResistFloor => 0.35f;   // an enemy with very little knockback is still flung at least this fraction of FlingSpeed

        // ---- The player (MB2) ----
        public float RecoilSpeed => 10f;           // pushed back against the aim after a bite (bosses included)
        public float TileLaunchSpeed => 16f;      // blades touching a tile when the jaws shut: launched away from it
        public float TileLaunchLift => 1f;
        public int SnapImmuneTicks => 0;         // about 0.25 s of no damage after a snap that bit or hit a tile

        // ---- Shake (MB2) ----
        public float ClackShake => 3f;
        public float BiteShake => 3f;

        // ---- The flung enemy, as Common/ThrownNPC reads it (MB2) ----
        public int ThrowAiOffTicks => 30;
        public float ThrowGravity => 0.35f;
        public float ThrowMaxFall => 14f;
        public float ImpactReferenceSpeed => 16f;
        public float ImpactMinSpeed => 5f;
        public int ImpactCooldownTicks => 8;
        public float ImpactDamageMultiplier => 1.5f;   // a wall hit: extra damage, scales with the speed lost
        public float ImpactMaxMultiplier => 3f;
        public float ImpactShake => 5f;
        public float CollisionMinSpeed => 6f;
        public float CollisionPadding => 4f;
        public float CollisionVictimDamageMultiplier => 0.5f;
        public float CollisionThrownDamageMultiplier => 0.5f;
        public float CollisionKnockback => 3f;

        // ---- Hitboxes (MB2): every size and position the touch, the bite and the tile probe use ----
        // Bite (snapping): the wedge between the jaws, as they close, plus the blades themselves.
        public float BiteLengthPx => 40f;         // hinge to tip of the wedge
        public float BiteExtraDeg => 8f;          // the wedge counts this much wider on each side
        public float BiteEdgeThicknessPx => 8f;   // the two blades and the tip to tip line hit this thick
        public float BitePaddingPx => 2f;         // the enemy's box counts this much bigger
        public Vector2 BiteOffsetPx => Vector2.Zero;   // moves the wedge's hinge: X along the aim, Y across it
        // Tile probe: points along each blade (from TileProbeStartPx to TileProbeLengthPx) that look for a solid tile.
        public float TileProbeStartPx => 10f;
        public float TileProbeLengthPx => 30f;
        public float TileProbeStepPx => 4f;

        // ---- Hold to charge (MB3) ----
        public int PressBufferTicks => 10;        // a click during the snap or the reset still starts the next charge when the blade is ready (while the button is still down)
        public int CloseBackTicks => 40;          // a released, not full charge locks back this slowly from fully open (less open = shorter)
        public float IdleEase => 0.35f;           // how fast an idle blade settles shut (fraction per tick)

        // ---- The sand on a snap (MB3): a cone along the snap direction ----
        public int SandCount => 20;
        public float SandSpreadDeg => 95f;
        public float SandMinSpeed => 0.5f;
        public float SandMaxSpeed => 8f;

        // ---- The burst rings on a snap (MB3), read by MandibleSnapRingStyle ----
        public int RingCount => 2;
        public float RingGapPx => 20f;             // each further ring starts this far further along the snap direction
        public float RingSizeStep => 0.65f;       // each further ring is this much bigger (0.35 = +35%)
        public int RingLife => 20;
        public float RingSpeed => 9f;
        public float RingDrag => 0.86f;
        public float RingStartSize => 14f;        // the ring's height in world px at birth ...
        public float RingEndSize => 64f;          // ... and when it is gone
        public Vector2 RingStretch => Vector2.One;   // X along the snap, Y across

        // ---- The rings' hitbox (MB6): a line across each ring as tall as it looks; it pushes, no damage ----
        public float RingHitThicknessPx => 24f;
        public float RingHitLifeFraction => 1f;  // hits only during this first part of its life (after that it is faded)
        public float RingPushSpeed => 10f;          // px per tick along the ring's flight, for an enemy with full knockback
        public float RingPushLift => 2f;
        public int RingPushAiOffTicks => 12;        // the pushed enemy cannot steer back for this long

        // ---- Aim (MB4): the blade turns toward the cursor with ease instead of snapping to it ----
        public float AimEase => 0.28f;            // fraction of the way to the cursor covered per tick
        public float AimMaxTurnDeg => 25f;        // and never faster than this per tick

        // ---- Full charge look (MB4): a brief flash ----
        public int FlashTicks => 8;
        public Color FlashColor => new Color(255, 245, 170);   // whitish yellow
        public float FlashStrength => 0.85f;      // how much of the sprite the flash covers at its peak (0..1)

        public bool ShowHitboxDebug => false;     // magenta overlay: bite wedge (strong), tile probe lines (thin)
    }
}