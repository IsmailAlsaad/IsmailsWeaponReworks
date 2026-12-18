using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// The Flymeal's state on the owner's machine (nothing here is synced): how the last swing ended, so the next one continues from there
    /// and alternates down and up.
    /// </summary>
    public class FlymealPlayer : ModPlayer
    {
        public int LastPhase = -1;       // FlymealSwingProjectile.Phase of the previous swing, -1 = none yet
        public float LastEndArm;         // where the arm was when the previous swing ended (relative to its aim)
        public uint LastEndTick;         // Main.GameUpdateCount when it ended
    }
}