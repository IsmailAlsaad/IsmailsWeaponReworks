using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.FruitcakeChakram
{
    /// <summary>
    /// Every tunable number of the Fruitcake Chakram rework in one place (ticks: 60 = 1 second). It starts as an exact copy of the Thorn Chakram's numbers.
    /// The candies it spits keep every number of their own kind in CandyCaneSwordTuning (life, red blast, blue stick, heal, Sugar Rush); only what the
    /// chakram does with them is here. Properties instead of fields, so hot reload can tweak them.
    /// </summary>
    public static class FruitcakeChakramTuning
    {
        // ---- throw (a regular boomerang: fixed range, then back to the player) ----
        public static float ThrowSpeed => 13f;
        public static float ThrowRange => 18f * 16f;      // fixed distance (pixels) before it turns around
        public static float BrakeDistance => 70f;         // it slows down over the last part of the way out
        public static float BrakeMinSpeed => 4f;

        // ---- return ----
        public static float ReturnAcceleration => 4f;     // pull toward the player per tick (force-based return, see BoomerangFlight.StepForceReturn)
        public static float ReturnDrag => 0.95f;          // velocity multiplier per tick; keep it below 1 or the path orbits the player forever
        public static float ReturnMaxSpeed => 17f;
        public static float CatchDistance => 28f;
        public static int FlightMaxTicks => 900;          // safety net: a chakram that never gets back is removed

        // ---- hits ----
        public static int HitCooldownTicks => 12;         // the same enemy can be hit again after this long (in flight)
        public static float SpinSpeed => 0.5f;

        // ---- candy rings while it flies ----
        public static int BurstFirstDelayTicks => 6;
        public static int BurstIntervalTicks => 30;
        public static int BurstCount => 4;                // equally spaced around the circle
        public static float BurstRadius => 14f;           // pixels: where on the chakram's outer circle the candies start
        public static float BurstSpeed => 8f;             // they leave outward at this speed, then fall like any candy
        public static float BurstDamageMultiplier => 0.5f; // of the chakram's damage: the damage a candy carries (a red blast and a blue candy's hit are CandyCaneSwordTuning's multiple of it)
        public static int SourceIgnoreTicks => 30;       // the red and blue candies of the explosion ignore the enemy they spawned in (the shredded one) for this long (30 = 0.5 s), then it is an enemy like any other; the same as the sword's default, tune it here for the chakram alone
        public static int MaxFruits => 30;                // alive per player: one more fruit candy makes the oldest fruit candy break (the Candy Cane Sword's 50-candy cap still applies to all candies together)
        public static int MaxPickupsPerRing => 2;         // at most this many green / yellow candies in one ring; the others are rolled red or blue instead

        // ---- latch (the first enemy it hits: it sticks to it and shreds it) ----
        public static int LatchTicks => 60;               // 1 second
        public static int ShredIntervalTicks => 4;        // the same enemy is hit again this often while latched
        public static float ShredDamageMultiplier => 0.4f; // of the chakram's damage, per shred hit
        public static float LatchSpinMaxMultiplier => 1.2f; // spin speed at the start of the latch, relative to SpinSpeed (it winds down to a stop)

        // ---- final explosion (when the latch ends): two rings of candies, the second turned half a step ----
        public static int ExplosionCount => 8;
        public static float ExplosionSpeed => 10f;
        public static float ExplosionDamageMultiplier => 0.9f; // of the chakram's damage, the damage a candy carries; the explosion's red and blue candies ignore the shredded enemy for SourceIgnoreTicks
        public static int ExplosionSecondDelayTicks => 10; // the second ring leaves this many ticks after the first
        public static int AfterimageTicks => 10;           // how long an afterimage lasts (it keeps fading after the chakram is gone)

        // ---- look ----
        public static Color GlowColor => new Color(255, 255, 255, 0);
        public static bool HaloEnabled => true;           // a glow in the candy kind's color behind each fruit (red, green, blue, yellow), so the kinds can be told apart
        public static float HaloScale => 1.6f;            // size of the outer glow layer relative to the fruit (the inner layer is halfway between this and 1)
        public static float HaloOpacity => 0.5f;          // brightness of the glow (it is added to the screen, so it only brightens)
        public static int FruitFrameCount => 3;           // a fruit item texture is this many cells stacked on top of each other; only the topmost is drawn
        public static float FruitDrawScale => 1f;         // size of a fruit candy's sprite (the vanilla item texture, drawn as it is)
        public static int RingDustCount => 8;             // dust ring at every candy ring
        public static float RingSoundVolume => 0.35f;
    }
}