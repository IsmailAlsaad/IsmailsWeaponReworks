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
        public float Damping;      // part of the velocity (relative to the hand frame) kept per tick
        public float HandFrame;    // 0 = drag against the world (trails far behind a running player), 1 = fully in the hand's frame
        public float HeadMass;     // the head's mass, a link is 1
        public int Substeps;
        public int Iterations;
        public int LinkBoxPx;      // tile collision box of a link
        public int HeadBoxPx;      // tile collision box of the head
        public float Friction;     // part of the sliding velocity kept on a tile
        public float GravDir;      // the owner's gravDir
    }

    /// <summary>
    /// A chain hanging from a hand, one segment per chain link, with a heavier head (first user: the Chain Knife). World space verlet, so
    /// it has its own momentum. Node 0 is the head, the last node is the hand (pinned). The length can change every tick: links are added
    /// and removed at the hand end, and the segment at the hand takes the remainder. Visual and physics only, nothing is synced.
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

        /// <summary>One tick. Returns how hard the head hit a tile this tick (px per tick, 0 = no hit).</summary>
        public float Step(Vector2 hand, float newLength, float linkLength, in VerletChainSettings s)
        {
            link = Math.Max(4f, linkLength);
            length = Math.Max(0f, newLength);

            // First tick, or the player teleported.
            if (!Ready || Vector2.DistanceSquared(hand, lastHand) > 200f * 200f)
                Reset(hand, s.GravDir);
            Resize();

            int last = pos.Count - 1;
            int substeps = Math.Max(1, s.Substeps);
            Vector2 handStep = (hand - lastHand) / substeps;
            float damping = (float)Math.Pow(MathHelper.Clamp(s.Damping, 0f, 1f), 1.0 / substeps);
            Vector2 gravity = new Vector2(0f, s.Gravity * s.GravDir / (substeps * substeps));
            float headWeight = 1f / Math.Max(0.1f, s.HeadMass);
            float impact = 0f;

            for (int step = 1; step <= substeps; step++)
            {
                for (int i = 0; i < last; i++)
                {
                    Vector2 velocity = pos[i] - prev[i];
                    Vector2 frame = handStep * s.HandFrame;
                    velocity = frame + (velocity - frame) * damping + gravity;
                    prev[i] = pos[i];
                    pos[i] += velocity;
                }
                pos[last] = lastHand + handStep * step;
                prev[last] = pos[last];

                for (int iteration = 0; iteration < Math.Max(1, s.Iterations); iteration++)
                {
                    // from the hand outward, so the chain keeps its length even when the hand moves fast
                    for (int i = last - 1; i >= 0; i--)
                    {
                        Vector2 d = pos[i + 1] - pos[i];
                        float distance = d.Length();
                        if (distance < 0.0001f)
                            continue;
                        float wi = i == 0 ? headWeight : 1f;
                        float wj = i + 1 == last ? 0f : 1f;
                        Vector2 correction = d * ((distance - Rest(i)) / distance / (wi + wj));
                        pos[i] += correction * wi;
                        pos[i + 1] -= correction * wj;
                    }
                }

                // tiles: each node travels from where it started the substep to where it wants to be
                for (int i = 0; i < last; i++)
                {
                    int box = i == 0 ? s.HeadBoxPx : s.LinkBoxPx;
                    Vector2 half = new Vector2(box * 0.5f);
                    Vector2 move = pos[i] - prev[i];
                    Vector2 allowed = Collision.TileCollision(prev[i] - half, move, box, box, false, false, (int)s.GravDir);
                    bool blockedX = Math.Abs(allowed.X - move.X) > 0.001f;
                    bool blockedY = Math.Abs(allowed.Y - move.Y) > 0.001f;
                    if (!blockedX && !blockedY)
                        continue;
                    if (i == 0)
                        impact = Math.Max(impact, Math.Max(blockedX ? Math.Abs(move.X) : 0f, blockedY ? Math.Abs(move.Y) : 0f) * substeps);
                    pos[i] = prev[i] + allowed;
                    Vector2 kept = new Vector2(blockedX ? 0f : allowed.X * s.Friction, blockedY ? 0f : allowed.Y * s.Friction);
                    prev[i] = pos[i] - kept;
                }
            }
            lastHand = hand;

            // A node stuck far behind a block would stretch the chain without end: lay it straight again.
            if (Vector2.Distance(pos[0], hand) > length * 1.6f + 24f)
                Reset(hand, s.GravDir);
            return impact;
        }
    }
}