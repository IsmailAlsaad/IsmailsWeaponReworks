using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BeeKeeper
{
    /// <summary>
    /// The held Bee Keeper: the shared charged blade (Common/ChargedBlade/ChargedBladeProjectile) used exactly like the ore broadswords use it (the same
    /// swing, wind-up, chain and idle pose; BeeKeeperBladeTune keeps the Bee Keeper's own swing speed, size and trail), with no charge and no stab.
    /// One projectile lives for as long as the sword is held (BeeKeeperBladePlayer spawns it); it replaces the old BeeKeeperSwingProjectile and
    /// BeeKeeperIdleProjectile. The sword sprite is drawn under the hand (SpriteBehindHand), over the body, like the idle sword was.
    /// A true melee hit sends bees (BeeKeeperPlayer.RecruitBees, owner's client).
    /// MULTIPLAYER: nothing new. The owner's client decides the click, the hits and the bees; the shared blade syncs the swing; the sparks and
    /// sounds are visual and every machine plays its own copy. No custom packets.
    /// </summary>
    public class BeeKeeperBladeProjectile : ChargedBladeProjectile
    {
        // The vanilla item sprite is the projectile sprite (no art needed).
        public override string Texture => "Terraria/Images/Item_" + ItemID.BeeKeeper;

        IChargedBladeTuning tune;
        protected override IChargedBladeTuning Tune => tune ?? (tune = new BeeKeeperBladeTune());
        protected override int ItemType => ItemID.BeeKeeper;
        protected override bool SpriteBehindHand => true;

        bool swungUp; // only picks the pitch of the swing sound

        protected override float OwnerCharge(Player owner) { return 0f; }
        protected override void AddOwnerCharge(Player owner, float amount) { }
        protected override ChargedBladeTrailStyle CreateTrailStyle() { return new BeeKeeperSweepTrailStyle(); }
        protected override bool StabAvailable(Player owner) { return false; }
        protected override void OnStabImpacted(Player owner) { }

        protected override void FxPlaySwing(Vector2 position, float charge)
        {
            swungUp = !swungUp;
            BeeKeeperFx.PlaySwing(position, swungUp);
        }

        protected override void FxSwingDust(Vector2 tip, Vector2 motion, float charge)
        {
            BeeKeeperFx.SlashDust(Main.player[Projectile.owner].Center, tip);
        }

        protected override Vector3 SwingLight(float charge) { return new Vector3(0.9f, 0.6f, 0.15f); }

        // Every machine, for every hit it sees: a spark and a sound.
        protected override void FxHitSpark(Vector2 position, float charge)
        {
            BeeKeeperFx.HitSpark(position);
            BeeKeeperFx.PlayHit(position);
        }

        // Owner's client, for every true melee hit of a swing: the bees are sent (stings and clouds never count as a hit, only this).
        protected override void OnOwnerHit(NPC target, NPC.HitInfo hit, bool fullBefore)
        {
            Main.player[Projectile.owner].GetModPlayer<BeeKeeperPlayer>().RecruitBees(target, Projectile.damage);
        }

        protected override void FxChargeHit(Vector2 tip) { }
        protected override void FxCharged(Vector2 hand, Vector2 tip) { }
        protected override void FxPlayStabWindup(Vector2 position) { }
        protected override void FxStabImpact(Vector2 chest) { }
        protected override void FxSparkle(Vector2 hand, Vector2 tip) { }

        // A faint honey glow behind the sword (under the hand, like the sword itself): stronger while the blade strikes.
        protected override void QueueBehindHandGlow(ref PlayerDrawSet drawInfo, Texture2D texture, ChargedBladePose pose)
        {
            float glow = pose.Striking ? 0.5f : 0.2f;
            drawInfo.DrawDataCache.Add(new DrawData(texture, pose.SpritePosition - Main.screenPosition, null, BeeKeeperTuning.HoneyColor * (0.5f * glow),
                pose.SpriteRotation, pose.SpriteOrigin, pose.Scale * 1.12f, pose.Effects, 0));
        }
    }
}
