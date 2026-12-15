using System;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The easing and aim-tilt math of a timed held-projectile swing. Extracted from the Tentacle Spike when the Purple Clubberfish needed
    /// the same functions. Pure math, no state; the weapons keep their own timelines and poses.
    /// </summary>
    public static class SwingMath
    {
        /// <summary>How far through a phase that starts at tick 'from' and lasts 'length' ticks we are at time t: 0 before it, 1 after it.</summary>
        public static float Part(float t, float from, int length) => MathHelper.Clamp((t - from) / Math.Max(1, length), 0f, 1f);

        public static float Smooth(float x) => MathHelper.SmoothStep(0f, 1f, x);

        /// <summary>Speeds up evenly until 'peak' (0..1 through the swing), then slows evenly to a full stop. x runs 0..1, so does the result.</summary>
        public static float Swing(float x, float peak)
        {
            peak = MathHelper.Clamp(peak, 0.05f, 0.95f);
            return x < peak ? x * x / peak : 1f - (1f - x) * (1f - x) / (1f - peak);
        }

        /// <summary>The tilt (radians, facing-local) a swing takes toward the cursor angle 'aim' (a world angle), never more than maxDeg.</summary>
        public static float PitchOf(float aim, float maxDeg)
        {
            float local = MathHelper.WrapAngle(Math.Cos(aim) >= 0.0 ? aim : MathHelper.Pi - aim);
            float max = MathHelper.ToRadians(maxDeg);
            return MathHelper.Clamp(local, -max, max);
        }
    }
}