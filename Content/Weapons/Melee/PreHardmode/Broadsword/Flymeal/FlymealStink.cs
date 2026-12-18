using System;
using Terraria;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// The one place that stacks the Stinky debuff. NPC.AddBuff keeps the longer of the old and new time, so the stacking is done by adding to
    /// the remaining time first, then asking for that total (never above FlymealTuning.StinkCapTicks). Owner's client only; AddBuff syncs itself.
    /// An enemy that is immune to Stinky (Wet, a buff immunity) simply ignores it.
    /// </summary>
    public static class FlymealStink
    {
        public static void Add(NPC npc, int ticks)
        {
            int index = npc.FindBuffIndex(BuffID.Stinky);
            int remaining = index >= 0 ? npc.buffTime[index] : 0;
            npc.AddBuff(BuffID.Stinky, Math.Min(FlymealTuning.StinkCapTicks, remaining + ticks));
        }
    }
}