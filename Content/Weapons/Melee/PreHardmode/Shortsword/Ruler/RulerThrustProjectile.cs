using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Ruler
{
    /// <summary>
    /// The held Ruler: the shared HeldSpearProjectile (the ore shortswords' stab) with a ruler built from sections. One burst is
    /// RulerTuning.Stabs stabs toward the cursor, then a cooldown. The ruler is drawn as 1 bottom + X body sections + 1 cap (RulerFx.DrawRuler)
    /// and its reach and hit line grow with X. Every HitsPerSection hits add a section (RulerPlayer): the new section flashes white, a click
    /// plays and sparkles fly from the new tip. RulerHighlight.png is drawn at the tip on every stab.
    /// SPAWN VALUES: ai[0] = seed + 10000 * X (the base's mode slot), ai[1] = 0, ai[2] = the aim (HeldAim.Capture).
    /// MULTIPLAYER: the owner's client decides everything (the click, the aim, every hit, the hit count, the growth and the break, RulerPlayer).
    /// X travels in ai[0]: when it changes mid-burst the owner rewrites ai[0] with netUpdate, and every machine sees the new length (and plays
    /// the growth effect itself when X went up). Hit effects come from the owner's OnHitNPC and the other machines' RemoteHitTracker (FxHit).
    /// </summary>
    public class RulerThrustProjectile : HeldSpearProjectile
    {
        bool countedThisStab;     // owner only: this stab already counted a hit toward growing
        int shownSections = -1;   // per machine: the length drawn last tick (to see a growth arrive)
        int flashTicks;           // per machine, visual only

        /// <summary>The ruler's body section count (synced in ai[0]).</summary>
        public int Sections => Math.Clamp(Mode, RulerTuning.MinSections, RulerTuning.MaxSections);

        protected override int ItemType => ItemID.Ruler;
        protected override ThrustChain Chain => RulerTuning.Chain();
        protected override float Reach => RulerTuning.Reach;
        protected override ThrustPalette Palette => RulerTuning.Palette;
        protected override float SpearScale => RulerTuning.RulerScale;
        protected override float GripFraction => RulerTuning.GripPixels / Math.Max(1f, RulerFx.LengthOf(Sections));   // a fixed grip, whatever the length
        protected override float HitWidth => RulerTuning.HitWidth;
        protected override int TrailLifeTicks => 0;
        protected override int TrailRails => 0;
        protected override float TrailOpacity => 0f;
        protected override float HitStartFraction => RulerTuning.HitStartScale;
        protected override float HitLengthFraction => RulerTuning.HitLengthScale;
        protected override bool DebugHitbox => RulerTuning.ShowHitbox;
        protected override float TipLight => 0f;   // the Ruler gives off no light

        // Owner only: decided a whole stab ahead, so the other machines hear about the end in time. Keeps stabbing while the button is held.
        protected override bool ShouldContinue(int index)
        {
            return Owner.controlUseItem;
        }

        protected override float ShaftLength()
        {
            return RulerFx.LengthOf(Sections) * Projectile.scale;
        }

        /// <summary>The world middle of body section 'index' (0 = next to the bottom) as posed this tick.</summary>
        public Vector2 SectionCenter(int index)
        {
            return Butt + Direction * (RulerFx.BodyCenter(index) * Projectile.scale);
        }

        /// <summary>Owner only: a new length (a growth or a break), sent to every machine.</summary>
        public void SetSections(int sections)
        {
            if (!IsOwner)
                return;
            Projectile.ai[0] = Seed + 10000 * Math.Clamp(sections, RulerTuning.MinSections, RulerTuning.MaxSections);
            Projectile.netUpdate = true;
        }

        public override void AI()
        {
            base.AI();
            if (!Projectile.active)
                return;

            int now = Sections;
            if (shownSections >= 0 && now > shownSections)
            {
                flashTicks = RulerTuning.GrowFlashTicks;
                RulerFx.Grow(Tip, Direction, now);
            }
            shownSections = now;
            if (flashTicks > 0)
                flashTicks--;
        }

        protected override void OnStrikeStart(int index)
        {
            countedThisStab = false;
        }

        // Owner's client: count the stab (once, however many enemies it pierces); every HitsPerSection counted stabs the ruler gets a section longer.
        protected override void OnTipHit(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!IsOwner || countedThisStab)
                return;
            countedThisStab = true;
            RulerPlayer ruler = Owner.GetModPlayer<RulerPlayer>();
            if (ruler.AddHit())
                SetSections(ruler.Sections);
        }

        // The Ruler shows nothing on a hit: no flare and no hit sound (the base's spark is not inherited either).
        protected override void FxHit(Vector2 contact, NPC target) { }

        protected override void DrawSpearSprite(Color lightColor, float glow)
        {
            Color color = lightColor;   // lit by the world only: no glow brightening
            float flash = flashTicks / (float)Math.Max(1, RulerTuning.GrowFlashTicks);
            RulerFx.DrawRuler(ModContent.GetInstance<RulerArt>().Sections(), Butt, Direction, Projectile.spriteDirection, Projectile.scale, Sections, color, flash);
        }

        protected override void DrawOverSprite(Color lightColor)
        {
            RulerFx.DrawHighlight(ModContent.GetInstance<RulerArt>().Highlight(), Tip, Direction, Projectile.spriteDirection, Projectile.scale, StrikeTick);
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
    }
}