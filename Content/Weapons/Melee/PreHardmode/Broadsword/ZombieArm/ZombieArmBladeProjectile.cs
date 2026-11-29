using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.WoodenSwords;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Threading;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>
    /// The held Zombie Arm: the shared charged blade (Common/ChargedBlade/ChargedBladeProjectile holds the whole swing machinery), used exactly
    /// as the ore broadswords use it (no charge, no speed-up, no stab; the swing numbers come from OreSwordBladeTune, which forwards to
    /// WoodenSwordTuning, and the trail geometry from OreSwordTuning), with three differences: the arm is fixed (ItemID.ZombieArm: its sprite is the
    /// vanilla item sprite, its length is measured from that sprite), the trail is a faint sickly green (ZombieArmTuning), and a hit has no flare and no extra sound.
    /// The right click (the grabbing arm) is ZombieArmGrabProjectile; while it runs this blade is ended (ZombieArmPlayer spawns a new one afterwards).
    /// MULTIPLAYER: the owner's client decides everything (the click, the hits, the damage); the base syncs the swing. No custom packets.
    /// </summary>
    public class ZombieArmBladeProjectile : ChargedBladeProjectile
    {
        // A placeholder so the mod loads; the real sprite is the item's (SpriteAsset).
        public override string Texture => "Terraria/Images/Item_" + ItemID.ZombieArm;

        IChargedBladeTuning tune;
        protected override IChargedBladeTuning Tune => tune ?? (tune = new OreSwordBladeTune(ItemID.ZombieArm));

        protected override int ItemType => ItemID.ZombieArm;

        protected override Asset<Texture2D> SpriteAsset => TextureAssets.Item[ItemID.ZombieArm];

        public override void OnSpawn(IEntitySource source)
        {
            tune = null;
            if (!Main.dedServ)
                Main.instance.LoadItem(ItemID.ZombieArm);
        }

        // The arm is ready to grab again (the refractory is over): a few green sparks along it.
        public void ReadyBurst()
        {
            if (Main.dedServ)
                return;
            Vector2 direction = Projectile.rotation.ToRotationVector2();
            float length = Tune.BladeLength * Projectile.scale;
            for (int i = 0; i < 9; i++)
            {
                Vector2 point = Projectile.Center + direction * (length * Main.rand.NextFloat(0.15f, 1f));
                Dust dust = Dust.NewDustPerfect(point, DustID.Blood, Main.rand.NextVector2Circular(1.4f, 1.4f) + new Vector2(0f, -0.6f), 100, default, Main.rand.NextFloat(0.9f, 1.3f));
                dust.noGravity = true;
            }
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Pitch = -0.9f, Volume = 0.4f });
        }

        // The arm is red while it is tired (after a long hold) and fades back to normal over the refractory.
        protected override Color TintSword(Color color)
        {
            float tired = Main.player[Projectile.owner].GetModPlayer<ZombieArmPlayer>().TiredAmount;
            return tired > 0.01f ? Color.Lerp(color, ZombieArmTuning.TiredColor, tired * ZombieArmTuning.TiredTint) : color;
        }

        protected override float OwnerCharge(Player owner) { return 0f; }

        protected override void AddOwnerCharge(Player owner, float amount) { }

        protected override bool DrawsTrail => true;

        protected override ChargedBladeTrailStyle CreateTrailStyle()
        {
            return new ZombieArmSweepTrailStyle();
        }

        // No stab: the blade never counts as fully charged (ChargedAt is above 1), these are only here because the shared blade asks for them.
        protected override bool StabAvailable(Player owner)
        {
            return false;
        }

        protected override void OnStabImpacted(Player owner) { }

        protected override void FxPlaySwing(Vector2 position, float charge) { WoodenSwordFx.PlaySwing(position); }
        protected override void FxSwingDust(Vector2 tip, Vector2 motion, float charge) { }
        protected override void FxChargeHit(Vector2 tip) { }
        protected override void FxCharged(Vector2 hand, Vector2 tip) { }
        protected override void FxPlayStabWindup(Vector2 position) { }
        protected override void FxStabImpact(Vector2 chest) { }
        protected override void FxSparkle(Vector2 hand, Vector2 tip) { }

        // A swing hit (every machine, for every hit it sees): the slap sound, no flare (removed in Z1b). The camera nudge comes from OreSwordTuning.HitShake.
        protected override void FxHitSpark(Vector2 position, float charge)
        {
            ZombieArmFx.Slap(position);
        }
    }
}