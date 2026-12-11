using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>
    /// The held Gladius: the shared HeldSpearProjectile core with the ore shortswords' numbers (OreShortswordTuning), so it stabs exactly like
    /// them. Hit effects are the ore broadswords' (a flare and the metal hit sound) and every stab draws GladiusHighlight.png over the sword.
    /// What it adds: each stab that hits at least one enemy counts once toward the 10th, which calls up the ground javelin (GladiusPlayer).
    /// MULTIPLAYER: the owner's client decides everything (click, aim, hits, damage, the count and the javelin), exactly as the Spear does.
    /// The flare, sound and highlight are visual only, each machine drawing its own copy.
    /// </summary>
    public class GladiusThrustProjectile : HeldSpearProjectile
    {
        // A placeholder so the mod loads; the real sprite is the held item's (SpriteAsset).
        public override string Texture => "Terraria/Images/Item_" + ItemID.Gladius;

        FlareParticleSet flares;
        int countedThrust = -1;   // owner only: the last stab that was counted, so one stab hitting three enemies counts once

        protected override int ItemType => ItemID.Gladius;
        protected override ThrustChain Chain => GladiusTuning.Chain;
        protected override float Reach => GladiusTuning.StabDistance;
        protected override ThrustPalette Palette => OreShortswordTuning.Palette;
        protected override float SpearScale => OreShortswordTuning.SwordScale;
        protected override float GripFraction => OreShortswordTuning.GripFraction;
        protected override float HitWidth => GladiusTuning.HitWidth;
        protected override int TrailLifeTicks => 0;
        protected override int TrailRails => 0;
        protected override float TrailOpacity => 0f;
        protected override float PixelSize => OreShortswordTuning.PixelSize;
        protected override float HitStartFraction => GladiusTuning.HitStart;
        protected override float HitLengthFraction => GladiusTuning.HitEnd;
        protected override bool DebugHitbox => GladiusTuning.ShowHitbox;

        protected override Asset<Texture2D> SpriteAsset
        {
            get
            {
                if (!Main.dedServ)
                    Main.instance.LoadItem(ItemType);
                return TextureAssets.Item[ItemType];
            }
        }

        public override void AI()
        {
            base.AI();
            if (!Projectile.active)
                return;
            flares?.Tick();
        }

        // Endless burst (GladiusTuning.Stabs = 0): the owner keeps stabbing while the button is held.
        protected override bool ShouldContinue(int index)
        {
            return Owner.controlUseItem;
        }

        // Owner only (OnHitNPC): the first hit of each stab counts toward the javelin.
        protected override void OnTipHit(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!IsOwner || ThrustIndex == countedThrust)
                return;
            countedThrust = ThrustIndex;
            Owner.GetModPlayer<GladiusPlayer>().CountStab(target, Projectile);
        }

        // Every machine, for every hit it sees: a flare where the blade touched the enemy and the metal hit sound.
        protected override void FxHit(Vector2 contact, NPC target)
        {
            if (Main.dedServ)
                return;

            Color color = Color.Lerp(Color.White, GladiusTuning.Tint, OreSwordTuning.FlareTint);
            if (flares == null)
                flares = new FlareParticleSet(new OreSwordFlareStyle());
            Vector2 point = Contact.EntryPoint(Butt, Tip, target.Hitbox);   // where the blade line enters the enemy's box
            flares.Add(point, color);
            MetalSparks.Burst(point, Owner.MountedCenter, GladiusTuning.Tint);
            OreSwordFx.PlayHit(point, 0.3f, 1f, 0.3f);
        }

        protected override void DrawOverSprite(Color lightColor)
        {
            Color tint = Color.Lerp(Color.White, GladiusTuning.Tint, OreShortswordTuning.HighlightTint);
            OreShortswordFx.DrawHighlight(ModContent.GetInstance<GladiusArt>().Highlight(), Butt, Projectile.rotation, Projectile.spriteDirection, Projectile.scale, StrikeTick, tint);
            flares?.Draw();
        }

        // The flares outlive the projectile (the burst ends): they finish their life on their own.
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            DetachedFlares.Hand(flares);
            flares = null;
        }
    }
}