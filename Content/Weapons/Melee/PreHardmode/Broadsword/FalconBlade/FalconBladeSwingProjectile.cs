using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>
    /// The held Falcon Blade: the ore broadswords' swing as ANIMATION ONLY (no hits, no charge, no stab, no trail). ReleaseProgress into
    /// every strike the owner throws a FalconBladeThrownProjectile, in the direction taken when the swing began; a new blade then grows from
    /// nothing in the empty hand, ready for the next swing.
    /// MULTIPLAYER: the base syncs the swing; the throw is a normal owner-spawned projectile. The regrowth is timed by each machine. No custom packets.
    /// </summary>
    public class FalconBladeSwingProjectile : ChargedBladeProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.FalconBlade;

        bool thrown;              // every machine: this swing already let go of the blade
        int sinceThrow = -1;      // every machine: ticks since the last throw (-1 = never thrown)
        Vector2 throwDirection = Vector2.UnitX; // owner: from the player to the cursor when the swing began
        IChargedBladeTuning tune;

        protected override IChargedBladeTuning Tune => tune ?? (tune = new FalconBladeTune());
        protected override int ItemType => ItemID.FalconBlade;
        protected override Asset<Texture2D> SpriteAsset => TextureAssets.Item[ItemID.FalconBlade];

        public override void OnSpawn(IEntitySource source)
        {
            if (!Main.dedServ)
                Main.instance.LoadItem(ItemID.FalconBlade);
        }

        public override void AI()
        {
            base.AI();
            if (!Projectile.active)
                return;
            if (sinceThrow >= 0 && sinceThrow < 10000)
                sinceThrow++;
            if (thrown)
                return;
            if (!InStrikePhase || StrikeProgress < FalconBladeTuning.ReleaseProgress)
                return;
            thrown = true;
            sinceThrow = 0;
            if (Projectile.owner == Main.myPlayer)
                Throw(Main.player[Projectile.owner]);
        }

        // 0 right after a throw, then eased up to 1. Both times shrink with the swing speed, so the blade is whole before the next release.
        protected override float BladeGrow
        {
            get
            {
                if (sinceThrow < 0)
                    return 1f;
                float delay = FalconBladeTuning.GrowDelayTicks * SwingTimeScale;
                float grow = Math.Max(1f, FalconBladeTuning.GrowTicks * SwingTimeScale);
                float left = 1f - MathHelper.Clamp((sinceThrow - delay) / grow, 0f, 1f);
                return 1f - left * left;
            }
        }

        protected override bool BladeHidden => BladeGrow <= 0f;

        // The swing is animation only: it hits no enemy and cuts no grass or pots.
        public override bool? CanDamage() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => false;

        public override bool? CanCutTiles() => false;

        // Owner only. From the middle of the blade (from the player when a block is in between, so it sticks in that block).
        void Throw(Player owner)
        {
            Vector2 from = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Tune.BladeLength * Projectile.scale * 0.5f);
            if (!Collision.CanHitLine(owner.MountedCenter, 1, 1, from, 1, 1))
                from = owner.MountedCenter;
            Vector2 velocity = throwDirection * FalconBladeTuning.ThrowSpeed;

            int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, velocity, ModContent.ProjectileType<FalconBladeThrownProjectile>(),
                Projectile.damage, Projectile.knockBack, Projectile.owner);
            if (index >= 0 && index < Main.maxProjectiles)
                Main.projectile[index].CritChance = Projectile.CritChance;
        }

        protected override void OnOwnerSwingBegan()
        {
            Player owner = Main.player[Projectile.owner];
            throwDirection = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX * owner.direction);
        }

        protected override void OnSwingBegan()
        {
            thrown = false;
        }

        protected override float OwnerCharge(Player owner) { return 0f; }
        protected override void AddOwnerCharge(Player owner, float amount) { }
        protected override bool DrawsTrail => false;
        protected override ChargedBladeTrailStyle CreateTrailStyle() { return null; } // never asked for
        protected override bool StabAvailable(Player owner) { return false; }
        protected override void OnStabImpacted(Player owner) { }

        protected override void FxPlaySwing(Vector2 position, float charge) { FalconBladeFx.PlaySwing(position); }
        protected override void FxSwingDust(Vector2 tip, Vector2 motion, float charge) { }
        protected override void FxChargeHit(Vector2 tip) { }
        protected override void FxCharged(Vector2 hand, Vector2 tip) { }
        protected override void FxPlayStabWindup(Vector2 position) { }
        protected override void FxStabImpact(Vector2 chest) { }
        protected override void FxSparkle(Vector2 hand, Vector2 tip) { }

        protected override Vector3 SwingLight(float charge)
        {
            return FalconBladeTuning.SparkColor.ToVector3() * (FalconBladeTuning.SwingLight * BladeGrow);
        }

        protected override void FxHitSpark(Vector2 position, float charge) { } // the swing never hits
    }
}
