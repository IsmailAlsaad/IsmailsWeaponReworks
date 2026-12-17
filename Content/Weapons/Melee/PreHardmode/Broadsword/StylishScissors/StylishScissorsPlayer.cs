using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Tune = IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors.StylishScissorsTuning;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// The hold combo's place in the cycle (snip, snip, triple snip). Owner's client only: the step travels to the others in the snip's
    /// spawn packet. It restarts when the button has been up for ComboResetTicks, or when the scissors are put away.
    /// </summary>
    public class StylishScissorsPlayer : ModPlayer
    {
        int step;
        int idleTicks;

        // The step for the snip being spawned now; moves the cycle on.
        public int TakeStep()
        {
            int current = step;
            step = (step + 1) % (Tune.NormalSnips + 1);
            idleTicks = 0;
            return current;
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            if (Player.HeldItem.type != ItemID.StylistKilLaKillScissorsIWish)
                step = 0;
            else if (Player.controlUseItem)
                idleTicks = 0;
            else if (++idleTicks >= Tune.ComboResetTicks)
                step = 0;
        }
    }
}
