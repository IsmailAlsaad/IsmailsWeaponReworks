using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The ways a weapon moves the PLAYER: DragPlayer (a pull or a recoil, the way a grappling hook drags: vanilla collision still stops the player at
    /// blocks, no fall damage), Protect (i-frames without the blink) and the rope (SetRope: the player hangs from a pivot and swings like a pendulum).
    /// Moved over from the Combat Wrench (Z5), which now calls it; the Zombie Arm's boss lift uses the rope.
    /// MULTIPLAYER: all of it only does anything on the player's OWN client (position and velocity belong to that client and vanilla syncs them), the
    /// other machines see a normal moving player. The rope is not stored anywhere else: a weapon calls SetRope every tick (after the player's update)
    /// and PlayerPullPlayer applies it right before vanilla moves the player on the next tick; a rope that is not renewed ends by itself after 2 ticks.
    /// </summary>
    public static class PlayerPull
    {
        // Owner only: the player cannot be hurt for 'ticks' more ticks and does not blink while it lasts. The i-frames are the shared Immunity (ModPlayer.ImmuneTo,
        // answered before vanilla starts its own i-frames, so there is no blink and no knockback); ProtectTicks also hides a vanilla blink that was already running and keeps the wrench from being thrown.
        // A shorter grant never shortens a longer one.
        public static void Protect(Player owner, int ticks)
        {
            Immunity.Grant(owner, ticks);
            PlayerPullPlayer state = owner.GetModPlayer<PlayerPullPlayer>();
            state.ProtectTicks = Math.Max(state.ProtectTicks, ticks);
        }

        // Owner only: the player moves by this velocity this tick, the way a grappling hook drags (vanilla collision still stops them at blocks).
        // The fall counter is reset every tick, so the pull and the recoil never cause fall damage. protectTicks 0 = no i-frames (the Zombie Arm's lift gives none).
        public static void DragPlayer(Player owner, Vector2 velocity, int protectTicks = 2)
        {
            owner.velocity = velocity;
            if (protectTicks > 0)
                Protect(owner, protectTicks);   // every tick of a pull and of the recoil: immune, no blink
            HoldFall(owner);
        }

        // No fall damage from what happens while the player is pulled or hangs from a rope.
        public static void HoldFall(Player owner)
        {
            owner.fallStart = (int)(owner.position.Y / 16f);
            owner.fallStart2 = owner.fallStart;
        }

        // Owner only, every tick the rope should hold: the player hangs from 'pivot' on a rope 'length' long (center to pivot). Right before vanilla
        // moves the player on the next tick the rope takes away the part of his velocity that points away from the pivot (it is taut), pulls him in
        // by how far he is past 'length' (at most maxPullPx per tick, so a pivot that flies off drags him at about that speed), and A / D add
        // 'swingAccel' along the swing (never along the rope). His speed is capped at maxSpeed. Gravity and everything else stay vanilla.
        public static void SetRope(Player owner, Vector2 pivot, float length, float maxPullPx, float swingAccel, float maxSpeed)
        {
            if (owner.whoAmI != Main.myPlayer)
                return;
            PlayerPullPlayer state = owner.GetModPlayer<PlayerPullPlayer>();
            state.RopePivot = pivot;
            state.RopeLength = Math.Max(1f, length);
            state.RopeMaxPull = maxPullPx;
            state.RopeSwing = swingAccel;
            state.RopeMaxSpeed = maxSpeed;
            state.RopeStamp = (long)Main.GameUpdateCount;
        }

        // Lets go of the rope at once; the player keeps the velocity he has.
        public static void ClearRope(Player owner)
        {
            owner.GetModPlayer<PlayerPullPlayer>().RopeStamp = -1000;
        }

        public static bool RopeActive(Player owner)
        {
            return owner.GetModPlayer<PlayerPullPlayer>().RopeFresh;
        }
    }

    /// <summary>The state behind PlayerPull: the i-frame timer of Protect (owner's client) and the rope that SetRope renews every tick.</summary>
    public class PlayerPullPlayer : ModPlayer
    {
        /// <summary>Owner's client: ticks left of the protection (see PlayerPull.Protect): the player is immune, does not blink, and (for the Combat Wrench) cannot throw again until it is 0.</summary>
        public int ProtectTicks;

        public Vector2 RopePivot;
        public float RopeLength;
        public float RopeMaxPull;
        public float RopeSwing;
        public float RopeMaxSpeed;
        public long RopeStamp = -1000;

        bool Local => Player.whoAmI == Main.myPlayer;

        // SetRope runs in a projectile's AI (after the player's update), so the rope it sets is used by the NEXT tick's movement; it is fresh for 2 ticks.
        public bool RopeFresh => (long)Main.GameUpdateCount - RopeStamp <= 2;

        // Right before vanilla moves the player (velocity already has gravity, run acceleration and jumps in it).
        public override void PreUpdateMovement()
        {
            if (!Local || !RopeFresh)
                return;
            if (Player.dead || !Player.active || Player.CCed)
            {
                RopeStamp = -1000;
                return;
            }

            PlayerPull.HoldFall(Player);
            Vector2 offset = Player.Center - RopePivot;
            float distance = offset.Length();
            if (distance < 1f)
                return;
            Vector2 direction = offset / distance;   // from the pivot to the player
            Vector2 velocity = Player.velocity;

            // A and D push along the swing; the push fades as the rope turns horizontal (it would be a push along the rope then).
            int input = (Player.controlRight ? 1 : 0) - (Player.controlLeft ? 1 : 0);
            if (input != 0 && RopeSwing > 0f)
            {
                Vector2 tangent = new Vector2(-direction.Y, direction.X);
                if (tangent.X < 0f)
                    tangent = -tangent;
                velocity += tangent * (input * RopeSwing * Math.Abs(tangent.X));
            }

            // The rope is taut: no speed away from the pivot, and whatever is past the length is pulled in.
            if (distance >= RopeLength - 0.5f)
            {
                float radial = Vector2.Dot(velocity, direction);
                if (radial > 0f)
                    velocity -= direction * radial;
                float over = distance - RopeLength;
                if (over > 0f)
                    velocity -= direction * Math.Min(over, RopeMaxPull);
            }

            if (RopeMaxSpeed > 0f && velocity.LengthSquared() > RopeMaxSpeed * RopeMaxSpeed)
                velocity = Vector2.Normalize(velocity) * RopeMaxSpeed;
            Player.velocity = velocity;
        }

        // Player.Update has already worked out the vanilla blink by now; zeroing it hides a blink that was already running when the pull began.
        public override void PostUpdate()
        {
            if (ProtectTicks <= 0)
                return;
            ProtectTicks--;
            Player.immuneAlpha = 0;
        }
    }
}