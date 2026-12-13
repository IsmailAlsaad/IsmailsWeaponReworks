using Terraria;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>Every number of the Breathing Reed. All are properties so hot reload can change them.</summary>
    public static class BreathingReedTuning
    {
        // ---- water bubbles ----
        public static float BubbleDamageMult => 0.3f;     // times the reed's (vanilla) weapon damage
        public static float BubbleKnockback => 1f;
        public static int BubbleEveryTicks => 6;
        public static int MaxBubbles => 30;             // per player
        public static int BubbleLifeTicks => Main.rand.Next(80,160);
        public static float BubbleSpeed => 4f;
        public static float BubbleSpreadDeg => 10f;
        public static float BubbleDrag => 0.97f;        // speed kept per tick
        public static float BubbleRise => 0.04f;        // upward speed gained per tick
        public static float BubbleWobblePx => 0.8f;
        public static float BubbleScale => 0.8f;

        // ---- propulsion (mouth and tip under water) ----
        public static float PropelAccel => 0.35f;       // speed added per tick, away from the aim
        public static float PropelMaxSpeed => 8f;       // water halves how far this actually moves you
        public static int PropelSyncTicks => 6;

        // ---- pose ----
        public static float ReedLength => 68;          // mouth to tip in pixels (the sprite is stretched to match)
        public static float MouthX => 2f;               // mouth, forward from the player's center
        public static float MouthY => -4f;              // mouth, down from the player's center (negative = up)
        public static float ReedOffset => 0f;           // slides the whole reed along its length (pixels, positive = away from the mouth)
        public static float ArmReach => 10f;            // shoulder to hand; the hand grips wherever this meets the reed
        public static float ShakeStartFraction => 0.3f; // the reed starts shaking below this much breath
        public static float ShakeDeg => 3f;             // shake when almost empty
        public static float SpriteTurnDeg => 0f;        // extra rotation if the sprite sits crooked (180 = swap the ends)
        public static float AimEase => 0.4f;           // how fast the reed follows the aim (per tick, 0..1; 1 = instant), like the idle swords
        public static float IdleBobDeg => 0f;           // slow breathing sway while standing still and not blowing
        public static int IdleBobTicks => 90;

        // ---- breath ----
        public static float BlowSeconds => 6.5f;          // a full breath meter lasts this long while blowing
        public static int CoughTicks => 40;
        public static float BreathRecoverSeconds => 2f; // empty meter to full while breathing air (1.1 is about vanilla)
        public static float InhaleMinLost => 0.15f;       // fraction of the meter that must be spent for an inhale sound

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
        public static float BlowVolume => 0.8f;
        public static float BubblingVolume => 0.4f;
        public static float LoopOverlapFraction => 0.15f; // how much of each blow / bubbling track crossfades into its next play
        public static float BlowFadeSeconds => 0.5f;
        public static float CoughVolume => 0.9f;
        public static float InhaleVolume => 0.9f;
        public static float DustDrag => 0.92f;          // speed kept per tick
        public static float DustShrink => 0.05f;        // scale lost per tick
        public static float DustDeflect => 0f;        // speed kept along a block it hits (0 = stops there)

        // ---- debug ----
        public static bool ShowHitboxDebug => false;    // magenta outline of the push cone
    }
}