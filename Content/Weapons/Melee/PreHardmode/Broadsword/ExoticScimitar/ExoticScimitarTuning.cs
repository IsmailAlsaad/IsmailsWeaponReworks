namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ExoticScimitar
{
    /// <summary>
    /// Every number of the Exotic Scimitar. Angles are degrees for a player facing right: 0 = forward, positive = down, -90 = straight up.
    /// "Arm" is the arm, "Blade" the direction the blade points. Times are ticks at 1x melee speed. Properties, so hot reload can tweak them.
    /// </summary>
    public static class ExoticScimitarTuning
    {
        // ---- poses ----
        public static float ReadyArmDeg => 80f;        // tucked: hand down ...
        public static float ReadyBladeDeg => 165f;     // ... blade pointing back
        public static float FaceArmDeg => -15f;        // up swing: the hand in front of the face
        public static float FaceArmEndDeg => -35f;     // ... drifting up to here while the blade spins
        public static float TopArmDeg => -125f;        // the hand above the head
        public static float TopBladeDeg => -150f;
        public static float CockArmDeg => -135f;       // the small pull back before the down swing
        public static float CockBladeDeg => -162f;
        public static float DropArmDeg => -25f;        // down swing: where the hand slows for the spin ...
        public static float DropArmEndDeg => -5f;      // ... and where it drifts to
        public static float DropBladeDeg => -20f;
        public static float AimTiltMaxDeg => 50f;      // how far the swing tilts up or down toward the cursor

        // ---- timing ----
        public static int RiseTicks => 10;
        public static int SpinTicks => 21;             // the whole spin (all turns)
        public static int FinishUpTicks => 8;
        public static int ReturnTicks => 16;           // released: back to tucked
        public static int CockTicks => 4;
        public static int DropTicks => 8;
        public static int FinishDownTicks => 10;
        public static int SpinTurns => 3;              // turns at 1x melee speed: SpinTurns x speed, rounded, then clamped
        public static int MinSpinTurns => 2;
        public static int MaxSpinTurns => 5;
        public static bool SpeedScalesTiming => true;  // false: melee speed changes only the number of turns, not how fast the swing plays
        public static float SpinEase => 0.4f;          // 0 = the blade spins at a constant speed, 1 = eases in and out

        // ---- blade ----
        public static float SwordScale => 1.3f;
        public static float BladeLengthScale => 0.9f; // of the sprite's diagonal
        public static float GripOffset => 0f;          // how far up the handle the hand holds it (sprite pixels)
        public static float HitStart => 0f;           // where the hit line begins along the blade (0 = hand, 1 = tip)
        public static float HitEnd => 1.1f;             // where it ends (above 1 reaches past the tip)
        public static float HitWidth => 20f;          // full thickness of the hit line (x the sword's scale)
        public static int SweepHitSteps => 10;        // lines tested across one tick's motion; raise it if fast spins skip enemies
        public static bool ShowHitboxDebug => false;  // DEBUG: the tested hit lines, one color per turn, with the turn number

        // ---- sound ----
        public static float HitSoundVolume => 0.6f;   // the metal hit; at most one per turn of the blade

        // ---- damage ----
        public static float SpinDamageMultiplier => 1f;   // every hit of the spin, this hard
        public static float SpinHitsPerTurn => 1.5f;        // one enemy's hit timer in the spin: hits per the time of 1 full turn (0.5 = every 2 turns)
        public static float SpinKnockbackMultiplier => 0.8f;

        // ---- the heavy white trail ----
        public static int TrailSamplesPerTick => 9;
        public static int TrailLifeTicks => 10;
        public static float TrailPixel => 2f;
        public static float TrailOpacity => 0.85f;
        public static float TrailInnerFade => 0.65f;   // how much fainter the hand side is (0..1)
        public static float TrailOuter => 1.05f;       // past the tip
        public static float TrailInner => 0.25f;       // how far down toward the hand it reaches
        public static int TrailExpandTicks => 6;
        public static int TrailRails => 8;

        // ---- extras ----
        public static int SpinGhosts => 2;             // see-through copies of the blade during the spin
        public static float SpinGhostSpacing => 0.5f;  // ticks between them
        public static float SpinGhostOpacity => 0.35f;
        public static float DustChance => 0.6f;
        public static float Light => 0.6f;
        public static int RemoteLingerTicks => 4;      // other players hold the last pose this long, so a late packet leaves no gap
    }
}