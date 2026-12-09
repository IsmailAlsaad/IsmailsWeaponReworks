using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Ruler
{
    /// <summary>
    /// The Ruler's length and hit count. Never saved: a new session (and, with RulerTuning.ResetOnDeath, a death) starts at StartSections.
    /// MULTIPLAYER: only the owner's client uses these numbers (the hit count in RulerThrustProjectile.OnTipHit, the break in OnHurt). Other
    /// machines never read them: they get the length from the thrust projectile's ai[0] and the broken pieces as normal spawned projectiles.
    /// </summary>
    public class RulerPlayer : ModPlayer
    {
        public int Sections = 1;
        public int Hits;

        public override void Initialize()
        {
            Reset();
        }

        public override void UpdateDead()
        {
            if (RulerTuning.ResetOnDeath)
                Reset();
        }

        void Reset()
        {
            Sections = Math.Clamp(RulerTuning.StartSections, RulerTuning.MinSections, RulerTuning.MaxSections);
            Hits = 0;
        }

        /// <summary>Owner only: one enemy hit. True when it made the ruler a section longer.</summary>
        public bool AddHit()
        {
            if (Sections >= RulerTuning.MaxSections)
            {
                Hits = 0;
                return false;
            }
            Hits++;
            if (Hits < Math.Max(1, RulerTuning.HitsPerSection))
                return false;
            Hits = 0;
            Sections++;
            return true;
        }

        // Runs on the hurt player's own client (guarded): the top sections snap off and fall as fragments.
        public override void OnHurt(Player.HurtInfo info)
        {
            if (Player.whoAmI != Main.myPlayer || !ReworkToggle.IsActive(ItemID.Ruler))
                return;
            if (RulerTuning.BreakOnlyWhileHeld && Player.HeldItem.type != ItemID.Ruler)
                return;

            int count = Math.Min(RulerTuning.BreakSections, Sections - RulerTuning.MinSections);
            if (count <= 0)
                return;

            RulerThrustProjectile held = FindHeld();
            Vector2[] spots = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                int index = Sections - 1 - i;   // from the top
                spots[i] = held != null ? held.SectionCenter(index) : Player.MountedCenter + new Vector2(Player.direction * 10f, (-10f - RulerTuning.BodyHeight * i) * Player.gravDir);
            }

            Sections -= count;
            held?.SetSections(Sections);

            Item ruler = Player.HeldItem.type == ItemID.Ruler ? Player.HeldItem : ContentSamples.ItemsByType[ItemID.Ruler];
            int damage = Math.Max(1, (int)(Player.GetWeaponDamage(ruler) * RulerTuning.FragmentDamageMultiplier));
            int side = info.HitDirection != 0 ? info.HitDirection : (Main.rand.NextBool() ? 1 : -1);
            int type = ModContent.ProjectileType<RulerFragmentProjectile>();
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = new Vector2(side * Main.rand.NextFloat(RulerTuning.FragmentLaunchSideMin, RulerTuning.FragmentLaunchSideMax) + Main.rand.NextFloat(-1f, 1f),
                    -Main.rand.NextFloat(RulerTuning.FragmentLaunchUpMin, RulerTuning.FragmentLaunchUpMax) * Player.gravDir);
                int style = Main.rand.Next(Math.Max(1, RulerTuning.FragmentStyles));
                Projectile.NewProjectile(Player.GetSource_FromThis(), spots[i], velocity, type, damage, RulerTuning.FragmentKnockback, Player.whoAmI, style, i, Main.rand.NextFloat());
            }
            LimitFragments(type);
        }

        RulerThrustProjectile FindHeld()
        {
            int type = ModContent.ProjectileType<RulerThrustProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (p.active && p.owner == Player.whoAmI && p.type == type)
                    return p.ModProjectile as RulerThrustProjectile;
            }
            return null;
        }

        // At most FragmentMaxPerPlayer pieces: the oldest (least time left) break first. Kill is synced by the owner.
        void LimitFragments(int type)
        {
            while (true)
            {
                int count = 0;
                Projectile oldest = null;
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (!p.active || p.owner != Player.whoAmI || p.type != type)
                        continue;
                    count++;
                    if (oldest == null || p.timeLeft < oldest.timeLeft)
                        oldest = p;
                }
                if (count <= Math.Max(1, RulerTuning.FragmentMaxPerPlayer) || oldest == null)
                    return;
                oldest.Kill();
            }
        }
    }
}