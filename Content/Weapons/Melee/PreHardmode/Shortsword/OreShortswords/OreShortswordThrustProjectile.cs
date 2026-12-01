using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords
{
    /// <summary>
    /// The held ore shortsword: the shared HeldSpearProjectile (the Spear, Swordfish and Trident core) with a sword for a spear. One burst is
    /// N stabs toward the cursor, each a little off the aim, then a cooldown. One class serves all eight swords: the metal travels in the spawn
    /// value ai[0] (the base's "mode", 10000 * column), so every machine derives the same sword, sprite, stab count and timeline from it plus
    /// the projectile's age, with no packets. Hit effects are the ore broadswords': a flare tinted toward the metal and the metal hit sound.
    /// Each stab also draws ShortswordHighlight.png over the sprite (additive, stretching along the stab and fading).
    /// MULTIPLAYER: the owner's client decides everything (the click, the aim, every hit, the damage), exactly as the Spear does. The flare, the
    /// sound and the highlight are visual only: the owner adds them from OnHitNPC, the other machines from the base's remote hit tracker (both
    /// call FxHit), and each machine draws its own copy.
    /// </summary>
    public class OreShortswordThrustProjectile : HeldSpearProjectile
    {
        // A placeholder so the mod loads; the real sprite is the held item's (SpriteAsset).
        public override string Texture => "Terraria/Images/Item_" + ItemID.CopperShortsword;

        FlareParticleSet flares;
        Asset<Texture2D> highlightArt;
        bool highlightTried;

        int Column => Math.Clamp(Mode, 0, OreShortswordMetals.MetalCount - 1);

        protected override int ItemType => OreShortswordMetals.ItemOf(Column);
        protected override ThrustChain Chain => OreShortswordTuning.Chain(Column);
        protected override float Reach => OreShortswordTuning.Reach;
        protected override ThrustPalette Palette => OreShortswordTuning.Palette;
        protected override float SpearScale => OreShortswordTuning.SwordScale;
        protected override float GripFraction => OreShortswordTuning.GripFraction;
        protected override float HitWidth => OreShortswordTuning.HitWidth;
        protected override int TrailLifeTicks => 0;
        protected override int TrailRails => 0;
        protected override float TrailOpacity => 0f;
        protected override float PixelSize => OreShortswordTuning.PixelSize;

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
            flares?.Tick();
        }

        // Every machine, for every hit it sees: a flare where the blade touched the enemy, tinted toward the metal, and the metal hit sound.
        protected override void FxHit(Vector2 contact, NPC target)
        {
            if (Main.dedServ)
                return;

            OreSpec metal = OreShortswordMetals.Spec(Column);
            Color color = Color.Lerp(Color.White, metal.Tint, OreSwordTuning.FlareTint);
            if (flares == null)
                flares = new FlareParticleSet(new OreSwordFlareStyle());
            Vector2 point = Contact.EntryPoint(Butt, Tip, target.Hitbox);   // where the blade line enters the enemy's box
            flares.Add(point, color);
            OreSwordFx.PlayHit(point);
        }

        protected override void DrawOverSprite(Color lightColor)
        {
            if (!highlightTried)
            {
                highlightTried = true;
                ModContent.RequestIfExists(OreShortswordFx.HighlightPath, out highlightArt);
            }
            Texture2D art = highlightArt != null && highlightArt.IsLoaded ? highlightArt.Value : null;
            OreShortswordFx.DrawHighlight(art, Butt, Direction, ShaftLength(), Projectile.scale, StrikeTick, Column);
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