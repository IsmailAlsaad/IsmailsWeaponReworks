namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>
    /// Every number of the Tentacle Spike. Angles are degrees for a player facing right: 0 = forward, positive = down, -90 = straight up.
    /// "Arm" is the arm, "Blade" the direction the handle of the tentacle points. Times are ticks at 1x melee speed.
    /// Properties, so hot reload can tweak them.
    /// </summary>
    public static class TentacleSpikeTuning
    {
        // ---- poses ----
        public static float ReadyArmDeg => 50f;        // where the cycle starts and ends
        public static float ReadyBladeDeg => 20f;
        public static float RaisedArmDeg => -130f;     // wound up, before the down swing
        public static float RaisedBladeDeg => -145f;
        public static float LowArmDeg => 55f;          // end of the down swing
        public static float LowBladeDeg => 70f;
        public static float LowDriftDeg => 8f;         // how much further it sags while it rests there
        public static float TopArmDeg => -120f;        // end of the up swing
        public static float TopBladeDeg => -130f;
        public static float TopDriftDeg => -8f;
        public static float AimTiltMaxDeg => 50f;      // how far the swings tilt toward the cursor

        // ---- timing ----
        public static int GrowTicks => 14;             // grows in the hand while it winds up
        public static int DownTicks => 14;
        public static int DownHoldTicks => 9;
        public static int UpTicks => 14;
        public static int UpHoldTicks => 8;
        public static int ShrinkTicks => 10;
        public static int PauseTicks => 16;            // empty hand before the next cycle
        public static float StrikeWeight => 1.6f;      // 1 = even ease; higher = slower start and a harder finish (heavier)

        // ---- the bend ----
        public static float LagTicks => 6f;            // how far behind the handle the tip is
        public static float LagPower => 1.3f;          // 1 = the delay grows evenly along the tentacle; higher = the handle half stays stiffer
        public static float MaxBendDeg => 115f;        // the tip never bends further than this from the handle
        public static float WhipDeg => 28f;            // the tip's flick past the end of a swing
        public static int WhipTicks => 10;
        public static float CurlDeg => 200f;           // how curled it is while tiny (unfurls as it grows)
        public static int Segments => 14;              // cross sections of the bent mesh

        // ---- blade ----
        public static float SwordScale => 1.1f;
        public static float GripOffset => 8f;          // how far up the handle the hand holds it (sprite pixels)
        public static float HitStart => 0.1f;          // the part of the length that hits (0 = hand, 1 = tip)
        public static float HitWidth => 22f;
        public static int SweepHitSteps => 6;          // poses tested across one tick's motion
        public static float SwingDamageMultiplier => 1f;
        public static bool ShowHitboxDebug => false;

        // ---- trails: a few narrow ones at random spots ----
        public static int TrailMinCount => 2;
        public static int TrailMaxCount => 3;
        public static float TrailFrom => 0.3f;         // the spots are picked between these (0 = hand, 1 = tip)
        public static float TrailTo => 0.97f;
        public static float TrailMinWidthPx => 4f;
        public static float TrailMaxWidthPx => 10f;
        public static int TrailSamplesPerTick => 6;
        public static int TrailLifeTicks => 11;
        public static float TrailOpacity => 0.8f;
        public static float TrailTaper => 0.5f;        // how much of the trail narrows toward its old end
        public static float TrailFeatherPx => 2f;

        // ---- feel ----
        public static float HitShake => 3f;
        public static float HitSoundVolume => 0.7f;
    }
}