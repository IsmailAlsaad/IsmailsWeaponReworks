using System.IO;
using IsmailsWeaponReworks.Common.ChargedBlade;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// The held Bone Sword: the shared charged blade (Common/ChargedBlade/ChargedBladeProjectile holds the whole swing machinery) used as a plain swing
    /// without charge, stab or speed-up, with two swings: the HEAVY one of the intact sword and the fast BROKEN one of the handle
    /// (BoneSwordTuning, handed over by BoneSwordBladeTune). Which swing runs is latched when the swing begins (so a swing keeps its numbers even when
    /// the sword breaks inside it) and travels to the other machines inside the projectile's extra AI, next to the swing itself.
    /// The first enemy a heavy swing hits takes the full heavy hit and the sword breaks at once (BoneSwordPlayer.Broken); the rest of that swing
    /// carries the handle and deals no more damage, so a swing breaks the sword at most once.
    /// MULTIPLAYER: the owner's client decides everything (the click, the first hit, the break); the base syncs the swing, BoneSwordPlayer syncs the
    /// state. Every machine plays the break effects when it sees the state turn broken (TickVisuals).
    /// </summary>
    public class BoneSwordBladeProjectile : ChargedBladeProjectile
    {
        // A placeholder so the mod loads; the real sprite is IntactBoneSword.png / BrokenBoneSwordHandle.png, or the held item's.
        public override string Texture => "Terraria/Images/Item_" + ItemID.BoneSword;

        IChargedBladeTuning tune;
        protected override IChargedBladeTuning Tune => tune ?? (tune = new BoneSwordBladeTune(ItemID.BoneSword, () => latchedBroken));

        protected override int ItemType => ItemID.BoneSword;

        protected override Asset<Texture2D> SpriteAsset => TextureAssets.Item[ItemID.BoneSword];

        // Ismail's art: the intact sword or the handle (the vanilla sprite until the file exists). Follows the synced state on every machine.
        protected override Texture2D SpriteOverride => OwnerBroken ? BoneSwordSprites.Handle : BoneSwordSprites.Intact;

        bool OwnerBroken => Main.player[Projectile.owner].GetModPlayer<BoneSwordPlayer>().Broken;

        bool latchedBroken;     // the running swing is a broken one (decided when it began)
        bool syncedBroken;      // non-owner machines: the owner's latched value, from the extra AI
        bool brokeThisSwing;    // the owner's client: the sword broke inside this swing, nothing more is hit
        bool seenBroken;        // every machine: the state the break effects were last played for

        public override void OnSpawn(IEntitySource source)
        {
            tune = null;
            latchedBroken = OwnerBroken;
            seenBroken = OwnerBroken;
            if (!Main.dedServ)
                Main.instance.LoadItem(ItemID.BoneSword);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(latchedBroken);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            syncedBroken = reader.ReadBoolean();
        }

        // Every machine, every time a swing begins: the swing's set of numbers is fixed here (the owner reads the state, the others the owner's choice).
        protected override void OnSwingBegan()
        {
            latchedBroken = Projectile.owner == Main.myPlayer ? OwnerBroken : syncedBroken;
            brokeThisSwing = false;
        }

        // A swing that broke the sword hits nothing more (Colliding also stops the other enemies of the same tick).
        public override bool? CanDamage()
        {
            if (brokeThisSwing)
                return false;
            return base.CanDamage();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (brokeThisSwing)
                return false;
            return base.Colliding(projHitbox, targetHitbox);
        }

        protected override float OwnerCharge(Player owner) { return 0f; }

        protected override void AddOwnerCharge(Player owner, float amount) { }

        protected override bool DrawsTrail => true;

        protected override float GripSideOffset => BoneSwordTuning.GripSideOffset;

        protected override ChargedBladeTrailStyle CreateTrailStyle()
        {
            return new BoneSwordSweepTrailStyle(latchedBroken);
        }

        // No stab: the blade never counts as fully charged (ChargedAt is above 1), these are only here because the shared blade asks for them.
        protected override bool StabAvailable(Player owner)
        {
            return false;
        }

        protected override void OnStabImpacted(Player owner) { }

        protected override void FxPlaySwing(Vector2 position, float charge) { BoneSwordFx.PlaySwing(position, latchedBroken); }
        protected override void FxSwingDust(Vector2 tip, Vector2 motion, float charge)
        {
            if (!latchedBroken)
                BoneSwordFx.SwingDust(tip, motion);
        }
        protected override void FxChargeHit(Vector2 tip) { }
        protected override void FxCharged(Vector2 hand, Vector2 tip) { }
        protected override void FxPlayStabWindup(Vector2 position) { }
        protected override void FxStabImpact(Vector2 chest) { }
        protected override void FxSparkle(Vector2 hand, Vector2 tip) { }

        protected override Vector3 SwingLight(float charge)
        {
            return new Vector3(1f, 0.95f, 0.8f) * BoneSwordTuning.SwingLight;
        }

        // Every machine, for every hit it sees: a few bone chips.
        protected override void FxHitSpark(Vector2 position, float charge) { BoneSwordFx.HitSpark(position); }

        // Every machine, every tick: when the owner's state turns broken (the owner sees it at once, the others when it reaches them) the sword snaps.
        protected override void TickVisuals(ChargedBladePose pose)
        {
            bool broken = OwnerBroken;
            if (broken == seenBroken)
                return;
            seenBroken = broken;
            if (broken)
                BoneSwordFx.Break(BreakPoint(), pose.Direction);
        }

        // Where on the blade the sword snaps (the burst and the edge start here).
        Vector2 BreakPoint()
        {
            return Projectile.Center + Projectile.rotation.ToRotationVector2() * (Tune.BladeLength * Projectile.scale * BoneSwordTuning.BreakAlong);
        }

        // Owner's client, for every true melee hit (the damage is already done): the first enemy a HEAVY swing hits breaks the sword.
        protected override void OnOwnerHit(NPC target, NPC.HitInfo hit, bool fullBefore)
        {
            if (latchedBroken || brokeThisSwing)
                return;

            BoneSwordPlayer state = Main.player[Projectile.owner].GetModPlayer<BoneSwordPlayer>();
            state.Broken = true;
            state.Bones = 0;
            brokeThisSwing = true;

            // The snapped-off edge flies away from the hit (a normal projectile: the other machines get it in its spawn packet).
            Player owner = Main.player[Projectile.owner];
            Vector2 away = (target.Center - owner.Center).SafeNormalize(new Vector2(Projectile.spriteDirection >= 0 ? 1f : -1f, 0f));
            Vector2 velocity = away * Main.rand.NextFloat(BoneSwordTuning.EdgeThrowSpeedMin, BoneSwordTuning.EdgeThrowSpeedMax) + new Vector2(0f, -BoneSwordTuning.EdgeThrowUp);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), BreakPoint(), velocity, ModContent.ProjectileType<BoneSwordEdgeProjectile>(), 0, 0f, Projectile.owner,
                Main.rand.NextFloat(), Projectile.rotation, Projectile.spriteDirection >= 0 ? 1f : -1f);
        }
    }
}