using Microsoft.Xna.Framework;
using System;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The overhand throw of a blade (the Phaseblade and the Bloody Machete): the arm winds back and up, whips to point at the cursor, then
    /// settles, and the launch velocity of an arc that passes through the cursor. Arm and blade angles are facing-local (see HeldSwordPose),
    /// pure functions of the time, so every machine computes the same pose. Extracted from PhasebladeSwingProjectile.
    /// </summary>
    public static class ThrowArc
    {
        // The facing-local arm angle that points along the world angle 'aim'.
        public static float AimArm(int facing, float aim)
        {
            return MathHelper.WrapAngle(HeldSwordPose.ToWorld(facing, aim));
        }

        // Winds back with a cubic ease-out, whips forward (accelerating) and releases on tick windupTicks + snapTicks, then settles.
        public static float Arm(float time, float startArm, float raisedArm, float aimArm, float restArm, int windupTicks, int snapTicks, int recoverTicks)
        {
            float windup = Math.Max(1, windupTicks);
            float snap = Math.Max(1, snapTicks);
            int release = windupTicks + snapTicks;
            if (time < windup)
            {
                float k = MathHelper.Clamp(time / windup, 0f, 1f);
                return MathHelper.Lerp(startArm, raisedArm, 1f - (float)Math.Pow(1f - k, 3));
            }
            if (time < release)
            {
                float k = MathHelper.Clamp((time - windup) / snap, 0f, 1f);
                return MathHelper.Lerp(raisedArm, aimArm, k * k);
            }
            float settle = MathHelper.SmoothStep(0f, 1f, (time - release) / Math.Max(1, recoverTicks));
            return MathHelper.Lerp(aimArm, restArm, settle);
        }

        // The blade's own angle: point-up while the arm winds back, then it swings round to point along the arm as it lets go.
        public static float Blade(float time, float aimArm, int windupTicks, int snapTicks)
        {
            float windup = Math.Max(1, windupTicks);
            float snap = Math.Max(1, snapTicks);
            if (time < windup)
                return -MathHelper.PiOver2;
            float k = MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp((time - windup) / snap, 0f, 1f));
            return MathHelper.Lerp(-MathHelper.PiOver2, aimArm, k);
        }

        // The launch velocity of an arc that passes through 'target': the flight time is the distance over avgSpeed, and the vertical speed makes
        // up for the gravity picked up on the way (added once per tick before the move, so after n ticks it has fallen g * n * (n + 1) / 2).
        // A target too far for maxSpeed is landed short of.
        public static Vector2 Velocity(Vector2 from, Vector2 target, float gravity, float avgSpeed, int minFlightTicks, float maxSpeed)
        {
            Vector2 toTarget = target - from;
            float flight = Math.Max(minFlightTicks, toTarget.Length() / Math.Max(0.1f, avgSpeed));
            Vector2 velocity = new Vector2(toTarget.X / flight, toTarget.Y / flight - gravity * (flight + 1f) * 0.5f);
            float speed = velocity.Length();
            if (speed > maxSpeed)
                velocity *= maxSpeed / speed;
            return velocity;
        }
    }
}
