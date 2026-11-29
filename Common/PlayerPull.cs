using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The ways a weapon moves the PLAYER: DragPlayer (a pull or a recoil, the way a grappling hook drags: vanilla collision still stops the player at
    /// blocks, no fall damage), Protect (i-frames without the blink) and the target pull (SetTarget: the player is moved to a point, and follows it when it moves).
    /// Moved over from the Combat Wrench (Z5), which now calls it; the Zombie Arm's boss lift uses the target pull.
    /// MULTIPLAYER: all of it only does anything on the player's OWN client (position and velocity belong to that client and vanilla syncs them), the
    /// other machines see a normal moving player. The target is not stored anywhere else: a weapon calls SetTarget every tick (after the player's update)
    /// and PlayerPullPlayer applies it right before vanilla moves the player on the next tick; a target that is not renewed ends by itself after 2 ticks.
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
        // throughPlatforms: the drag passes platforms and other top-solid blocks (StepThroughPlatforms, done by PlayerPullPlayer right before vanilla moves the
        // player on the next tick, with exactly this velocity); solid blocks still stop him. Pass it every tick the drag should go through them (the Combat Wrench's pull toward an immovable enemy).
        public static void DragPlayer(Player owner, Vector2 velocity, int protectTicks = 2, bool throughPlatforms = false)
        {
            owner.velocity = velocity;
            if (protectTicks > 0)
                Protect(owner, protectTicks);   // every tick of a pull and of the recoil: immune, no blink
            HoldFall(owner);

            if (owner.whoAmI != Main.myPlayer)
                return;
            PlayerPullPlayer state = owner.GetModPlayer<PlayerPullPlayer>();
            if (throughPlatforms)
            {
                state.DragVelocity = velocity;
                state.DragStamp = (long)Main.GameUpdateCount;
            }
            else
            {
                state.DragStamp = -1000;   // a plain drag (the recoil) never inherits the platform pass of the pull before it
            }
        }

        // No fall damage from what happens while the player is pulled or held at a point.
        public static void HoldFall(Player owner)
        {
            owner.fallStart = (int)(owner.position.Y / 16f);
            owner.fallStart2 = owner.fallStart;
        }

        // Owner only, every tick the pull should hold: right before vanilla moves the player on the next tick his velocity is set to the step toward 'point'
        // (his center), at most maxStepPx long, so he arrives and stays there (a point that moves drags him along). Gravity and run input are overridden for
        // that tick, vanilla tile collision still stops him at blocks, no fall damage. It must be renewed every tick or it ends by itself after 2 ticks;
        // the player keeps the velocity of the last step when it ends (momentum).
        // throughPlatforms: he passes platforms and other top-solid blocks this tick (StepThroughPlatforms; solid blocks still stop him); the Zombie Arm's lift sets it.
        public static void SetTarget(Player owner, Vector2 point, float maxStepPx, bool throughPlatforms = false)
        {
            if (owner.whoAmI != Main.myPlayer)
                return;
            PlayerPullPlayer state = owner.GetModPlayer<PlayerPullPlayer>();
            state.TargetPoint = point;
            state.TargetMaxStep = Math.Max(0.1f, maxStepPx);
            state.TargetThroughPlatforms = throughPlatforms;
            state.TargetStamp = (long)Main.GameUpdateCount;
        }

        // Ends the pull at once; the player keeps the velocity he has.
        public static void ClearTarget(Player owner)
        {
            owner.GetModPlayer<PlayerPullPlayer>().TargetStamp = -1000;
        }

        // Platforms: vanilla's move step only lets a body through a platform with its own "fall through" flag, which is tied to the real Down key
        // (forcing controlDown never reached it). So the step is done here: when the move the velocity asks for is blocked only because of a platform
        // (the same TileCollision with and without fall-through gives different answers), the player is moved by the fall-through result and the
        // velocity is cleared, so vanilla's step that follows has nothing left to block. Call it right before vanilla moves the player (PreUpdateMovement),
        // with the velocity already set; the caller rebuilds the velocity every tick, so clearing it costs nothing. Moved here from the katana dash's
        // PlayerDash/DashPlayer when the Zombie Arm's lift needed the same (the dash calls this too).
        public static void StepThroughPlatforms(Player player)
        {
            Vector2 velocity = player.velocity;
            if (velocity == Vector2.Zero)
                return;
            int gravDir = (int)player.gravDir;
            Vector2 solid = Collision.TileCollision(player.position, velocity, player.width, player.height, false, false, gravDir);
            Vector2 through = Collision.TileCollision(player.position, velocity, player.width, player.height, true, true, gravDir);
            if (solid == through)
                return;
            player.position += through;
            player.velocity = Vector2.Zero;
        }

        public static bool TargetActive(Player owner)
        {
            return owner.GetModPlayer<PlayerPullPlayer>().TargetFresh;
        }
    }

    /// <summary>The state behind PlayerPull: the i-frame timer of Protect (owner's client) and the target that SetTarget renews every tick.</summary>
    public class PlayerPullPlayer : ModPlayer
    {
        /// <summary>Owner's client: ticks left of the protection (see PlayerPull.Protect): the player is immune, does not blink, and (for the Combat Wrench) cannot throw again until it is 0.</summary>
        public int ProtectTicks;

        public Vector2 TargetPoint;
        public float TargetMaxStep;
        public bool TargetThroughPlatforms;
        public long TargetStamp = -1000;

        public Vector2 DragVelocity;
        public long DragStamp = -1000;

        bool Local => Player.whoAmI == Main.myPlayer;

        // SetTarget runs in a projectile's AI (after the player's update), so the target it sets is used by the NEXT tick's movement; it is fresh for 2 ticks.
        public bool TargetFresh => (long)Main.GameUpdateCount - TargetStamp <= 2;

        // A platform-passing drag (DragPlayer with throughPlatforms) is set in a projectile's AI and used by the NEXT tick's movement, so it is fresh for 1 tick only:
        // when the weapon stops renewing it (the pull ends, the recoil starts) it ends at once.
        public bool DragFresh => (long)Main.GameUpdateCount - DragStamp <= 1;

        // Right before vanilla moves the player (gravity, run acceleration and jumps are already in the velocity): go to the target point.
        public override void PreUpdateMovement()
        {
            if (!Local)
                return;
            bool target = TargetFresh;
            bool drag = DragFresh;
            if (!target && !drag)
                return;
            if (Player.dead || !Player.active || Player.CCed)
            {
                TargetStamp = -1000;
                DragStamp = -1000;
                return;
            }

            if (!target)
            {
                // A drag that passes platforms: exactly the dragged velocity (gravity and run input are overridden for that tick, the way the target pull does it, so
                // standing on a platform is not mistaken for falling through it), then the platform step.
                Player.velocity = DragVelocity;
                PlayerPull.StepThroughPlatforms(Player);
                return;
            }

            PlayerPull.HoldFall(Player);
            Vector2 step = TargetPoint - Player.Center;
            if (step.LengthSquared() > TargetMaxStep * TargetMaxStep)
                step = Vector2.Normalize(step) * TargetMaxStep;
            Player.velocity = step;
            if (TargetThroughPlatforms)
                PlayerPull.StepThroughPlatforms(Player);   // vanilla's own move step cannot pass a platform without the real Down key: the step is done here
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