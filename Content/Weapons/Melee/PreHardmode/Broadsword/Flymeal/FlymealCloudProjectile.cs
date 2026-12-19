using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// The fart cloud of a stinky enemy that died: a no-damage cloud (green and yellow dust and smoke gores, in the style of the Purple Clubberfish's
    /// bubble pop) that gives every other enemy inside +CloudStinkTicks of Stinky, once each, during its first CloudApplyTicks ticks. An enemy that
    /// gets Stinky joins the owner's list (FlymealStink.Add), so the swarm gathers over it and, if it dies while stinky, it makes its own cloud.
    /// MULTIPLAYER: spawned by the owner's client (FlymealPlayer.SpawnCloud; tModLoader syncs the projectile; Projectile.damage carries the sword's
    /// damage for the stings of the new targets). Every machine plays the pop and the lingering cloud for itself; only the owner's client applies
    /// Stinky (AddBuff syncs itself). Never damages anything.
    /// </summary>
    public class FlymealCloudProjectile : ModProjectile
    {
        // Never drawn as a sprite, so any existing vanilla texture will do.
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CrystalShard;

        float Age => Projectile.localAI[0];
        bool IsOwner => Projectile.owner == Main.myPlayer;

        // Owner only: the NPC slots this cloud has already dealt with (allocated on first use: projectile instances are clones and would share it).
        HashSet<int> affected;

        public override void SetDefaults()
        {
            Projectile.width = (int)(FlymealTuning.CloudRadiusPx * 2f);
            Projectile.height = (int)(FlymealTuning.CloudRadiusPx * 2f);
            Projectile.aiStyle = -1;
            Projectile.friendly = false; // it never damages anything
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = FlymealTuning.CloudTicks + 2;
        }

        public override void AI()
        {
            if (Age == 0f)
                FlymealFx.CloudPop(Projectile.Center);
            Projectile.localAI[0]++;

            float life = MathHelper.Clamp(Age / Math.Max(1f, FlymealTuning.CloudTicks), 0f, 1f);
            FlymealFx.CloudTick(Projectile.Center, FlymealTuning.CloudRadiusPx, life);
            Lighting.AddLight(Projectile.Center, 0.4f * (1f - life), 0.55f * (1f - life), 0.1f * (1f - life));

            if (IsOwner && Age <= FlymealTuning.CloudApplyTicks)
                ApplyStinky();
            if (Age >= FlymealTuning.CloudTicks)
                Projectile.Kill();
        }

        // Owner's client only: +CloudStinkTicks of Stinky on every other enemy that touches the circle, once each. Town NPCs and critters only when
        // CloudAffectsTownNpcs says so (critters never).
        void ApplyStinky()
        {
            if (affected == null)
                affected = new HashSet<int>();
            Player owner = Main.player[Projectile.owner];
            float radius = FlymealTuning.CloudRadiusPx;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.life <= 0 || affected.Contains(i))
                    continue;
                if (npc.townNPC ? !FlymealTuning.CloudAffectsTownNpcs : npc.friendly)
                    continue;
                Rectangle box = npc.Hitbox;
                Vector2 closest = new Vector2(MathHelper.Clamp(Projectile.Center.X, box.Left, box.Right), MathHelper.Clamp(Projectile.Center.Y, box.Top, box.Bottom));
                if (Vector2.DistanceSquared(Projectile.Center, closest) > radius * radius)
                    continue;
                affected.Add(i);
                if (npc.buffImmune[BuffID.Stinky])
                    continue;
                FlymealStink.Add(npc, FlymealTuning.CloudStinkTicks, owner, Projectile.damage);
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}