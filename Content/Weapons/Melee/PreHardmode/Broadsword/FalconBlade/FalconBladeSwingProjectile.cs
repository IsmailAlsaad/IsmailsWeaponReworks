using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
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
    /// The held Falcon Blade: the ore broadswords' swing (the shared charged blade with no charge and no stab). ReleaseProgress into every
    /// strike the owner throws a FalconBladeThrownProjectile at the cursor; the sword stays in the hand.
    /// MULTIPLAYER: the base syncs the swing; the throw is a normal owner-spawned projectile. No custom packets.
    /// </summary>
    public class FalconBladeSwingProjectile : ChargedBladeProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.FalconBlade;

        FlareParticleSet flares;
        bool thrown;              // owner: this swing already threw its copy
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
            if (!Projectile.active || Projectile.owner != Main.myPlayer || thrown)
                return;
            if (!InStrikePhase || StrikeProgress < FalconBladeTuning.ReleaseProgress)
                return;
            thrown = true;
            Throw(Main.player[Projectile.owner]);
        }

        // Owner only. From the middle of the blade (from the player when a block is in between, so it breaks on that block), at the cursor.
        void Throw(Player owner)
        {
            Vector2 from = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Tune.BladeLength * Projectile.scale * 0.5f);
            if (!Collision.CanHitLine(owner.MountedCenter, 1, 1, from, 1, 1))
                from = owner.MountedCenter;
            Vector2 toMouse = Main.MouseWorld - from;
            if (toMouse.LengthSquared() < 32f * 32f)
                toMouse = Main.MouseWorld - owner.MountedCenter; // a cursor on top of the blade: aim from the player
            Vector2 velocity = toMouse.SafeNormalize(Vector2.UnitX * owner.direction) * FalconBladeTuning.ThrowSpeed;

            int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, velocity, ModContent.ProjectileType<FalconBladeThrownProjectile>(),
                Projectile.damage, Projectile.knockBack, Projectile.owner);
            if (index >= 0 && index < Main.maxProjectiles)
                Main.projectile[index].CritChance = Projectile.CritChance;
        }

        protected override void OnOwnerSwingBegan()
        {
            thrown = false;
        }

        protected override float OwnerCharge(Player owner) { return 0f; }
        protected override void AddOwnerCharge(Player owner, float amount) { }
        protected override bool DrawsTrail => true;
        protected override ChargedBladeTrailStyle CreateTrailStyle() { return new FalconBladeSweepTrailStyle(); }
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
            return FalconBladeTuning.SparkColor.ToVector3() * FalconBladeTuning.SwingLight;
        }

        // Every machine, for every swing hit it sees: the ore swords' flare, metal sparks and metal sound.
        protected override void FxHitSpark(Vector2 position, float charge)
        {
            if (Main.dedServ)
                return;
            if (flares == null)
                flares = new FlareParticleSet(new OreSwordFlareStyle());
            Vector2 contact = ContactPoint(position);
            flares.Add(contact, FalconBladeTuning.SparkColor);
            MetalSparks.Burst(contact, Main.player[Projectile.owner].MountedCenter, FalconBladeTuning.SparkColor);
            OreSwordFx.PlayHit(contact, OreSwordTuning.HitSoundVolume, OreSwordTuning.HitSoundPitch, OreSwordTuning.HitSoundPitchVariance);
        }

        // The hit position handed over is the enemy's center: the point where the blade line enters its box.
        Vector2 ContactPoint(Vector2 enemyCenter)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.Center != enemyCenter)
                    continue;
                Vector2 hand = Projectile.Center;
                Vector2 tip = hand + Projectile.rotation.ToRotationVector2() * (Tune.BladeLength * Projectile.scale * Tune.HitLengthScale);
                return Contact.EntryPoint(hand, tip, npc.Hitbox);
            }
            return enemyCenter;
        }

        protected override void TickVisuals(ChargedBladePose pose)
        {
            flares?.Tick();
        }

        protected override void DrawAfterBlade(ChargedBladePose pose)
        {
            flares?.Draw();
            if (!FalconBladeTuning.ShowHitboxDebug)
                return;
            float length = Tune.BladeLength * Projectile.scale * Tune.HitLengthScale;
            FalconBladeThrownProjectile.DrawDebugLine(pose.Hand, pose.Hand + pose.Direction * length, Tune.HitWidth * Projectile.scale);
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            DetachedFlares.Hand(flares);
            flares = null;
        }
    }
}