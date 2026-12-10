namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>Every number of the Breathing Reed. All are properties so hot reload can change them.</summary>
    public static class BreathingReedTuning
    {
        // ---- damage (nothing deals damage yet; the water bubbles of patch 2 put their numbers here) ----

        // ---- pose ----
        public static float ReedLength => 68;          // mouth to tip in pixels (the sprite is stretched to match)
        public static float MouthX => 6f;               // mouth, forward from the player's center
        public static float MouthY => -6f;              // mouth, down from the player's center (negative = up)
        public static float GripFraction => 0.45f;      // where along the reed the front hand holds it
        public static float SpriteTurnDeg => 0f;        // extra rotation if the sprite sits crooked (180 = swap the ends)
        public static float AimEase => 0.4f;            // how fast other players' view follows the synced aim

        // ---- breath ----
        public static float BlowSeconds => 5f;          // a full breath meter lasts this long while blowing
        public static int CoughTicks => 40;

        // ---- push hitbox: a cone starting at the tip (does not change what you see) ----
        public static float PushRange => 100f;          // 11 tiles
        public static float PushHalfAngleDeg => 18f;
        public static float PushStartWidth => 10f;      // half width of the cone right at the tip
        public static float PushAccel => 0.6f;          // speed added per tick at the tip (before the enemy's knockback resistance)
        public static float PushMaxSpeed => 7f;         // the air never pushes an enemy faster than this
        public static float PushFarStrength => 0f;   // strength left at the far end (1 = no falloff)
        public static bool PushNeedsLineOfSight => true;
        public static int NetUpdateTicks => 6;          // how often the server re-syncs a pushed enemy

        // ---- effects ----
        public static int AirDustPerTick => 2;
        public static float AirDustSpeed => 9f;
        public static float AirDustSpreadDeg => 12f;
        public static int BlowSoundTicks => 9;

        // ---- debug ----
        public static bool ShowHitboxDebug => false;    // magenta outline of the push cone
    }
}