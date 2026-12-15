using System;
using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>
    /// A spike that has left the tentacle: stuck in an enemy, flying after bouncing off a full one, or stuck in a tile.
    /// ai[0] = the enemy's index, or Flying, or InTile, or Evicted (the oldest, pushed out by a newer one: every machine removes it).
    /// ai[1] = stuck only: the world angle its tip points. ai[2] = when it left the tentacle, to tell the oldest.
    /// velocity = stuck in an enemy: the entry point relative to the enemy's center (it does not move by itself); flying: its velocity.
    /// The damage over time is not here: TentacleSpikeNPC counts the spikes in each enemy.
    /// MULTIPLAYER: the owner's client decides what it sticks into and sends ai; every machine runs the flight, the lifetime and the look.
    /// No custom packets.
    /// </summary>
    public class TentacleSpikeProjectile : ModProjectile
    {
        public static int Flying => -1;
        public static int InTile => -2;
        public static int Evicted => -3;

        // The vanilla fallback while Spike.png does not exist: an arrow, which points up like the spike.
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

        // Per machine, never synced.
        int lastState = int.MinValue;
        int age;
        int npcType = -1;
        int waited;
        bool halted;           // hit a tile on a machine that is waiting for the owner's word
        bool tileWatched;
        Point tile;
        float angle;           // the world angle the tip points
        SweepTrail trail;

        int skipRoot = -1;     // owner only: the enemy it just bounced off

        int State => (int)Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 3600;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override bool ShouldUpdatePosition() => State == Flying && !halted;

        public static Texture2D Art()
        {
            if (ModContent.RequestIfExists("IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/TentacleSpike/Spike", out Asset<Texture2D> art, AssetRequestMode.ImmediateLoad))
                return art.Value;
            Main.instance.LoadProjectile(ProjectileID.WoodenArrowFriendly);
            return TextureAssets.Projectile[ProjectileID.WoodenArrowFriendly].Value;
        }

        // ---- who can take a spike ----

        // The enemy a segment belongs to (a worm's segments share their head's life, and its spike limit).
        public static int Root(NPC npc) => npc.realLife >= 0 ? npc.realLife : npc.whoAmI;

        public static bool CanStick(NPC npc) => npc.active && npc.life > 0 && !npc.friendly && !npc.dontTakeDamage;

        // Spikes of every player in the enemy 'root'.
        public static int StuckIn(int root)
        {
            int type = ModContent.ProjectileType<TentacleSpikeProjectile>();
            int count = 0;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || p.type != type)
                    continue;
                int index = (int)p.ai[0];
                if (index >= 0 && index < Main.maxNPCs && Main.npc[index].active && Root(Main.npc[index]) == root)
                    count++;
            }
            return count;
        }

        public static bool Full(int root) => StuckIn(root) >= TentacleSpikeTuning.SpikesPerEnemy;

        // Where the tip goes in, a little inside the hitbox so it sits on the sprite, relative to the enemy's center.
        static Vector2 Lodge(NPC npc, Vector2 contact) => Vector2.Lerp(contact, npc.Center, TentacleSpikeTuning.SpikeSink) - npc.Center;

        // ---- owner only ----

        // While this player already has MaxSpikes out (in enemies, in tiles or flying), the oldest is pushed out to make room.
        static void MakeRoom(int owner)
        {
            int type = ModContent.ProjectileType<TentacleSpikeProjectile>();
            int limit = Math.Max(1, TentacleSpikeTuning.MaxSpikes);
            while (true)
            {
                int count = 0;
                Projectile oldest = null;
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (!p.active || p.type != type || p.owner != owner || (int)p.ai[0] == Evicted)
                        continue;
                    count++;
                    if (oldest == null || p.ai[2] < oldest.ai[2])
                        oldest = p;
                }
                if (count < limit || oldest == null)
                    return;
                oldest.ai[0] = Evicted;
                oldest.netUpdate = true;
            }
        }

        public static void Stick(IEntitySource source, int owner, NPC target, Vector2 contact, Vector2 tipDirection)
        {
            Vector2 offset = Lodge(target, contact);
            MakeRoom(owner);
            Projectile.NewProjectile(source, target.Center + offset, offset, ModContent.ProjectileType<TentacleSpikeProjectile>(),
                0, 0f, owner, target.whoAmI, tipDirection.ToRotation(), Main.GameUpdateCount);
        }

        // Off a full enemy: thrown back and up, to stick into the next enemy or tile it meets.
        public static void Bounce(IEntitySource source, int owner, Vector2 contact, Vector2 away, int fromRoot)
        {
            Vector2 velocity = away.RotatedByRandom(TentacleSpikeTuning.BounceSpread) * TentacleSpikeTuning.BounceSpeed
                - Vector2.UnitY * TentacleSpikeTuning.BounceUp;
            MakeRoom(owner);
            int index = Projectile.NewProjectile(source, contact, velocity, ModContent.ProjectileType<TentacleSpikeProjectile>(),
                0, 0f, owner, Flying, 0f, Main.GameUpdateCount);
            if (index >= 0 && index < Main.maxProjectiles && Main.projectile[index].ModProjectile is TentacleSpikeProjectile spike)
                spike.skipRoot = fromRoot;
        }

        // ---- AI ----

        public override void AI()
        {
            int state = State;
            if (state == Evicted)
            {
                Projectile.Kill();
                return;
            }
            int key = state >= 0 ? 0 : state;
            if (key != lastState)
            {
                lastState = key;
                age = 0;
                Enter(state);
            }

            if (state == Flying)
                Fly();
            else if (state == InTile)
                StayInTile();
            else
                StayInNpc(state);

            trail?.Tick();
            age++;
        }

        void Enter(int state)
        {
            if (state == Flying)
            {
                angle = Projectile.velocity.ToRotation();
                if (Main.dedServ)
                    return;
                trail = new SweepTrail(new TentacleSpikeTrailStyle(), Projectile.owner == Main.myPlayer);
                SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.6f, Pitch = -0.3f, PitchVariance = 0.2f }, Projectile.Center);
                Burst(Projectile.Center, Projectile.velocity * 0.4f, 8);
                return;
            }

            angle = Projectile.ai[1];
            Projectile.tileCollide = false;
            if (state >= 0 && state < Main.maxNPCs)
                Projectile.Center = Main.npc[state].Center + Projectile.velocity;
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(state == InTile
                ? SoundID.Dig with { Volume = 0.6f, Pitch = 0.2f, PitchVariance = 0.2f }
                : SoundID.NPCHit1 with { Volume = 0.5f, Pitch = 0.2f, PitchVariance = 0.2f, MaxInstances = 3 }, Projectile.Center);
            Burst(Projectile.Center, -angle.ToRotationVector2() * 2.5f, 10);
        }

        static void Burst(Vector2 position, Vector2 motion, int count)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = motion.RotatedByRandom(0.8) * Main.rand.NextFloat(0.4f, 1.4f) + Main.rand.NextVector2Circular(1f, 1f);
                Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool(3) ? DustID.CorruptGibs : DustID.Demonite, velocity, 60, default, Main.rand.NextFloat(0.8f, 1.3f));
                dust.noGravity = i % 3 != 0;
            }
        }

        void Fly()
        {
            if (age >= TentacleSpikeTuning.SpikeFlyTicks)
            {
                Projectile.Kill();
                return;
            }
            if (halted)
                return;

            Vector2 velocity = Projectile.velocity;
            velocity.Y = Math.Min(velocity.Y + TentacleSpikeTuning.SpikeGravity, TentacleSpikeTuning.SpikeMaxFall);
            Projectile.velocity = velocity;

            // Tumbles off the enemy and straightens into its flight path.
            float left = 1f - MathHelper.Clamp(age / Math.Max(1f, TentacleSpikeTuning.SpikeSpinTicks), 0f, 1f);
            angle = velocity.ToRotation() + left * left * MathHelper.TwoPi * 2f * (velocity.X >= 0f ? 1f : -1f);

            if (trail != null)
            {
                Vector2 along = velocity.SafeNormalize(Vector2.UnitX);
                Vector2 side = new Vector2(-along.Y, along.X) * (TentacleSpikeTuning.SpikeTrailWidthPx * 0.5f);
                trail.Add(Projectile.Center + side, Projectile.Center - side);
            }
            if (!Main.dedServ && Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.Demonite, velocity * 0.1f, 100, default, 0.9f).noGravity = true;

            if (Projectile.owner == Main.myPlayer)
                LookForEnemy();
        }

        void LookForEnemy()
        {
            Vector2 from = Projectile.Center;
            Vector2 to = from + Projectile.velocity;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!CanStick(npc) || Root(npc) == skipRoot)
                    continue;
                float point = 0f;
                if (!Collision.CheckAABBvLineCollision(npc.Hitbox.TopLeft(), npc.Hitbox.Size(), from, to, Projectile.width, ref point))
                    continue;
                if (Full(Root(npc)))
                    continue;
                Vector2 offset = Lodge(npc, Contact.EntryPoint(from, to, npc.Hitbox));
                Projectile.ai[1] = Projectile.velocity.ToRotation();
                Projectile.ai[0] = i;
                Projectile.velocity = offset;
                Projectile.Center = npc.Center + offset;
                Projectile.tileCollide = false; // now, or this tick's tile collision would clip the offset
                Projectile.netUpdate = true;
                return;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (State != Flying || halted)
                return false;
            Projectile.position += Projectile.velocity; // the part of the step that still fits
            Projectile.velocity = Vector2.Zero;
            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.ai[1] = oldVelocity.ToRotation();
                Projectile.ai[0] = InTile;
                Projectile.netUpdate = true;
            }
            else
            {
                angle = oldVelocity.ToRotation();
                halted = true;
            }
            return false;
        }

        void StayInTile()
        {
            Projectile.tileCollide = false;
            Projectile.velocity = Vector2.Zero;
            angle = Projectile.ai[1];
            if (age >= TentacleSpikeTuning.SpikeTileTicks)
            {
                Projectile.Kill();
                return;
            }
            // Remember the tile it went into, and fall away with it if it gets mined.
            if (age == 0)
            {
                tile = (Projectile.Center + angle.ToRotationVector2() * 5f).ToTileCoordinates();
                tileWatched = WorldGen.InWorld(tile.X, tile.Y) && Main.tile[tile.X, tile.Y].HasTile;
            }
            else if (tileWatched && !Main.tile[tile.X, tile.Y].HasTile)
                Projectile.Kill();
        }

        void StayInNpc(int index)
        {
            Projectile.tileCollide = false;
            if (index >= Main.maxNPCs || age >= TentacleSpikeTuning.SpikeStickTicks)
            {
                Projectile.Kill();
                return;
            }
            NPC npc = Main.npc[index];
            if (npcType < 0)
            {
                // The enemy has not reached this machine yet: wait for it a moment.
                if (npc.active)
                    npcType = npc.type;
                else if (++waited > 30)
                    Projectile.Kill();
                return;
            }
            if (!npc.active || npc.type != npcType)
            {
                Projectile.Kill(); // the enemy died (or its slot was taken by another)
                return;
            }
            angle = Projectile.ai[1];
            Projectile.Center = npc.Center + Projectile.velocity + new Vector2(0f, npc.gfxOffY);
            Vector2 spawnCenter = Projectile.Center + Vector2.Normalize(Projectile.velocity) * 8f;
            Vector2 offset = Main.rand.NextVector2Circular(7f, 7f);
            if (!Main.dedServ && Main.rand.NextBool(16))
                Dust.NewDustPerfect(spawnCenter + offset, DustID.Demonite, new Vector2(0f, Main.rand.NextFloat(0.3f, 1.2f)), 100, default, 1f);
        }

        public override void OnKill(int timeLeft)
        {
            DetachedTrails.Hand(trail);
            trail = null;
            Burst(Projectile.Center, -angle.ToRotationVector2() * 1.5f, 7);
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.35f, Pitch = 0.2f, PitchVariance = 0.2f, MaxInstances = 3 }, Projectile.Center);
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            trail?.Draw();

            Texture2D art = Art();
            bool stuck = State != Flying;
            int life = State == InTile ? TentacleSpikeTuning.SpikeTileTicks
                : stuck ? TentacleSpikeTuning.SpikeStickTicks : TentacleSpikeTuning.SpikeFlyTicks;
            float alpha = MathHelper.Clamp((life - age) / Math.Max(1f, TentacleSpikeTuning.SpikeFadeTicks), 0f, 1f);

            // Stuck: the first pixels of the tip are left out, as if they were inside, and it quivers for a moment.
            int bury = stuck ? Math.Clamp(TentacleSpikeTuning.SpikeBuryPx, 0, art.Height - 1) : 0;
            Rectangle source = new Rectangle(0, bury, art.Width, art.Height - bury);
            Vector2 origin = new Vector2(art.Width * 0.5f, stuck ? 0f : art.Height * 0.5f);
            float quiver = stuck
                ? MathHelper.ToRadians(TentacleSpikeTuning.SpikeQuiverDeg) * MathF.Sin(age * 1.1f) * MathF.Exp(-age / 9f)
                : 0f;

            Color color = Lighting.GetColor(Projectile.Center.ToTileCoordinates()) * alpha;
            Main.EntitySpriteDraw(art, (Projectile.Center - Main.screenPosition).Floor(), source, color,
                angle + MathHelper.PiOver2 + quiver, origin, TentacleSpikeTuning.SpikeScale, SpriteEffects.None, 0);
            return false;
        }
    }
}