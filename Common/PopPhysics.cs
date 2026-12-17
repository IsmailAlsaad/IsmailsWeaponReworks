using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The numbers one popped pickup (a candy, a bone) moves with. Every weapon builds its OWN from its own tuning class (CandyCaneSwordTuning.Pop,
    /// BoneSwordTuning.Pop), so nothing is shared by reference and each weapon's feel is still tuned in one place; PopPhysics only runs them.
    /// </summary>
    public struct PopTune
    {
        public float Gravity;          // added to the fall speed per tick
        public float MaxFallSpeed;
        public float AirDrag;          // horizontal speed kept per tick in the air
        public float GroundFriction;   // horizontal speed kept per tick on the ground
        public float GroundSpinKeep;   // spin kept per tick on the ground
        public float BounceKeep;       // speed kept after a bounce off a block
        public float SettleSpeed;      // a bounce slower than this stops
        public float MagnetAccel;
        public float MagnetDamp;
        public float MagnetMaxSpeed;
    }

    /// <summary>
    /// The movement of a small popped pickup, extracted from the Candy Cane Sword's CandyProjectile when the Bone Sword's bones needed the same:
    /// the pop out of an enemy, a seeded start rotation and spin, gravity and drag in the air, friction on the ground, the bounce, the magnet drift and
    /// the grow-in size. Pure movement, no rules: who may pick it up and what it does stay in each weapon (candy: the server decides, bone: the owner).
    /// Every machine runs the same movement from the same spawn data; the owner's netUpdate (sent after a bounce) corrects the position.
    /// </summary>
    public static class PopPhysics
    {
        // A number from 0 to 1 that is the same on every machine for this projectile (the start rotation and the spin are drawn from it).
        public static float Seed(Projectile projectile)
        {
            return ((projectile.identity * 7919 + projectile.owner * 104729) & 1023) / 1023f;
        }

        // The launch velocity of a pop: up at speedMin to speedMax, sideways at random both ways up to sideSpeed.
        public static Vector2 PopVelocity(float sideSpeed, float speedMin, float speedMax)
        {
            return new Vector2(Main.rand.NextFloat(-sideSpeed, sideSpeed), -Main.rand.NextFloat(speedMin, speedMax));
        }

        // Sets the start rotation from the seed and returns the spin (radians per tick, direction from the seed).
        public static float Start(Projectile projectile, float spinMin, float spinMax)
        {
            float seed = Seed(projectile);
            projectile.rotation = seed * MathHelper.TwoPi;
            float fraction = (seed * 7.3f) % 1f;
            return MathHelper.Lerp(spinMin, spinMax, fraction) * (seed < 0.5f ? -1f : 1f);
        }

        // The size factor of a fresh pickup: half size at its first tick, full size after popInTicks.
        public static float PopInScale(int age, int popInTicks)
        {
            float grow = Math.Min(1f, (age + 1) / (float)Math.Max(1, popInTicks));
            return 0.5f + 0.5f * grow;
        }

        // The magnet: the pickup accelerates toward 'target' (damped and capped). Call it instead of falling: Step with magnet = true.
        public static void Magnet(Projectile projectile, Vector2 target, PopTune tune)
        {
            Vector2 to = target - projectile.Center;
            float distance = to.Length();
            if (distance > 1f)
                projectile.velocity += to / distance * tune.MagnetAccel;
            projectile.velocity *= tune.MagnetDamp;
            if (projectile.velocity.Length() > tune.MagnetMaxSpeed)
                projectile.velocity = Vector2.Normalize(projectile.velocity) * tune.MagnetMaxSpeed;
        }

        // One tick of the rest: gravity and drag (not while the magnet pulls), ground friction, the spin turning the sprite.
        public static void Step(Projectile projectile, ref float spin, bool magnet, PopTune tune)
        {
            if (!magnet)
            {
                projectile.velocity.Y = Math.Min(projectile.velocity.Y + tune.Gravity, tune.MaxFallSpeed);
                projectile.velocity.X *= tune.AirDrag;
            }

            bool onGround = Collision.SolidCollision(projectile.position + new Vector2(0f, projectile.height), projectile.width, 2);
            if (onGround && !magnet)
            {
                projectile.velocity.X *= tune.GroundFriction;
                if (Math.Abs(projectile.velocity.X) < 0.05f)
                    projectile.velocity.X = 0f;
                spin *= tune.GroundSpinKeep;
            }
            projectile.rotation += spin;
        }

        // From OnTileCollide: bounce off the block. True when it really bounced (not settled), so the owner can netUpdate.
        public static bool Bounce(Projectile projectile, Vector2 oldVelocity, PopTune tune)
        {
            bool bounced = false;
            if (projectile.velocity.X != oldVelocity.X)
                projectile.velocity.X = -oldVelocity.X * tune.BounceKeep;
            if (projectile.velocity.Y != oldVelocity.Y)
            {
                projectile.velocity.Y = -oldVelocity.Y * tune.BounceKeep;
                if (Math.Abs(projectile.velocity.Y) < tune.SettleSpeed)
                    projectile.velocity.Y = 0f;
                else
                    bounced = true;
            }
            return bounced;
        }
    }
}