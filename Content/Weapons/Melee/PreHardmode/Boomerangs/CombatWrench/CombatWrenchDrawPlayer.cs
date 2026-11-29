using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.CombatWrench
{
    /// <summary>
    /// While the thrown wrench is out, the player is drawn as if holding nothing, so the vanilla Combat Wrench that sits on the
    /// player's back disappears until it is caught. Visual only: every machine does it for every player, nothing is synced.
    /// </summary>
    public class CombatWrenchDrawPlayer : ModPlayer
    {
        readonly Item nothing = new Item();

        /// <summary>Owner's client: ticks left of the wrench's i-frames (see CombatWrenchProjectile.Protect): the player is immune, does not blink, and cannot throw the wrench again until it is 0.</summary>
        public int ProtectTicks;

        // Player.Update has already worked out the vanilla blink by now; zeroing it hides a blink that was already running when the pull began.
        public override void PostUpdate()
        {
            if (ProtectTicks <= 0)
                return;
            ProtectTicks--;
            Player.immuneAlpha = 0;
        }

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            if (Player.HeldItem.type == ItemID.CombatWrench && (Player.ownedProjectileCounts[ModContent.ProjectileType<CombatWrenchProjectile>()] > 0
                || Player.ownedProjectileCounts[ModContent.ProjectileType<CombatWrenchSwingProjectile>()] > 0))
                drawInfo.heldItem = nothing;
        }
    }
}