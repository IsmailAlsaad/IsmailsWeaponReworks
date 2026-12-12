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
    /// The held Falcon Blade: the ore broadswords' swing (the shared charged blade with no charge, no stab and no trail). ReleaseProgress into
    /// every strike the owner throws a FalconBladeThrownProjectile, in the direction taken when the swing began, and the hand stays empty
    /// until that swing is over or the next one begins.
    /// MULTIPLAYER: the base syncs the swing; the throw is a normal owner-spawned projectile. No custom packets.
    /// </summary>
    public class FalconBladeSwingProjectile : ChargedBladeProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.FalconBlade;

        FlareParticleSet flares;
        bool thrown;              // every machine: this swing already let go of the blade
        uint releasedAt;          // the tick it did (that tick's sweep still hits)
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
            if (!Projectile.active || thrown)
                return;
            if (!InStrikePhase || StrikeProgress < FalconBladeTuning.ReleaseProgress)
                return;
            thrown = true;
            releasedAt = Main.GameUpdateCount;
            if (Projectile.owner == Main.myPlayer)
                Throw(Main.player[Projectile.owner]);
        }

        // From the release until the swing is over (InStrikePhase covers the recovery too) or a new one begins.
        protected override bool BladeHidden => thrown && InStrikePhase;

        // An empty hand cuts nothing (the release tick itself still does).
        bool EmptyHanded => BladeHidden && releasedAt != Main.GameUpdateCount && !FalconBladeTuning.EmptyHandHits;

        public override bool? CanDamage()
        {
            return EmptyHanded ? false : base.CanDamage();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (EmptyHanded)
                return false; // also keeps the other machines' hit effects away
            return base.Colliding(projHitbox, targetHitbox);
        }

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
            return BladeHidden ? Vector3.Zero : FalconBladeTuning.SparkColor.ToVector3() * FalconBladeTuning.SwingLight;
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
            if (!FalconBladeTuning.ShowHitboxDebug || BladeHidden)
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