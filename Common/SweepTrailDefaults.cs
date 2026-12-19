namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The shared numbers every SweepTrail style falls back on. Properties, so hot reload can tweak them.
    /// </summary>
    public static class SweepTrailDefaults
    {
        /// <summary>
        /// The taper at the start of a swing trail: the first sample of a trail is laid with width 0 and every later one is thicker, growing
        /// linearly until it spawns at full width after this many ticks (so the trail starts as a point instead of a hard line). 0 = full width from
        /// the first sample. This is what every SweepTrailStyle uses unless it overrides WidthRampTicks with a number of its own (a weapon's
        /// Tuning, like the Bat Bat's SwingTrailRampTicks).
        /// </summary>
        public static int RampTicks => 6;
    }
}