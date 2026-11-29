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