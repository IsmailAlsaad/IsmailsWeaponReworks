using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>The numbers and effects of one weapon's throw (what ThrownNPC reads). A weapon implements this over its own Tuning class.</summary>
    public interface IThrownNpcTuning
    {
        int AiOffTicks { get; }                       // the thrown enemy cannot steer or attack for this long (normal tile collision, gravity applied by hand)
        float Gravity { get; }
        float MaxFall { get; }
        float ImpactReferenceSpeed { get; }           // the speed (px per tick) at which an impact does ImpactDamageMultiplier x the base damage
        float ImpactMinSpeed { get; }                 // pixels per tick lost to a tile; less than this does nothing
        int ImpactCooldownTicks { get; }
        float ImpactDamageMultiplier { get; }
        float ImpactMaxMultiplier { get; }
        float ImpactShake { get; }                    // camera punch at the reference speed (scales with the speed)
        float CollisionMinSpeed { get; }              // a thrown enemy slower than this hurts nothing it touches
        float CollisionPadding { get; }               // the flying enemy's box counts this much bigger (forgiving)
        float CollisionVictimDamageMultiplier { get; }
        float CollisionThrownDamageMultiplier { get; }
        float CollisionKnockback { get; }
        void ImpactFx(Vector2 point, Vector2 normal, float speed);   // the weapon's particles and sound for an impact, called on every machine
    }

    /// <summary>
    /// What happens to an enemy that was thrown (the Zombie Arm's throw; the generalized form of BloodButchererGripNPC, which keeps its own copy until a
    /// cleanup patch moves it over). ThrownNPC.Launch is called on EVERY machine for the same throw (from the synced thrower): it gives the enemy its
    /// velocity and switches its AI off for AiOffTicks, with gravity applied here by hand because the AI that normally does it is not running. Normal
    /// tile collision and movement still run. A tile hit costs the enemy health from the speed it loses, and the enemies it flies through take the same
    /// kind of hit (and so does the thrown enemy), each other enemy once per throw. Every machine plays the effects; only the thrower's machine strikes
    /// (SimpleStrikeNPC syncs it). Purely a function of the synced throw, so it needs no packets; the server flags netUpdate at the launch so its copy
    /// stays the authority.
    /// </summary>
    public class ThrownNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public long LaunchTick = -1000;     // Main.GameUpdateCount stamp of the throw
        public int ImpactOwner = -1;        // who threw it (only that machine applies the damage)
        public int ImpactBaseDamage;        // the thrower's damage at the throw
        IThrownNpcTuning tuning;
        bool tracking;                      // a thrown enemy whose hits count
        bool lastKnown;                     // lastVelocity and lastPosition are from the previous tick
        Vector2 lastVelocity;               // the velocity this enemy went into the last tick's movement with
        Vector2 lastPosition;
        long lastImpactTick = -1000;
        readonly List<int> collided = new List<int>();   // the enemies this throw has already flown into (each one only once per throw)

        public bool Launched => tuning != null && Main.GameUpdateCount - LaunchTick < tuning.AiOffTicks;

        // Throws the enemy: releases any carry, gives it the velocity and starts the tracking of its hits. Call it on every machine for the same throw.
        public static void Launch(NPC npc, Vector2 velocity, int owner, int baseDamage, IThrownNpcTuning tuning)
        {
            CarriedNPC.Release(npc);
            npc.velocity = velocity;
            ThrownNPC state = npc.GetGlobalNPC<ThrownNPC>();
            state.tuning = tuning;
            state.LaunchTick = (long)Main.GameUpdateCount;
            state.ImpactOwner = owner;
            state.ImpactBaseDamage = baseDamage;
            state.tracking = true;
            state.lastKnown = false;
            state.collided.Clear();
            if (Main.netMode == NetmodeID.Server)
                npc.netUpdate = true;
        }

        public override bool PreAI(NPC npc)
        {
            if (tuning == null)
                return true;
            if (npc.GetGlobalNPC<CarriedNPC>().Held)
            {
                tracking = false;   // caught again: the carry keeps it still
                lastKnown = false;
                return true;
            }

            // What the last tick's movement did to the thrown enemy (this also runs once more on the tick the AI-off window has ended).
            if (tracking && lastKnown)
            {
                CheckCollisions(npc);
                CheckImpact(npc);
            }

            if (Launched)
            {
                if (!npc.noGravity)
                    npc.velocity.Y = Math.Min(npc.velocity.Y + tuning.Gravity, tuning.MaxFall);
                lastVelocity = npc.velocity;
                lastPosition = npc.position;
                lastKnown = true;
                return false;
            }
            tracking = false;
            lastKnown = false;
            return true;
        }

        // The tile collision that ran after the last PreAI took speed away from this enemy: vanilla flags the blocked axes (collideX / collideY) and the
        // position check makes sure it really was stopped (and not just moved by a network correction). The speed it lost is the impact.
        void CheckImpact(NPC npc)
        {
            Vector2 moved = npc.position - lastPosition;
            bool hitX = npc.collideX && Math.Abs(lastVelocity.X) > 0.5f && Math.Abs(moved.X) < Math.Abs(lastVelocity.X) - 0.25f;
            bool hitY = npc.collideY && Math.Abs(lastVelocity.Y) > 0.5f && Math.Abs(moved.Y) < Math.Abs(lastVelocity.Y) - 0.25f;
            if (!hitX && !hitY)
                return;

            Vector2 lost = new Vector2(hitX ? lastVelocity.X : 0f, hitY ? lastVelocity.Y : 0f);
            if (hitX)
                npc.velocity.X = 0f;
            if (hitY)
                npc.velocity.Y = 0f;

            float impact = lost.Length();
            if (impact < tuning.ImpactMinSpeed || Main.GameUpdateCount - lastImpactTick < tuning.ImpactCooldownTicks)
                return;
            lastImpactTick = Main.GameUpdateCount;

            Vector2 normal = -Vector2.Normalize(lost);
            Vector2 point = npc.Center + new Vector2(hitX ? Math.Sign(lastVelocity.X) * npc.width * 0.5f : 0f, hitY ? Math.Sign(lastVelocity.Y) * npc.height * 0.5f : 0f);
            tuning.ImpactFx(point, normal, impact);
            CameraShake.Punch(point, tuning.ImpactShake * MathHelper.Clamp(impact / Math.Max(1f, tuning.ImpactReferenceSpeed), 0.3f, 1.5f), 16, "ThrownNpcImpact");

            if (Main.myPlayer != ImpactOwner || npc.life <= 0 || npc.dontTakeDamage || npc.immortal)
                return;
            float multiplier = Math.Min(tuning.ImpactMaxMultiplier, tuning.ImpactDamageMultiplier * impact / Math.Max(1f, tuning.ImpactReferenceSpeed));
            int damage = Math.Max(1, (int)(ImpactBaseDamage * multiplier));
            npc.SimpleStrikeNPC(damage, lastVelocity.X >= 0f ? 1 : -1, false, 0f, DamageClass.Melee);
        }

        // The thrown enemy flew through other enemies during the last tick (the box it swept, not only where it ended up, or a fast enemy would skip thin
        // ones). Each enemy it touches (once per throw) takes the impact damage and so does the thrown enemy itself, with the same formula as a tile hit but
        // from the speed it is flying at (it loses none: it flies on if it survived).
        void CheckCollisions(NPC npc)
        {
            float speed = lastVelocity.Length();
            if (speed < tuning.CollisionMinSpeed)
                return;

            Rectangle before = new Rectangle((int)lastPosition.X, (int)lastPosition.Y, npc.width, npc.height);
            Rectangle swept = Rectangle.Union(before, npc.Hitbox);
            int padding = (int)tuning.CollisionPadding;
            swept.Inflate(padding, padding);

            Vector2 direction = lastVelocity / speed;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC other = Main.npc[i];
                if (other.whoAmI == npc.whoAmI || !Snarable.CanBite(other) || collided.Contains(i) || !swept.Intersects(other.Hitbox))
                    continue;
                collided.Add(i);

                Vector2 point = (npc.Center + other.Center) * 0.5f;
                tuning.ImpactFx(point, -direction, speed);
                CameraShake.Punch(point, tuning.ImpactShake * MathHelper.Clamp(speed / Math.Max(1f, tuning.ImpactReferenceSpeed), 0.3f, 1.5f), 16, "ThrownNpcImpact");

                if (Main.myPlayer != ImpactOwner)
                    continue;
                float multiplier = Math.Min(tuning.ImpactMaxMultiplier, tuning.ImpactDamageMultiplier * speed / Math.Max(1f, tuning.ImpactReferenceSpeed));
                int hitDirection = lastVelocity.X >= 0f ? 1 : -1;
                if (other.life > 0)
                    other.SimpleStrikeNPC(Math.Max(1, (int)(ImpactBaseDamage * multiplier * tuning.CollisionVictimDamageMultiplier)), hitDirection, false, tuning.CollisionKnockback, DamageClass.Melee);
                if (npc.life > 0 && !npc.dontTakeDamage && !npc.immortal)
                    npc.SimpleStrikeNPC(Math.Max(1, (int)(ImpactBaseDamage * multiplier * tuning.CollisionThrownDamageMultiplier)), -hitDirection, false, 0f, DamageClass.Melee);
                if (npc.life <= 0)
                    return;   // it died on that one: it flies no further
            }
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return !Launched;
        }
    }
}