using System;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>
    /// The damage over time of the stuck spikes. The spikes are synced projectiles, so every machine counts them for itself and the life
    /// loss runs like any other damage over time: no buff and no packet. A worm takes it on its head, where its life is.
    /// </summary>
    public class TentacleSpikeNPC : GlobalNPC
    {
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.dontTakeDamage)
                return;
            // More than the cap can only happen if two players stick one in the same moment; the extra one does nothing.
            int spikes = Math.Min(TentacleSpikeTally.Stuck[npc.whoAmI], TentacleSpikeTuning.SpikesPerEnemy);
            if (spikes <= 0)
                return;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            int perSecond = Math.Max(1, TentacleSpikeTuning.SpikeDps) * spikes;
            npc.lifeRegen -= perSecond * 2;   // lifeRegen counts half-life per second
            if (damage < perSecond)
                damage = perSecond;
        }
    }

    /// <summary>Once per tick, before the enemies update: how many spikes each one carries.</summary>
    public class TentacleSpikeTally : ModSystem
    {
        public static int[] Stuck = new int[Main.maxNPCs + 1];

        public override void PreUpdateNPCs()
        {
            Array.Clear(Stuck, 0, Stuck.Length);
            int type = ModContent.ProjectileType<TentacleSpikeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || p.type != type)
                    continue;
                int index = (int)p.ai[0];
                if (index >= 0 && index < Main.maxNPCs && Main.npc[index].active)
                    Stuck[TentacleSpikeProjectile.Root(Main.npc[index])]++;
            }
        }
    }
}