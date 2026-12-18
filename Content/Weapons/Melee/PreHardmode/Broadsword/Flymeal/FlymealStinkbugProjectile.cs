using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// One stinkbug of a Flymeal swarm. It hovers over the head of the stinky enemy it belongs to (the same wander the Bee Keeper's bees fly over the
    /// player's head, BeeKeeperBeeProjectile), now and then jabs that enemy for a fraction of the swing's damage, and flies off and fades when
    /// Stinky ends or the enemy goes away. It deals no damage by touching and nothing can hurt it: it is a projectile only so tModLoader syncs it.
    /// Art: the vanilla Stinkbug critter's sheet (Images/NPC_669), 8 vertical frames of 26x20, the flying state is the bottom 4 frames.
    /// MULTIPLAYER: the owner's client (the player who applied the debuff) spawns the bug (FlymealPlayer.TickStinky) and decides when it leaves
    /// and does the real stings; nothing else is sent. Synced through ai: ai[0] = the target NPC's index, ai[1] = 0 hovering / 1 leaving (the owner
    /// sets it once and netUpdates), ai[2] = the bug's seed. Every machine runs the same hover from the seed and the enemy's own position, and the
    /// same sting schedule from the seed and the bug's own clock (every machine plays the jab at about the same moment; only the owner's client
    /// strikes, NPC.SimpleStrikeNPC syncs itself). A machine that sees the enemy gone leaves on its own without waiting for the owner.
    /// </summary>
    public class FlymealStinkbugProjectile : ModProjectile
    {
        // The vanilla Stinkbug sheet (the critter's NPC texture) is the sprite.
        public override string Texture => "Terraria/Images/NPC_" + FlymealTuning.StinkbugNpcId;

        bool IsOwner => Projectile.owner == Main.myPlayer;
        int TargetIndex => (int)Projectile.ai[0];
        float Seed => Projectile.ai[2];
        bool LeavingSynced => Projectile.ai[1] >= 1f;

        // Per-machine state: counters and visuals, never synced.
        int ticks;
        int leaveTicks;
        bool leavingLocal;
        int stingClock;
        int stingIndex;
        int nextSting;
        int targetType;      // owner only: the type of the target when the bug was spawned (a reused NPC slot is not the same enemy)
        float jab;           // 1 right after a sting, fades to 0
        Vector2 jabDirection = Vector2.UnitY;
        bool facingRight = true;
        float leaveSide;

        public override void SetDefaults()
        {
            Projectile.width = FlymealTuning.BugSize;
            Projectile.height = FlymealTuning.BugSize;
            Projectile.aiStyle = -1;
            Projectile.friendly = false; // it never damages by touching: the owner's client stings by hand (SimpleStrikeNPC)
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 36000; // ended by the AI, never by this countdown
            Projectile.netImportant = true;
        }

        // ---- AI ----

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || (IsOwner && owner.dead))
            {
                Projectile.Kill();
                return;
            }

            NPC npc = TargetNpc();
            if (ticks == 0)
            {
                nextSting = StingInterval(0);
                leaveSide = Frac(Seed * 0.37f) < 0.5f ? -1f : 1f;
                if (IsOwner && npc != null)
                    targetType = npc.type;
                FlymealFx.BugSpawn(Projectile.Center);
            }

            // Stinky ended (the owner's list lost the enemy) or the enemy is gone: leave. The owner syncs it once; every machine that sees the
            // enemy gone leaves by itself.
            bool leaving = LeavingSynced || leavingLocal;
            if (!leaving && (npc == null || (IsOwner && !owner.GetModPlayer<FlymealPlayer>().IsStinky(TargetIndex, targetType))))
            {
                leavingLocal = true;
                leaving = true;
            }
            if (IsOwner && leavingLocal && !LeavingSynced)
            {
                Projectile.ai[1] = 1f;
                Projectile.netUpdate = true;
            }

            if (leaving)
            {
                if (leaveTicks == 0)
                    FlymealFx.BugLeave(Projectile.Center);
                leaveTicks++;
                if (leaveTicks >= FlymealTuning.BugLeaveTicks && (IsOwner || leaveTicks >= FlymealTuning.BugLeaveTicks * 3))
                {
                    Projectile.Kill();
                    return;
                }
                FlyOff();
            }
            else
            {
                Hover(npc);
                TickSting(npc);
                if (Main.rand.NextBool(Math.Max(1, FlymealTuning.BugFumeOneIn)))
                    FlymealFx.BugFume(Projectile.Center);
            }

            jab = Math.Max(0f, jab - 1f / Math.Max(1, FlymealTuning.StingJabTicks));
            if (Math.Abs(Projectile.velocity.X) > 0.3f)
                facingRight = Projectile.velocity.X > 0f;
            ticks++;
        }

        static float Frac(float value)
        {
            return value - (float)Math.Floor(value);
        }

        static uint Hash(uint x)
        {
            unchecked
            {
                x ^= x >> 16;
                x *= 0x7feb352dU;
                x ^= x >> 15;
                x *= 0x846ca68bU;
                x ^= x >> 16;
            }
            return x;
        }

        // A number 0..1 that every machine computes the same from the bug's seed and the sting's number.
        float Roll(int n)
        {
            uint value;
            unchecked
            {
                value = Hash((uint)(Seed * 997f) * 31u + (uint)n * 0x9E3779B9u);
            }
            return (value & 0xFFFFFF) / (float)0x1000000;
        }

        // Ticks until sting number n: a random StingMinTicks..StingMaxTicks, the same on every machine.
        int StingInterval(int n)
        {
            int min = Math.Max(1, FlymealTuning.StingMinTicks);
            int max = Math.Max(min, FlymealTuning.StingMaxTicks);
            return min + (int)(Roll(n) * (max - min + 1));
        }

        // The enemy this bug belongs to, or null when it is gone (dead, despawned, or the slot now holds another enemy: the owner knows the type).
        NPC TargetNpc()
        {
            int index = TargetIndex;
            if (index < 0 || index >= Main.maxNPCs)
                return null;
            NPC npc = Main.npc[index];
            if (!npc.active || npc.life <= 0)
                return null;
            if (IsOwner && targetType != 0 && npc.type != targetType)
                return null;
            return npc;
        }

        // Where the bug wants to be: a slow wander (two sines with its own speeds and phases, from its seed) above the enemy's head.
        void Hover(NPC npc)
        {
            float radiusX = MathHelper.Clamp(npc.width * FlymealTuning.BugRadiusScale, FlymealTuning.BugRadiusMinX, FlymealTuning.BugRadiusMaxX);
            float t = ticks * FlymealTuning.BugFlutterSpeed;
            float x = (float)Math.Sin(t * (1f + 0.37f * Frac(Seed * 0.61f)) + Seed * 1.7f) * radiusX;
            float y = (float)Math.Sin(t * (1.4f + 0.5f * Frac(Seed * 0.83f)) + Seed * 2.9f) * FlymealTuning.BugRadiusY;
            Vector2 target = npc.Top + new Vector2(x, -FlymealTuning.BugHoverHeight + y);

            if (Vector2.DistanceSquared(Projectile.Center, target) > FlymealTuning.BugSnapDistance * FlymealTuning.BugSnapDistance)
            {
                Projectile.Center = target; // left far behind (the enemy teleported): rejoin it
                Projectile.velocity = Vector2.Zero;
                return;
            }

            Projectile.Center += npc.velocity * FlymealTuning.BugFollow; // ride along with the enemy's own motion
            Vector2 velocity = Projectile.velocity;
            velocity += (target - Projectile.Center) * FlymealTuning.BugSpring;
            velocity *= FlymealTuning.BugDamping;
            velocity += Main.rand.NextVector2Circular(FlymealTuning.BugBuzzJitter, FlymealTuning.BugBuzzJitter);
            float speed = velocity.Length();
            if (speed > FlymealTuning.BugMaxSpeed)
                velocity *= FlymealTuning.BugMaxSpeed / speed;
            Projectile.velocity = velocity;
        }

        // Leaving: drifts up and to its own side while it shrinks and fades (PreDraw).
        void FlyOff()
        {
            Vector2 velocity = Projectile.velocity;
            velocity += new Vector2(leaveSide * FlymealTuning.BugLeaveDrift, -FlymealTuning.BugLeaveRise);
            velocity *= 0.97f;
            velocity += Main.rand.NextVector2Circular(FlymealTuning.BugBuzzJitter, FlymealTuning.BugBuzzJitter);
            float max = FlymealTuning.BugMaxSpeed * 1.5f;
            float speed = velocity.Length();
            if (speed > max)
                velocity *= max / speed;
            Projectile.velocity = velocity;
        }

        // ---- the sting ----

        // Every machine runs the same schedule (from the seed and its own clock) and plays the jab; the owner's client does the real strike.
        void TickSting(NPC npc)
        {
            stingClock++;
            if (stingClock < nextSting)
                return;
            stingClock = 0;
            stingIndex++;
            nextSting = StingInterval(stingIndex);

            jab = 1f;
            jabDirection = (npc.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
            FlymealFx.Sting(Projectile.Center + jabDirection * FlymealTuning.StingJab);
            if (IsOwner)
                Sting(npc);
        }

        // Owner's client only. The strike syncs itself (SimpleStrikeNPC strikes here and sends the hit to the server, which tells everyone else).
        // A sting never hurts a town NPC, a critter or anything that cannot be damaged.
        void Sting(NPC npc)
        {
            if (!npc.active || npc.life <= 0 || npc.friendly || npc.townNPC || npc.dontTakeDamage || npc.immortal)
                return;
            int damage = Main.player[Projectile.owner].GetModPlayer<FlymealPlayer>().StingDamage(TargetIndex, targetType);
            if (damage <= 0)
                return;
            int direction = npc.Center.X >= Main.player[Projectile.owner].Center.X ? 1 : -1;
            npc.SimpleStrikeNPC(damage, direction, false, 0f, DamageClass.Melee); // no knockback
        }

        // ---- drawing ----

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int frames = Math.Max(1, FlymealTuning.BugFrames);
            int frameHeight = texture.Height / frames;
            int first = (int)MathHelper.Clamp(FlymealTuning.BugFlyFrameStart, 0, frames - 1);
            int flying = frames - first; // the flying state is the bottom frames of the sheet
            int frame = first + (ticks / Math.Max(1, FlymealTuning.BugFlapTicks) + (int)Seed) % flying; // each bug flaps out of step with the others
            Rectangle source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = source.Size() * 0.5f;

            SpriteEffects effects = facingRight == FlymealTuning.BugSpriteFacesRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float rotation = MathHelper.Clamp(Projectile.velocity.X * 0.04f, -0.4f, 0.4f);

            bool leaving = LeavingSynced || leavingLocal;
            float pop = MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp((ticks + 1f) / Math.Max(1, FlymealTuning.BugPopTicks), 0f, 1f));
            float leave = leaving ? 1f - MathHelper.Clamp(leaveTicks / (float)Math.Max(1, FlymealTuning.BugLeaveTicks), 0f, 1f) : 1f;
            float scale = FlymealTuning.BugScale * pop * (0.5f + 0.5f * leave);

            Color color = Color.Lerp(lightColor, Color.White, 0.3f) * leave;
            Vector2 position = Projectile.Center + jabDirection * (jab * FlymealTuning.StingJab) - Main.screenPosition;
            Main.EntitySpriteDraw(texture, position, source, color, rotation, origin, scale, effects, 0);

            if (FlymealTuning.ShowBugDebug)
            {
                Rectangle box = Projectile.Hitbox;
                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)(box.X - Main.screenPosition.X), (int)(box.Y - Main.screenPosition.Y), box.Width, box.Height), Color.Magenta * 0.5f);
            }
            return false;
        }
    }
}