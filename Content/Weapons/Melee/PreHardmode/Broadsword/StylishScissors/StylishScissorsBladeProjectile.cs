using IsmailsWeaponReworks.Common.ChargedBlade;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Tunes = IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors.StylishScissorsTuning;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// The kept half while the other one is out: the shared charged blade, used like the Zombie Arm (no charge, no stab). It is spawned by
    /// StylishScissorsPlayer and ends when the thrown half is back. Its sprite is gripped at the same point as in the snip
    /// (HandleLength behind the screw, the canvas centre).
    /// MULTIPLAYER: the base syncs the swing; the owner ends it. No custom packets.
    /// </summary>
    public class StylishScissorsBladeProjectile : ChargedBladeProjectile
    {
        public override string Texture => "Terraria/Images/Item_3352";

        IChargedBladeTuning tune;
        protected override IChargedBladeTuning Tune => tune ?? (tune = new StylishScissorsBladeTune(ItemID.StylistKilLaKillScissorsIWish));

        protected override int ItemType => ItemID.StylistKilLaKillScissorsIWish;

        protected override Asset<Texture2D> SpriteAsset => StylishScissorsArt.Half(!Tunes.ThrowUpperHalf);

        protected override Vector2 SpriteOrigin(Texture2D texture, int spriteDirection, Vector2 origin)
        {
            if (!StylishScissorsArt.Ready)
                return origin;
            float back = Tunes.HandleLength * 0.7071f; // along the 45 degree diagonal
            return new Vector2(texture.Width * 0.5f - back * spriteDirection, texture.Height * 0.5f + back);
        }

        protected override bool TrailFollowsOwner => true;

        public override void AI()
        {
            if (Projectile.owner == Main.myPlayer && StylishScissorsPlayer.Find(Projectile.owner, ModContent.ProjectileType<StylishScissorsHalfProjectile>()) == null)
            {
                Projectile.Kill(); // the half is back: the next left click is the two-half snip again
                return;
            }
            base.AI();
        }

        protected override float OwnerCharge(Player owner) { return 0f; }
        protected override void AddOwnerCharge(Player owner, float amount) { }
        protected override ChargedBladeTrailStyle CreateTrailStyle() { return new StylishScissorsSweepTrailStyle(); }
        protected override bool StabAvailable(Player owner) { return false; }
        protected override void OnStabImpacted(Player owner) { }
        protected override void FxPlaySwing(Vector2 position, float charge) { SoundEngine.PlaySound(SoundID.Item1 with { PitchVariance = 0.15f }, position); }
        protected override void FxSwingDust(Vector2 tip, Vector2 motion, float charge) { }
        protected override void FxHitSpark(Vector2 position, float charge) { StylishScissorsFx.PlayHit(position); }
        protected override void FxChargeHit(Vector2 tip) { }
        protected override void FxCharged(Vector2 hand, Vector2 tip) { }
        protected override void FxPlayStabWindup(Vector2 position) { }
        protected override void FxStabImpact(Vector2 chest) { }
        protected override void FxSparkle(Vector2 hand, Vector2 tip) { }
    }
}
