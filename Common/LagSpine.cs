using System;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// What LagSpine needs from a weapon: the numbers of the bend and two small questions only the weapon can answer.
    /// The weapon implements it explicitly (its tuning stays in its own Tuning class).
    /// </summary>
    public interface ILagSpineSource
    {
        float LagTicks { get; }      // how far behind the handle the tip is
        float LagPower { get; }      // 1 = the delay grows evenly along the spine; higher = the handle half stays stiffer
        float MaxBendDeg { get; }    // the tip never bends further than this from the handle
        float CurlDeg { get; }       // how curled it is while tiny (unfurls as it grows); 0 = never

        /// <summary>The handle's angle (degrees, facing right) at the earlier time 'past', plus anything that grows along the spine (a flick).</summary>
        float DraggedAngle(float past, float along);

        /// <summary>The world direction of a spine segment at angle 'degrees' (facing right) at weapon time t.</summary>
        Vector2 DirectionOf(float degrees, float t);
    }

    /// <summary>
    /// A bent, dragging spine: every point further from the hand copies the angle the handle had a little earlier, so the weapon lags
    /// behind the hand and bends. Extracted from the Tentacle Spike when the Purple Clubberfish needed the same thing. Pure math.
    /// </summary>
    public static class LagSpine
    {
        /// <summary>The angle (degrees) of the spine at 'along' (0 = hand, 1 = tip) at weapon time t. grow: 1 = full size, below 1 it curls.</summary>
        public static float AngleAt(ILagSpineSource source, float t, float along, float handle, float grow)
        {
            float past = Math.Max(0f, t - source.LagTicks * MathF.Pow(along, source.LagPower));
            float dragged = source.DraggedAngle(past, along);
            float max = source.MaxBendDeg;
            float bend = MathHelper.Clamp(dragged - handle, -max, max);
            return handle + bend + source.CurlDeg * along * Math.Max(0f, 1f - grow);
        }

        /// <summary>Fills 'points' (count of them, made if the length is wrong) from 'start', each segment 'step' long.</summary>
        public static void Build(ILagSpineSource source, float t, Vector2 start, float step, float handle, float grow, ref Vector2[] points, int count)
        {
            if (points.Length != count)
                points = new Vector2[count];
            points[0] = start;
            for (int i = 1; i < count; i++)
            {
                float along = (i - 0.5f) / (count - 1);
                float angle = AngleAt(source, t, along, handle, grow);
                points[i] = points[i - 1] + source.DirectionOf(angle, t) * step;
            }
        }

        /// <summary>The point at 'along' (0 = first, 1 = last) of a spine.</summary>
        public static Vector2 PointOn(Vector2[] points, float along)
        {
            float x = MathHelper.Clamp(along, 0f, 1f) * (points.Length - 1);
            int i = Math.Min(points.Length - 2, (int)x);
            return Vector2.Lerp(points[i], points[i + 1], x - i);
        }
    }
}