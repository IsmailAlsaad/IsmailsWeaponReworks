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
        // more every BugEveryTicks, at most BugMaxPerEnemy per enemy and BugMaxPerPlayer in all. The bugs actually hovering over an enemy are
        // counted (a bug can switch to another enemy), so an enemy that lost one gets a new one.
        void TickStinky()
        {
            if (Player.dead)
            {
                stinky.Clear();
                return;
            }
            if (stinky.Count == 0)
                return;

            int bugType = ModContent.ProjectileType<FlymealStinkbugProjectile>();
            if (bugCounts == null || bugCounts.Length != Main.maxNPCs)
                bugCounts = new int[Main.maxNPCs];
            int total = CountBugs(bugType, bugCounts); // all the player's bugs in the world; bugCounts = per enemy (the ones not leaving)
            for (int i = stinky.Count - 1; i >= 0; i--)
            {
                StinkTarget target = stinky[i];
                NPC npc = Main.npc[target.Index];
                if (!npc.active || npc.type != target.Type || npc.life <= 0)
                {
                    // It died (the same enemy, its life gone: from any cause, also on this client when someone else struck the last blow), as
                    // opposed to despawning or leaving: its fart cloud appears where it was.
                    if (npc.type == target.Type && npc.life <= 0)
                        SpawnCloud(npc.Center, target.Damage);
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
                if (bugCounts[target.Index] >= wanted)
                    continue;
                if (total >= FlymealTuning.BugMaxPerPlayer)
                    continue; // the player's swarm is full: try again next tick
                SpawnBug(target, npc, bugType);
                bugCounts[target.Index]++;
                total++;
            }
        }

        int[] bugCounts;

        // Counts the player's stinkbugs: the return value is all of them (also the leaving ones, they still count toward the player's limit);
        // perEnemy[npc index] gets the ones that are not leaving.
        int CountBugs(int bugType, int[] perEnemy)
        {
            Array.Clear(perEnemy, 0, perEnemy.Length);
            int count = 0;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (!projectile.active || projectile.owner != Player.whoAmI || projectile.type != bugType)
                    continue;
                count++;
                int index = (int)projectile.ai[0];
                if (projectile.ai[1] < 1f && index >= 0 && index < perEnemy.Length)
                    perEnemy[index]++;
            }
            return count;
        }

        // Owner's client: the fart cloud of a dead stinky enemy, a real projectile (so every machine sees it). Its damage field carries the sword's
        // damage, which the enemies it makes stinky use for their stinkbug stings.
        void SpawnCloud(Vector2 position, int swordDamage)
        {
            Projectile.NewProjectile(Player.GetSource_FromThis(), position, Vector2.Zero, ModContent.ProjectileType<FlymealCloudProjectile>(), Math.Max(1, swordDamage), 0f, Player.whoAmI);
        }

        // A real projectile (so every machine sees it): ai[0] = the target, ai[1] = 0 (hovering), ai[2] = the bug's seed. It starts high above the
        // enemy (BugSpawnHeight) and fades in while it floats down, as if it were attracted from outside.
        void SpawnBug(StinkTarget target, NPC npc, int bugType)
        {
            Vector2 position = npc.Top + new Vector2(Main.rand.NextFloat(-0.4f, 0.4f) * npc.width, -FlymealTuning.BugSpawnHeight);
            Projectile.NewProjectile(Player.GetSource_FromThis(), position, Vector2.Zero, bugType, 0, 0f, Player.whoAmI, target.Index, 0f, Main.rand.NextFloat(1f, 1000f));
        }

        // Owner's client: the closest other Stinky enemy (not 'excludeIndex') nearer to 'from' than 'maxDistance' that still has room for a bug
        // (fewer than BugMaxPerEnemy hovering over it). Used by a bug that wants to switch to an enemy closer to it.
        public bool FindCloserStinky(Vector2 from, int excludeIndex, float maxDistance, out int index, out int type)
        {
            index = -1;
            type = 0;
            float best = maxDistance;
            int bugType = ModContent.ProjectileType<FlymealStinkbugProjectile>();
            foreach (StinkTarget target in stinky)
            {
                if (target.Index == excludeIndex || !target.SeenStinky)
                    continue;
                NPC npc = Main.npc[target.Index];
                if (!npc.active || npc.type != target.Type || npc.life <= 0 || !npc.HasBuff(BuffID.Stinky))
                    continue;
                float distance = Vector2.Distance(from, npc.Center);
                if (distance >= best || HoveringOver(target.Index, bugType) >= FlymealTuning.BugMaxPerEnemy)
                    continue;
                best = distance;
                index = target.Index;
                type = target.Type;
            }
            return index >= 0;
        }

        int HoveringOver(int npcIndex, int bugType)
        {
            int count = 0;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == bugType && projectile.ai[1] < 1f && (int)projectile.ai[0] == npcIndex)
                    count++;
            }
            return count;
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