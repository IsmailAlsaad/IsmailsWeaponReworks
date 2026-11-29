using Microsoft.Xna.Framework;
using System.Threading;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>The sounds and dust of the Zombie Arm's right click (vanilla sounds and dust only). Every machine calls these for the same event; all of it is audio and particles, nothing here is synced.</summary>
    public static class ZombieArmFx
    {
        // The swing hits an enemy: one of Assets/Sounds/Slap/Slap1..Slap3 (Ismail's own files).
        public static void Slap(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/Slap/Slap", 1, 3) { Volume = ZombieArmTuning.SlapSoundVolume, PitchVariance = ZombieArmTuning.SlapPitchVariance, MaxInstances = ZombieArmTuning.SlapMaxInstances }, position);
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustPerfect(position, DustID.Blood, Main.rand.NextVector2Circular(2f,2f), 110, default, Main.rand.NextFloat(0.9f, 1.4f));
                dust.noGravity = true;
            }
        }

        // The arm is drawn back.
        public static void Windup(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f, Volume = 0.5f }, position);
        }

        // The arm jumps forward along 'direction'.
        public static void Lunge(Vector2 position, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.1f, Volume = 0.9f }, position);
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustPerfect(position + direction * (14f + 6f * i), DustID.Smoke, direction * Main.rand.NextFloat(1f, 3f), 120, default, Main.rand.NextFloat(0.8f, 1.2f));
                dust.noGravity = true;
            }
        }

        // While the hand holds an enemy (every machine, every tick): now and then a puff at the hand, green at first, red as the arm tires and faster.
        public static void Hold(Vector2 hand, float fatigue, int ticks)
        {
            if (Main.dedServ)
                return;
            //int every = fatigue > 0.5f ? 4 : 8;
            //if (ticks % every != 0)
            //    return;
            //int type = Main.rand.NextFloat() < fatigue ? DustID.RedTorch : DustID.GreenTorch;
            //Dust dust = Dust.NewDustPerfect(hand + Main.rand.NextVector2Circular(6f, 6f), type, Main.rand.NextVector2Circular(1f, 1f), 100, default, Main.rand.NextFloat(0.8f, 1.2f));
            //dust.noGravity = true;
        }

        // The hand lets go of the enemy. Tired out: a red burst and a low groan; a clean release: a small puff.
        public static void Release(Vector2 hand, bool tiredOut)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Pitch = tiredOut ? -0.5f : -0.1f, Volume = tiredOut ? 0.7f : 0.4f }, hand);
            int count = tiredOut ? 14 : 5;
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustPerfect(hand, DustID.Smoke, Main.rand.NextVector2Circular(tiredOut ? 3.5f : 2f, tiredOut ? 3.5f : 2f), 110, default, Main.rand.NextFloat(0.9f, 1.4f));
                dust.noGravity = true;
            }
        }

        // The hand flings the enemy away along 'direction': a spray of blood and green sparks along the flight and a whoosh.
        public static void Throw(Vector2 where, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 1f, Pitch = 0.6f }, where);
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.7f, Pitch = -0.1f }, where);
            for (int i = 0; i < 18; i++)
            {
                Vector2 velocity = direction.RotatedByRandom(0.5f) * Main.rand.NextFloat(3f, 10f);
                Dust dust = Dust.NewDustPerfect(where + Main.rand.NextVector2Circular(8f, 8f), DustID.Blood, velocity, 0, default, Main.rand.NextFloat(1.1f, 1.7f));
                dust.noGravity = Main.rand.NextBool(2);
            }
            for (int i = 0; i < 4; i++)
            {
                Dust smoke = Dust.NewDustPerfect(where, DustID.Smoke, Main.rand.NextVector2Circular(2.5f, 2.5f), 150, default, 1.3f);
                smoke.noGravity = true;
            }
        }

        // A thrown enemy hits a tile or another enemy (every machine, from Common/ThrownNPC): a burst away from what it hit and a thud, stronger with speed.
        public static void ThrowImpact(Vector2 point, Vector2 normal, float speed, float referenceSpeed)
        {
            if (Main.dedServ)
                return;
            float strength = MathHelper.Clamp(speed / System.Math.Max(1f, referenceSpeed), 0.3f, 1f);
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = strength, Pitch = -0.4f }, point);
            //SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f * strength, Pitch = -0.1f }, point);
            int count = 6 + (int)(10f * strength);
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = normal * Main.rand.NextFloat(1f, 6f * strength + 1f) + Main.rand.NextVector2Circular(2f, 2f);
                Dust dust = Dust.NewDustPerfect(point, DustID.Blood, velocity, 0, default, Main.rand.NextFloat(1f, 1.6f));
                dust.noGravity = Main.rand.NextBool(3);
            }
        }

        // A right click while the arm is tired (only the owner sees and hears it).
        public static void Tired(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.8f, Volume = 0.4f }, position);
            for (int i = 0; i < 3; i++)
            {
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(10f, 10f), DustID.Blood, Main.rand.NextVector2Circular(1f, 1f), 120, default, 0.9f);
                dust.noGravity = true;
            }
        }

        // The hand shuts. A grab (movable or immovable) is louder and has a burst: green for a movable enemy, orange for an immovable one
        // (a placeholder cue until the hold and the lift exist).
        public static void Clamp(Vector2 point, bool grabbed, bool movable)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Pitch = grabbed ? -0.2f : 0.2f, Volume = grabbed ? 0.9f : 0.5f }, point);
            int count = grabbed ? 12 : 4;
            int type = grabbed ? DustID.Blood : DustID.Smoke;
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustPerfect(point, type, Main.rand.NextVector2Circular(3f, 3f), 100, default, Main.rand.NextFloat(0.9f, 1.4f));
                dust.noGravity = true;
            }
        }
    }
}