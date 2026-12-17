using Microsoft.Xna.Framework;
using System;
using Terraria;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The hit test of a pair of blades that open like a mouth and snap shut (the Blood Butcherer's jaws, the Stylish Scissors): an enemy
    /// is touched when it overlaps the triangle between the pivot and the two open tips (the wedge), or the body rectangle from the player's
    /// center to the tip (so there is no blind spot right next to the player). Extracted from the Blood Butcherer when the Stylish Scissors
    /// needed the same test; the Blood Butcherer calls it with the same numbers as before.
    /// </summary>
    public static class WedgeHit
    {
        // A rectangle 'width' wide from start to end against the enemy's box (a separating axis test).
        public static bool BodyTouches(Rectangle box, Vector2 start, Vector2 end, float width)
        {
            if (width <= 0f)
                return false;
            Vector2 axis = end - start;
            float length = axis.Length();
            if (length < 1f)
                return false;
            axis /= length;
            Vector2 side = new Vector2(-axis.Y, axis.X);
            float halfWidth = width * 0.5f;

            // The rectangle's bounding box against the enemy's box (the world axes).
            float reachX = Math.Abs(side.X) * halfWidth;
            float reachY = Math.Abs(side.Y) * halfWidth;
            if (box.Right < Math.Min(start.X, end.X) - reachX || box.Left > Math.Max(start.X, end.X) + reachX
                || box.Bottom < Math.Min(start.Y, end.Y) - reachY || box.Top > Math.Max(start.Y, end.Y) + reachY)
                return false;

            // The enemy's box against the rectangle's own two axes (along the blade and across it).
            Vector2 half = new Vector2(box.Width, box.Height) * 0.5f;
            Vector2 offset = box.Center.ToVector2() - start;
            float alongExtent = Math.Abs(axis.X) * half.X + Math.Abs(axis.Y) * half.Y;
            float acrossExtent = Math.Abs(side.X) * half.X + Math.Abs(side.Y) * half.Y;
            float along = Vector2.Dot(offset, axis);
            float across = Vector2.Dot(offset, side);
            return along + alongExtent >= 0f && along - alongExtent <= length && Math.Abs(across) <= halfWidth + acrossExtent;
        }

        // The body rectangle (bodyStart to bodyEnd, bodyWidth wide) or the wedge: the triangle between 'apex' and the two tips, which are
        // 'length' away along 'direction' rotated by plus and minus spreadRadians.
        public static bool Touches(Rectangle box, Vector2 bodyStart, Vector2 bodyEnd, float bodyWidth, Vector2 apex, Vector2 direction, float length, float spreadRadians)
        {
            if (BodyTouches(box, bodyStart, bodyEnd, bodyWidth))
                return true;

            Vector2 a = apex;
            Vector2 b = apex + direction.RotatedBy(spreadRadians) * length;
            Vector2 c = apex + direction.RotatedBy(-spreadRadians) * length;

            // A boss's hitbox can swallow the whole wedge (the player stands inside it): none of its corners is in the triangle then, so the
            // triangle's own corners are tested against the box too.
            if (box.Contains(a.ToPoint()) || box.Contains(b.ToPoint()) || box.Contains(c.ToPoint()))
                return true;

            if (InTriangle(box.Center.ToVector2(), a, b, c)
                || InTriangle(box.TopLeft(), a, b, c) || InTriangle(box.TopRight(), a, b, c)
                || InTriangle(box.BottomLeft(), a, b, c) || InTriangle(box.BottomRight(), a, b, c))
                return true;

            // A thin enemy can cross an edge without having a corner inside.
            float point = 0f;
            return Collision.CheckAABBvLineCollision(box.TopLeft(), box.Size(), a, b, 4f, ref point)
                || Collision.CheckAABBvLineCollision(box.TopLeft(), box.Size(), b, c, 4f, ref point)
                || Collision.CheckAABBvLineCollision(box.TopLeft(), box.Size(), c, a, 4f, ref point);
        }

        public static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Side(p, a, b);
            float d2 = Side(p, b, c);
            float d3 = Side(p, c, a);
            bool negative = d1 < 0f || d2 < 0f || d3 < 0f;
            bool positive = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(negative && positive);
        }

        static float Side(Vector2 p, Vector2 a, Vector2 b)
        {
            return (p.X - b.X) * (a.Y - b.Y) - (a.X - b.X) * (p.Y - b.Y);
        }
    }
}