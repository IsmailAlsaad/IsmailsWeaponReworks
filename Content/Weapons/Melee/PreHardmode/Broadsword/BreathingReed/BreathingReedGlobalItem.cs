using IsmailsWeaponReworks.Common.Rework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>
    /// Overhauls the Breathing Reed (vanilla ItemID.BreathingReed): no melee swing. The reed is always held from the mouth toward the cursor
    /// (BreathingReedProjectile) and holding left click blows through it (BreathingReedPlayer), without an item use animation. Drops and base stats stay vanilla.
    /// </summary>
    public class BreathingReedGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return ReworkToggle.Applies(entity.type, entity.type == ItemID.BreathingReed);
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot;
            item.holdStyle = ItemHoldStyleID.None; // the held projectile draws the reed
            item.useTime = 10;
            item.useAnimation = 10;
            item.autoReuse = false;
            item.noMelee = true;
            item.noUseGraphic = true;
            item.UseSound = null;
        }

        // The item is never "used": a use animation hid the back hand for a frame. This is only asked for a real click (not on the UI),
        // so it is where blowing starts; BreathingReedPlayer ends it when the button is let go.
        public override bool CanUseItem(Item item, Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                player.GetModPlayer<BreathingReedPlayer>().BlowHeld = true;
            return false;
        }
    }
}