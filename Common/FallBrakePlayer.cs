using System;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// A weapon that wants the player to fall slowly (the Bat Bat's wing-like wind-up) calls Request(cap, brakePerTick) every tick it wants the
    /// brake; the cap is applied in the next PreUpdateMovement. A falling player is slowed toward 'cap' by at most 'brakePerTick' each tick and
    /// takes no fall damage while the brake works; upward motion is never touched; mounts, grapples and pulleys are left alone.
    /// MULTIPLAYER: owner's client only (a remote player's velocity comes from the vanilla player sync). The Umbrella keeps its own copy of this for now.
    /// </summary>
    public class FallBrakePlayer : ModPlayer
    {
        float cap;
        float brake;
        bool requested;

        /// <summary>Ask for the brake for the next tick. cap = the fastest fall speed allowed (px per tick), brakePerTick = how fast a faster fall is slowed down.</summary>
        public void Request(float capSpeed, float brakePerTick)
        {
            cap = capSpeed;
            brake = brakePerTick;
            requested = true;
        }

        public override void PreUpdateMovement()
        {
            if (!requested)
                return;
            requested = false;
            if (Player.whoAmI != Main.myPlayer || Player.dead || Player.mount.Active || Player.grappling[0] >= 0 || Player.pulley)
                return;

            float fall = Player.velocity.Y * Player.gravDir;   // positive = falling, also when gravity is flipped
            if (fall <= 0f)
                return;                                         // never slows upward motion

            // Any braking at all means no fall damage (the same reset the Umbrella does).
            Player.fallStart = (int)(Player.position.Y / 16f);
            Player.fallStart2 = Player.fallStart;

            if (fall > cap)
                Player.velocity.Y = Math.Max(cap, fall - brake) * Player.gravDir;
        }
    }
}