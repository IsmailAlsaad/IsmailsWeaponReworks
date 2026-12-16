using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Spears.Trident
{
    /// <summary>
    /// The held Trident: one strong thrust (a one-thrust chain) with the dash on top. At the first strike tick the owner's client starts
    /// the dash toward the aim (PlayerDash); a hit with the tip bounces the player off the enemy, a tile in the way bounces them in
    /// DashPlayer. The liquid mode (ai[0]'s mode = 1, set by the GlobalItem so every machine agrees) picks the longer chain.
    /// Every machine draws the pose, the streak, the dust and the player's afterimages from the projectile's age; the dash itself is
    /// the owner's, and vanilla syncs the player's position.
    /// </summary>
    public class TridentThrustProjectile : HeldSpearProjectile, IBehindHandDrawer
    {
        bool Liquid => Mode == 1;

        protected override int ItemType => ItemID.Trident;
        protected override ThrustChain Chain => Liquid ? TridentTuning.LiquidChain : TridentTuning.Chain;
        protected override float Reach => TridentTuning.Reach;
        protected override ThrustPalette Palette => TridentTuning.Palette;
        protected override float SpearScale => TridentTuning.SpearScale;
        protected override float GripFraction => TridentTuning.GripFraction;
        protected override float HitWidth => TridentTuning.HitWidth;
        protected override int TrailLifeTicks => TridentTuning.TrailLifeTicks;
        protected override int TrailRails => TridentTuning.TrailRails;
        protected override float TrailOpacity => TridentTuning.TrailOpacity;
        protected override float PixelSize => TridentTuning.PixelSize;
        protected override float TrailTaper => TridentTuning.TrailTaper;
        protected override float TrailSideWidth => TridentTuning.TrailSideWidth;

        // PreDraw keeps only the trail; the sprite itself goes into the player's layers (over the body, under the front arm and hand).
        protected override void DrawSpearSprite(Color lightColor, float glow) { }

        public void AddBehindHandDrawData(ref PlayerDrawSet drawInfo)
        {
            Texture2D texture = SpriteAsset.Value;
            ThrustPalette palette = Palette;
            float scale = Projectile.scale;
            float rotation = Projectile.rotation;
            int side = Projectile.spriteDirection;
            float glow = 0.2f + 0.8f * MathHelper.Clamp(Extension, 0f, 1f);
            Color light = Lighting.GetColor(Owner.Center.ToTileCoordinates());
            drawInfo.DrawDataCache.Add(SpearPose.SpriteData(texture, Butt, rotation, side, scale * 1.18f, palette.Halo * (0.45f * glow), scale));
            drawInfo.DrawDataCache.Add(SpearPose.SpriteData(texture, Butt, rotation, side, scale * 1.07f, palette.Mid * (0.5f * glow), scale));
            drawInfo.DrawDataCache.Add(SpearPose.SpriteData(texture, Butt, rotation, side, scale, Color.Lerp(light, Color.White, 0.3f + 0.4f * glow)));
        }

        protected override float ThrustPitch(int index)
        {
            return -0.35f;
        }

        // Every machine, the tick the spear shoots out: the owner starts the dash, everyone shows the burst.
        protected override void OnStrikeStart(int index)
        {
            TridentFx.DashStart(Owner.MountedCenter, Direction, Liquid);
            if (IsOwner)
                PlayerDash.Begin(Owner, Direction, Liquid ? TridentTuning.LiquidDash : TridentTuning.Dash, TridentFx.Bounce);
        }

        protected override void OnTipStep(Vector2 tip, Vector2 direction, float extension)
        {
            if (Owner.velocity.LengthSquared() < 16f)
                return;
            PlayerDash.Afterimage(Owner);
            TridentFx.DashBody(Owner.Center, direction, Liquid);
        }

        // Owner only (OnHitNPC): the tip struck an enemy, so the player bounces off it.
        protected override void OnTipHit(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!IsOwner)
                return;
            PlayerDash.Bounce(Owner, BounceMath.NpcNormal(Owner.Center, target, Direction));
        }
    }
}