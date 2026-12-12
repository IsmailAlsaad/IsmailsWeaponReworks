using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>
    /// Gives the vanilla Mandible Blade (AntlionClaw) Ismail's own item sprite (MandibleBladeItem.png in this folder) everywhere the item is drawn: inventory,
    /// hand, world, tooltips. While the PNG is missing, or the rework is switched off in the config, the vanilla sprite stays. Client only.
    /// </summary>
    public class MandibleBladeItemTexture : ModSystem
    {
        string Folder => "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/MandibleBlade/";

        Asset<Texture2D> custom;
        Asset<Texture2D> vanilla;
        bool tried;
        bool applied;

        public override void PostSetupContent() => Refresh();

        // The config can switch the rework off or on while playing.
        public override void PostUpdateEverything() => Refresh();

        public override void Unload()
        {
            if (applied && vanilla != null)
                TextureAssets.Item[ItemID.AntlionClaw] = vanilla;
            applied = false;
            custom = null;
            vanilla = null;
        }

        void Refresh()
        {
            if (Main.dedServ)
                return;
            if (!tried)
            {
                tried = true;
                ModContent.RequestIfExists(Folder + "MandibleBladeItem", out custom, AssetRequestMode.ImmediateLoad);
            }
            if (custom == null)
                return;

            bool want = ReworkToggle.IsActive(ItemID.AntlionClaw);
            if (want == applied)
                return;
            if (want)
            {
                vanilla = TextureAssets.Item[ItemID.AntlionClaw];
                TextureAssets.Item[ItemID.AntlionClaw] = custom;
            }
            else
                TextureAssets.Item[ItemID.AntlionClaw] = vanilla;
            applied = want;
        }
    }
}