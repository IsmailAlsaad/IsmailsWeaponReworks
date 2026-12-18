using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// Keeps the held blade alive: whenever the Flymeal is held (and its rework is on) and no FlymealBladeProjectile exists, the owner's client
    /// spawns one. The blade removes itself when another item is held. Nothing here is synced: the projectile is a normal owner-spawned projectile.
    /// </summary>
    public class FlymealPlayer : ModPlayer
    {
        /// <summary>One enemy this player has made stinky (owner's client only; nothing here is synced). The stinkbug swarm and the fart cloud (F3) read it.</summary>
        public class StinkTarget
        {
            public int Index;            // the NPC's slot
            public int Type;             // its type (a reused slot is not the same enemy)
            public Vector2 LastCenter;   // where it was last seen (the death cloud of F3 goes here)
            public int Age;              // ticks Stinky has been active on it
            public int Spawned;          // stinkbugs spawned for it so far
            public int Damage;           // the sword's damage on the last hit
            public bool SeenStinky;      // the debuff has shown up on it at least once
            public int Grace;            // ticks waited for the debuff to show up
        }

        readonly List<StinkTarget> stinky = new List<StinkTarget>();

        public override void OnRespawn()
        {
            stinky.Clear();
        }

        // Owner's client only: the Flymeal just made 'npc' stinky (FlymealStink.Add). The target joins the list (or has its damage refreshed).
        public void Track(NPC npc, int swordDamage)
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            foreach (StinkTarget target in stinky)
            {
                if (target.Index == npc.whoAmI && target.Type == npc.type)
                {
                    target.Damage = swordDamage;
                    return;
                }
            }
            stinky.Add(new StinkTarget { Index = npc.whoAmI, Type = npc.type, LastCenter = npc.Center, Damage = swordDamage });
        }

        // Owner's client: is this enemy still on the list (the stinkbugs of it stay while it is)?
        public bool IsStinky(int index, int type)
        {
            foreach (StinkTarget target in stinky)
            {
                if (target.Index == index && target.Type == type)
                    return true;
            }
            return false;
        }

        // Owner's client: what one sting on this enemy does (a fraction of the sword's damage), 0 when the enemy is not on the list.
        public int StingDamage(int index, int type)
        {
            foreach (StinkTarget target in stinky)
            {
                if (target.Index == index && target.Type == type)
                    return Math.Max(1, (int)(target.Damage * FlymealTuning.StingDamageFraction));
            }
            return 0;
        }

        // Owner's client, every tick (also while the sword is put away: the debuff and its bugs go on): ages every stinky enemy, drops the ones that
        // lost Stinky or went away (their bugs see it and fly off), and spawns the swarm: the first bug BugFirstTicks after Stinky started, then one
        // more every BugEveryTicks, at most BugMaxPerEnemy per enemy and BugMaxPerPlayer in all.
        void TickStinky()
        {
            if (Player.dead)
            {
                stinky.Clear();
                return;
            }

            int bugType = ModContent.ProjectileType<FlymealStinkbugProjectile>();
            int total = -1; // the player's bugs in the world, counted only when one is about to be spawned
            for (int i = stinky.Count - 1; i >= 0; i--)
            {
                StinkTarget target = stinky[i];
                NPC npc = Main.npc[target.Index];
                if (!npc.active || npc.type != target.Type || npc.life <= 0)
                {
                    stinky.RemoveAt(i);
                    continue;
                }
                target.LastCenter = npc.Center;

                if (npc.HasBuff(BuffID.Stinky))
                {
                    target.SeenStinky = true;
                    target.Age++;
                }
                else if (target.SeenStinky || ++target.Grace > FlymealTuning.StinkGraceTicks)
                {
                    stinky.RemoveAt(i);
                    continue;
                }

                int wanted = target.Age < FlymealTuning.BugFirstTicks ? 0 : Math.Min(FlymealTuning.BugMaxPerEnemy, 1 + (target.Age - FlymealTuning.BugFirstTicks) / Math.Max(1, FlymealTuning.BugEveryTicks));
                if (target.Spawned >= wanted)
                    continue;
                if (total < 0)
                    total = CountBugs(bugType);
                if (total >= FlymealTuning.BugMaxPerPlayer)
                    continue; // the player's swarm is full: try again next tick
                SpawnBug(target, npc, bugType);
                target.Spawned++;
                total++;
            }
        }

        int CountBugs(int bugType)
        {
            int count = 0;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == bugType)
                    count++;
            }
            return count;
        }

        // A real projectile (so every machine sees it): ai[0] = the target, ai[1] = 0 (hovering), ai[2] = the bug's seed.
        void SpawnBug(StinkTarget target, NPC npc, int bugType)
        {
            Vector2 position = npc.Top + new Vector2(Main.rand.NextFloat(-0.3f, 0.3f) * npc.width, -10f);
            Projectile.NewProjectile(Player.GetSource_FromThis(), position, Main.rand.NextVector2Circular(2f, 2f), bugType, 0, 0f, Player.whoAmI, target.Index, 0f, Main.rand.NextFloat(1f, 1000f));
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI == Main.myPlayer)
                TickStinky();

            if (Player.whoAmI != Main.myPlayer || Player.dead || Player.noItems || Player.CCed)
                return;
            Item item = Player.HeldItem;
            if (item.type != ItemID.Flymeal || !ReworkToggle.Holds(Player, item.type))
                return;

            int type = ModContent.ProjectileType<FlymealBladeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == type)
                    return;
            }
            Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.MountedCenter, Vector2.Zero, type,
                Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item, item.knockBack), Player.whoAmI);
        }
    }
}