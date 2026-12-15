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
        public static float LowArmDeg => 55f;          // where the cycle starts (before the up swing) and ends (after the down swing)
        public static float LowBladeDeg => 70f;
        public static float TopArmDeg => -120f;        // end of the up swing
        public static float TopBladeDeg => -130f;
        public static float TopDriftDeg => -8f;        // how much further it goes while it turns round
        public static float AimTiltMaxDeg => 50f;      // how far the swings tilt toward the cursor

        // ---- timing: up swing, a short turn, down swing ----
        public static int GrowTicks => 9;              // grows in the hand during the start of the up swing
        public static int UpTicks => 12;
        public static int TurnTicks => 4;              // at the top
        public static int DownTicks => 20;             // includes the hand slowing to a stop
        public static int ShrinkTicks => 11;           // the last ticks of the down swing: size 0 as the hand stops
        public static int PauseTicks => 16;            // empty hand after the down swing, before the next pair
        public static int ArmDropTicks => 6;           // start of the pause: the arm eases down to hanging, then is the player's own again
        public static float UpPeak => 0.65f;           // when in the swing the hand is fastest (0..1): higher = heavier start, harder stop
        public static float DownPeak => 0.35f;          // lower = a longer slow-down at the end
        public static float MinHitSize => 0.25f;       // smaller than this it can't hit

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

        // ---- the spikes ----
        public static int SpikesPerSwing => 2;         // at most this many leave the tentacle per swing, into different enemies
        public static int MaxSpikes => 12;              // per player, out of the tentacle (in enemies, in tiles, flying); a new one pushes out the oldest
        public static int SpikesPerEnemy => 2;         // counting every player; one more bounces off
        public static int SpikeDps => 4;               // damage per second of each stuck spike
        public static int SpikeStickTicks => 240;      // how long it stays in an enemy
        public static int SpikeTileTicks => 180;       // how long it stays in a tile
        public static int SpikeFlyTicks => 240;        // a bounced one that meets nothing is gone after this
        public static int SpikeFadeTicks => 0;        // fades over its last ticks
        public static float SpikeScale => 1f;
        public static float SpikeSink => 0.15f;        // how far from the point of contact toward the enemy's middle it lodges (0..1)
        public static int SpikeBuryPx => 6;            // sprite pixels of the tip hidden while stuck
        public static float SpikeQuiverDeg => 16f;     // the shake when it lands
        public static float BounceSpeed => 7f;
        public static float BounceUp => 4f;
        public static float BounceSpread => 0.5f;      // radians
        public static float SpikeGravity => 0.3f;
        public static float SpikeMaxFall => 16f;
        public static int SpikeSpinTicks => 0;        // the tumble after a bounce
        public static float SpikeTrailWidthPx => 6f;
        public static float SpikeBasePx => 3f;         // on the blade: how far from the middle of the tentacle its base sits
        public static float SpikeLeanDeg => 30f;       // on the blade: how far it leans toward the tip (0 = straight out)

        // ---- where the 3 spikes sit ----
        public static float Spike1Along => 0.5f;       // 0 = hand, 1 = tip
        public static float Spike2Along => 0.7f;
        public static float Spike3Along => 0.9f;
        public static float SpikeSidePx => 7f;         // how far from the middle of the tentacle (for the trails)

        // ---- one trail per spike, in the look of the thrown Falcon Blade's ----
        public static float TrailWidthPx => 10f;
        public static int TrailSamplesPerTick => 6;
        public static int TrailLifeTicks => 16;
        public static float TrailOpacity => 0.85f;
        public static float TrailWhiteAt => 0.75f;     // how far down the trail (0..1) the purple has turned fully white

        // ---- feel ----
        public static float HitShake => 3f;
        public static float HitSoundVolume => 0.7f;
    }
}