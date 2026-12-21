using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// A held projectile that sometimes wants its sprite BEHIND the player's body (a spin behind the back). Set Player.heldProj to the
    /// projectile, implement this, and queue the DrawData in AddBehindBodyDrawData (screen positions). Queue nothing when the sprite is
    /// not behind the body. Used by the Chain Knife.
    /// </summary>
    public interface IBehindBodyDrawer
    {
        void AddBehindBodyDrawData(ref PlayerDrawSet drawInfo);
    }

    /// <summary>Runs AddBehindBodyDrawData of the player's held projectile, before the player's skin. Visual only.</summary>
    public class BehindBodyLayer : PlayerDrawLayer
    {
        public override Position GetDefaultPosition()
        {
            return new BeforeParent(PlayerDrawLayers.Skin);
        }

        static IBehindBodyDrawer Drawer(Player player)
        {
            int index = player.heldProj;
            if (index < 0 || index >= Main.maxProjectiles)
                return null;
            Projectile projectile = Main.projectile[index];
            if (!projectile.active || projectile.owner != player.whoAmI)
                return null;
            return projectile.ModProjectile as IBehindBodyDrawer;
        }

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            if (drawInfo.shadow != 0f || drawInfo.drawPlayer.dead)
                return false;
            return Drawer(drawInfo.drawPlayer) != null;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Drawer(drawInfo.drawPlayer)?.AddBehindBodyDrawData(ref drawInfo);
        }
    }
}