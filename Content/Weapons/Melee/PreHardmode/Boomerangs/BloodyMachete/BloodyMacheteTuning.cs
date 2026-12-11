using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.BloodyMachete
{
    public static class BloodyMacheteTuning
    {
        // ---- damage ----
        public static float ThrowDamageFactor => 1f;      // the flying blade, times the item's damage
        public static float ReturnDamageFactor => 1f;     // the blade flying back
        public static float ThrowKnockbackFactor => 1f;
        public static float ReturnKnockbackFactor => 0.5f;
        public static float FrenzyDamageFactor => 0.6f;   // each frenzy hit while latched
        public static float SnapDamageFactor => 1f;       // the last hit
        public static float SnapKnockbackFactor => 1f;
        public static int BleedTicks => 300;              // Bleeding after the snap (damage per second: Common/BleedNPC)

        // ---- hitbox ----
        public static int HitboxPx => 40;                 // the square hitbox around the middle of the blade
        public static float BladeLengthPx => 44f;         // hilt to tip: used for landing, sinking and the in-hand pose
        public static bool ShowHitboxDebug => false;      // true: a magenta outline of the hitbox and a dot on the tip

        // ---- sprite ----
        public static float DrawScale => 1f;
        public static float SpriteTipAngleDeg => -45f;    // where the tip points in the PNG (0 = right, -90 = up, -45 = up and right)
        public static float GripPx => 6f;                 // how far up from the end of the handle the hand holds it

        // ---- the throw ----
        public static int ThrowWindupTicks => 9;
        public static int ThrowSnapTicks => 6;            // released on the last tick
        public static int ThrowRecoverTicks => 10;
        public static float ThrowRestArmDeg => 25f;
        public static float ThrowRaisedArmDeg => -110f;
        public static float ThrowAvgSpeed => 12f;         // lower = a higher, slower arc
        public static int ThrowMinFlightTicks => 12;
        public static float ThrowMaxSpeed => 26f;

        // ---- flight ----
        public static float Gravity => 0.35f;
        public static float MaxFallSpeed => 18f;
        public static float SpinPerSpeed => 0.035f;       // radians per tick for every pixel per tick of speed
        public static float WallBounce => 0.5f;           // sideways speed kept (reversed) off a wall
        public static float WallReachPx => 16f;           // how far ahead of its middle the blade touches a wall
        public static float BounceMinSpeed => 1.5f;       // slower sideways touches bounce silently
        public static float BounceShake => 1.5f;
        public static float BloodFlickChance => 0.25f;    // per tick in flight

        // ---- implant ----
        public static float SinkPx => 14f;                // how far the tip sinks below the surface
        public static int VibrateTicks => 28;
        public static float VibrateDeg => 13f;
        public static float VibrateSpeed => 1.9f;         // radians of the shake cycle per tick
        public static float VibrateJitterPx => 1f;
        public static int ImplantTicks => 36;             // then it returns by itself
        public static float ImpactShake => 2.5f;

        // ---- white sparks ----
        public static int SparkCount => 6;
        public static float SparkSpreadDeg => 80f;
        public static float SparkMinSpeed => 3f;
        public static float SparkMaxSpeed => 8f;
        public static Color SparkColor => new Color(127, 127, 127);
        public static Color SparkEndColor => new Color(0, 0, 0);

        // ---- return ----
        public static float ReturnStartSpeed => 6f;
        public static float ReturnAcceleration => 1.1f;
        public static float ReturnMaxSpeed => 22f;
        public static float ReturnCatchDistance => 28f;
        public static int ReturnTurnTicks => 7;           // time to swing the tip round to face away from the player
        public static int ReturnTimeoutTicks => 600;
        public static float MaxDistancePx => 2400f;       // farther than this it returns

        // ---- latch ----
        public static float LatchSinkPx => 10f;           // how far the tip sits inside the enemy
        public static bool LatchBehindEnemy => true;      // true: the enemy is drawn over the sunk tip
        public static int StillTicks => 20;               // the pause
        public static int FrenzyTicks => 65;             // then the frenzy, ending in the snap
        public static int FrenzyFirstInterval => 10;      // ticks between hits at the start ...
        public static int FrenzyLastInterval => 2;        // ... and at the end (about 12 hits)
        public static float FrenzyShakePx => 4f;          // at full frenzy
        public static float FrenzyShakeDeg => 8f;
        public static float FrenzyShakeSpeed => 2.1f;     // radians of the shake cycle per tick

        // ---- outline and afterimages ----
        public static float OutlineMinPx => 1f;
        public static float OutlineMaxPx => 5f;
        public static float OutlineGlowScale => 1.25f;
        public static Color OutlineColor => new Color(220, 20, 20, 0);
        public static Color OutlineCoreColor => new Color(255, 90, 70, 0);
        public static int EchoFirstInterval => 16;        // ticks between afterimages at the start ...
        public static int EchoLastInterval => 5;          // ... and at the end
        public static float EchoFirstScale => 1.3f;       // how big one grows before it is gone, at the start ...
        public static float EchoLastScale => 2.2f;        // ... and at the end
        public static int EchoLifeTicks => 16;
        public static Color EchoColor => new Color(200, 15, 15, 0);

        // ---- snap and fast return ----
        public static float SnapShake => 7f;
        public static float SnapReturnStartSpeed => 18f;
        public static float SnapReturnAcceleration => 3f;
        public static float SnapReturnMaxSpeed => 40f;
        public static int SnapReturnTurnTicks => 3;

        // ---- trail of the fast return ----
        public static int TrailLifeTicks => 14;
        public static float TrailWidth => 10f;
        public static Color TrailHeadColor => new Color(210, 15, 15);
        public static Color TrailTailColor => new Color(255, 255, 255);
    }
}
