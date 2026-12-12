using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ExoticScimitar
{
    /// <summary>The scimitar tucked in the lowered hand, blade pointing back (HeldIdleSwordProjectile).</summary>
    public class ExoticScimitarIdleProjectile : HeldIdleSwordProjectile
    {
        public override bool Holds(int itemType) { return itemType == ItemID.DyeTradersScimitar; }
        protected override int SwingType => ModContent.ProjectileType<ExoticScimitarSwingProjectile>();
        protected override float ReadyArmDeg => ExoticScimitarTuning.ReadyArmDeg;
        protected override float ReadyTiltDeg => ExoticScimitarTuning.ReadyBladeDeg - ExoticScimitarTuning.ReadyArmDeg;
        protected override float SwordScale => ExoticScimitarTuning.SwordScale;

        protected override bool TryGetSwingPose(Projectile swing, out float arm, out float tilt)
        {
            arm = 0f;
            tilt = 0f;
            if (swing.ModProjectile is not ExoticScimitarSwingProjectile scimitar)
                return false;
            scimitar.IdlePose(out arm, out tilt);
            return true;
        }

        protected override void DrawBlade(Texture2D texture, Vector2 position, float rotation, Vector2 origin, float scale, SpriteEffects effects, Color lightColor)
        {
            HeldSwordPose.Sprite(texture, -Projectile.spriteDirection, out origin, out float offset, out effects);
            rotation = Projectile.rotation + offset;
            position += HeldSwordPose.GripShift(Projectile.rotation, ExoticScimitarTuning.GripOffset, scale);
            Main.EntitySpriteDraw(texture, position, null, lightColor, rotation, origin, scale, effects, 0);
        }
    }
}