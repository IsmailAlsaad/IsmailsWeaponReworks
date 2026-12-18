using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.WoodenSwords;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// The held Flymeal: the shared charged blade (Common/ChargedBlade/ChargedBladeProjectile holds the whole swing machinery), used exactly as the
    /// ore swords use it (no charge, no speed-up, no stab, the same swing and idle pose through WoodenSwordTuning), with these differences:
    /// every true hit stacks the Stinky debuff (FlymealStink.Add), the hit is a green puff and the Whoopie Cushion fart, and the blade strikes
    /// friendly town NPCs, as vanilla's Flymeal does.
    /// TOWN NPCS: a projectile never damages them by itself, so the owner's client tests the blade against them by hand while the strike is
    /// damaging (OnOwnerDamagingTick, once per NPC per swing) and strikes with NPC.SimpleStrikeNPC (it syncs itself): 2x damage, 4x on the Nurse,
    /// defense ignored (approximately: the defense the hit would lose is added back).
    /// MULTIPLAYER: the owner's client decides everything (the click, the hits, the damage, the Stinky); the base syncs the swing. The hit puff
    /// and the fart are visual only: the owner plays them from OnHitNPC, the other machines from the shared blade's remote hit tracker (both
    /// call FxHitSpark). AddBuff and SimpleStrikeNPC sync themselves. No custom packets.
    /// </summary>
    public class FlymealBladeProjectile : ChargedBladeProjectile
    {
        // A placeholder so the mod loads; the real sprite is the held item's (SpriteAsset).
        public override string Texture => "Terraria/Images/Item_" + ItemID.Flymeal;

        IChargedBladeTuning tune;
        protected override IChargedBladeTuning Tune => tune ?? (tune = new FlymealBladeTune(ItemID.Flymeal));

        protected override int ItemType => ItemID.Flymeal;

        protected override Asset<Texture2D> SpriteAsset => TextureAssets.Item[ItemID.Flymeal];

        protected override float GripSideOffset => FlymealTuning.GripSideOffset;

        readonly HashSet<int> struckTown = new HashSet<int>(); // owner only: the town NPCs this swing has already struck

        public override void OnSpawn(IEntitySource source)
        {
            if (!Main.dedServ)
                Main.instance.LoadItem(ItemID.Flymeal);
        }

        protected override float OwnerCharge(Player owner) { return 0f; }

        protected override void AddOwnerCharge(Player owner, float amount) { }

        protected override bool DrawsTrail => true;

        protected override ChargedBladeTrailStyle CreateTrailStyle()
        {
            return new FlymealSweepTrailStyle();
        }

        // No stab: the blade never counts as fully charged (ChargedAt is above 1), these are only here because the shared blade asks for them.
        protected override bool StabAvailable(Player owner)
        {
            return false;
        }

        protected override void OnStabImpacted(Player owner) { }

        protected override void FxPlaySwing(Vector2 position, float charge) { WoodenSwordFx.PlaySwing(position); }
        protected override void FxSwingDust(Vector2 tip, Vector2 motion, float charge) { FlymealFx.SlashDust(tip); }
        protected override void FxChargeHit(Vector2 tip) { }
        protected override void FxCharged(Vector2 hand, Vector2 tip) { }
        protected override void FxPlayStabWindup(Vector2 position) { }
        protected override void FxStabImpact(Vector2 chest) { }
        protected override void FxSparkle(Vector2 hand, Vector2 tip) { }

        protected override Vector3 SwingLight(float charge)
        {
            return new Vector3(0.35f, 0.6f, 0.1f) * FlymealTuning.SwingLight;
        }

        // Every machine, for every hit it sees (the owner's real hit, the others' tracked hit): a green puff and the fart.
        protected override void FxHitSpark(Vector2 position, float charge)
        {
            FlymealFx.HitSpark(position);
            FlymealFx.PlayHit(position);
        }

        // Every machine, every tick: fumes drift up off the blade, so the sword itself looks stinky (also while it idles).
        protected override void TickVisuals(ChargedBladePose pose)
        {
            FlymealFx.EdgeStink(pose.Hand, pose.Tip, pose.Striking);
        }

        // Owner's client, for every true melee hit: +StinkAddTicks of Stinky.
        protected override void OnOwnerHit(NPC target, NPC.HitInfo hit, bool fullBefore)
        {
            FlymealStink.Add(target, FlymealTuning.StinkAddTicks, Main.player[Projectile.owner], Projectile.damage);
        }

        protected override void OnOwnerSwingBegan()
        {
            struckTown.Clear();
        }

        // Owner's client, every damaging tick: friendly town NPCs the blade touches (vanilla's Flymeal rules).
        protected override void OnOwnerDamagingTick()
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || !npc.friendly || !npc.townNPC || npc.dontTakeDamage || npc.immortal || struckTown.Contains(i))
                    continue;
                if (!BladeTouchesBox(npc.Hitbox, Tune.HitWidth * Projectile.scale))
                    continue;

                struckTown.Add(i);
                float multiplier = npc.type == NPCID.Nurse ? FlymealTuning.NurseDamageMultiplier : FlymealTuning.TownDamageMultiplier;
                float defenseLoss = npc.defense * (Main.masterMode ? 1f : Main.expertMode ? 0.75f : 0.5f); // what the hit would lose to defense, added back
                int damage = (int)(Projectile.damage * multiplier + defenseLoss);
                int direction = npc.Center.X > Main.player[Projectile.owner].Center.X ? 1 : -1;
                npc.SimpleStrikeNPC(damage, direction, false, Projectile.knockBack, DamageClass.Melee);
                FlymealStink.Add(npc, FlymealTuning.StinkAddTicks, Main.player[Projectile.owner], Projectile.damage);
                FxHitSpark(npc.Center, 0f);
                CameraShake.Punch(npc.Center, FlymealTuning.HitShake * 0.6f, 8);
            }
        }
    }
}