using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace IsmailsWeaponReworks.Common.Chain
{
    /// <summary>The numbers of a VerletChain, filled by the weapon's Tuning every tick so hot reload reaches them.</summary>
    public struct VerletChainSettings
    {
        public float Gravity;      // px per tick per tick
        public float Damping;      // part of the velocity kept per tick
        public float HeadMass;     // the head's mass, a link is 1
        public int Iterations;     // constraint passes per tick
        public float GravDir;      // the owner's gravDir
    }

    /// <summary>
    /// A chain hanging from a hand, one segment per chain link, with a heavier head (first user: the Chain Knife). Plain world space verlet:
    /// move every point by its own velocity plus gravity, then pull the segments back to length. Node 0 is the head, the last node is the
    /// hand (pinned). The length can change every tick: links are added and removed at the hand end, and the segment at the hand takes the
    /// remainder. Visual and physics only, nothing is synced.
    /// </summary>
    public class VerletChain
    {
        readonly List<Vector2> pos = new List<Vector2>();
        readonly List<Vector2> prev = new List<Vector2>();
        Vector2 lastHand;
        float link = 8f;
        float length;

        public int Count => pos.Count;
        public Vector2 this[int i] => pos[i];
        public Vector2 Head => pos[0];
        public bool Ready => pos.Count > 1;

        // No tile contact yet: the free chain passes through blocks.
        public bool HeadTouching => false;
        public Vector2 TouchNormal => Vector2.Zero;

        // Only fully solid tiles: platforms, tables and other top-solid or non-solid blocks are passed through.
        static bool Solid(Vector2 center, int box) => Collision.SolidCollision(center - new Vector2(box * 0.5f), box, box);

        // Moves a box by 'move', one axis at a time in small pieces, stopping at solid tiles (the weapon's driven head).
        public static Vector2 Move(Vector2 from, Vector2 move, int box, out bool blockedX, out bool blockedY)
        {
            blockedX = false;
            blockedY = false;
            if (Solid(from, box))
                return move;   // already inside a block: let it get out
            int pieces = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(move.X), Math.Abs(move.Y)) / 4f));
            Vector2 piece = move / pieces;
            Vector2 done = Vector2.Zero;
            for (int i = 0; i < pieces; i++)
            {
                if (!blockedX)
                {
                    if (Solid(from + done + new Vector2(piece.X, 0f), box))
                        blockedX = true;
                    else
                        done.X += piece.X;
                }
                if (!blockedY)
                {
                    if (Solid(from + done + new Vector2(0f, piece.Y), box))
                        blockedY = true;
                    else
                        done.Y += piece.Y;
                }
            }
            return done;
        }

        // Give a free head a velocity (px per tick), for the tick a driven head is let go.
        public void SetHeadVelocity(Vector2 perTick)
        {
            if (Ready)
                prev[0] = pos[0] - perTick;
        }

        void Reset(Vector2 hand, float gravDir)
        {
            pos.Clear();
            prev.Clear();
            int segments = Segments();
            for (int i = 0; i <= segments; i++)
            {
                // hanging straight down from the hand, head first
                Vector2 p = hand + new Vector2(0f, Math.Max(0f, length - i * link) * gravDir);
                if (i == segments)
                    p = hand;
                pos.Add(p);
                prev.Add(p);
            }
            lastHand = hand;
        }

        int Segments() => Math.Max(1, (int)Math.Ceiling(length / link - 0.001f));

        void Resize()
        {
            int wanted = Segments() + 1;
            while (pos.Count < wanted)
            {
                pos.Insert(pos.Count - 1, pos[pos.Count - 1]);
                prev.Insert(prev.Count - 1, prev[prev.Count - 1]);
            }
            while (pos.Count > wanted)
            {
                pos.RemoveAt(pos.Count - 2);
                prev.RemoveAt(prev.Count - 2);
            }
        }

        float Rest(int segment) => segment < pos.Count - 2 ? link : Math.Max(0f, length - link * (pos.Count - 2));

        /// <summary>One tick. Returns how hard the head hit a tile (always 0 while the free chain has no tile collision).</summary>
        /// <param name="pinnedHead">Where the weapon drives the head this tick (a spin, a throw); null = the head swings freely.</param>
        public float Step(Vector2 hand, float newLength, float linkLength, in VerletChainSettings s, Vector2? pinnedHead = null)
        {
            link = Math.Max(4f, linkLength);
            length = Math.Max(0f, newLength);

            // First tick, or the player teleported.
            if (!Ready || Vector2.DistanceSquared(hand, lastHand) > 200f * 200f)
                Reset(hand, s.GravDir);
            Resize();

            int last = pos.Count - 1;
            bool driven = pinnedHead.HasValue;
            float damping = MathHelper.Clamp(s.Damping, 0f, 1f);
            Vector2 gravity = new Vector2(0f, s.Gravity * s.GravDir);

            for (int i = 0; i < last; i++)
            {
                Vector2 velocity = (pos[i] - prev[i]) * damping;
                prev[i] = pos[i];
                pos[i] += velocity + gravity;
            }
            if (driven)
                pos[0] = pinnedHead.Value;
            prev[last] = pos[last];
            pos[last] = hand;
            lastHand = hand;

            float headWeight = driven ? 0f : 1f / Math.Max(0.1f, s.HeadMass);
            for (int iteration = 0; iteration < Math.Max(1, s.Iterations); iteration++)
            {
                // from the hand outward, so the chain keeps its length even when the hand moves fast
                for (int i = last - 1; i >= 0; i--)
                {
                    Vector2 d = pos[i + 1] - pos[i];
                    float distance = d.Length();
                    // a chain only pulls: closer than its length it goes slack
                    if (distance < 0.0001f || distance <= Rest(i))
                        continue;
                    float wi = i == 0 ? headWeight : 1f;
                    float wj = i + 1 == last ? 0f : 1f;
                    if (wi + wj <= 0f)
                        continue;
                    Vector2 correction = d * ((distance - Rest(i)) / distance / (wi + wj));
                    pos[i] += correction * wi;
                    pos[i + 1] -= correction * wj;
                }
            }
            return 0f;
        }
    }
}