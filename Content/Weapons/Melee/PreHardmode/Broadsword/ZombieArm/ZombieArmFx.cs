using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>The sounds and dust of the Zombie Arm's right click (vanilla sounds and dust only). Every machine calls these for the same event; all of it is audio and particles, nothing here is synced.</summary>
    public static class ZombieArmFx
    {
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
            int every = fatigue > 0.5f ? 4 : 8;
            if (ticks % every != 0)
                return;
            int type = Main.rand.NextFloat() < fatigue ? DustID.RedTorch : DustID.GreenTorch;
            Dust dust = Dust.NewDustPerfect(hand + Main.rand.NextVector2Circular(6f, 6f), type, Main.rand.NextVector2Circular(1f, 1f), 100, default, Main.rand.NextFloat(0.8f, 1.2f));
            dust.noGravity = true;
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
                Dust dust = Dust.NewDustPerfect(hand, tiredOut ? DustID.RedTorch : DustID.Smoke, Main.rand.NextVector2Circular(tiredOut ? 3.5f : 2f, tiredOut ? 3.5f : 2f), 110, default, Main.rand.NextFloat(0.9f, 1.4f));
                dust.noGravity = true;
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
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(10f, 10f), DustID.RedTorch, Main.rand.NextVector2Circular(1f, 1f), 120, default, 0.9f);
                dust.noGravity = true;
            }
        }

        // The hand shuts. A grab (movable or immovable) is louder and has a burst: green for a movable enemy, orange for an immovable one
        // (a placeholder cue until the hold and the lift exist).
        public static void Clamp(Vector2 point, bool grabbed, bool movable)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = grabbed ? -0.2f : 0.2f, Volume = grabbed ? 0.9f : 0.5f }, point);
            int count = grabbed ? 12 : 4;
            int type = movable ? DustID.GreenTorch : (grabbed ? DustID.Torch : DustID.Smoke);
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustPerfect(point, type, Main.rand.NextVector2Circular(3f, 3f), 100, default, Main.rand.NextFloat(0.9f, 1.4f));
                dust.noGravity = true;
            }
        }
    }
}