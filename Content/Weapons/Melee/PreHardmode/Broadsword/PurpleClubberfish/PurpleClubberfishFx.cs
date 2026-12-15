using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>Vanilla dust and sounds of the Purple Clubberfish. Every machine calls these for itself; nothing here is synced.</summary>
    public static class PurpleClubberfishFx
    {
        public static void PlayGrow(Vector2 position)
        {
            //SoundEngine.PlaySound(SoundID.Splash with { Volume = 0.3f, Pitch = 0.1f, PitchVariance = 0.2f }, position);
        }

        public static void PlaySlam(Vector2 position)
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.7f, PitchVariance = 0.1f }, position);
            SoundEngine.PlaySound(SoundID.Item152 with { Volume = 0.6f, Pitch = -0.6f }, position);
        }

        // Purple dust flung off the head while it moves fast.
        public static void Fling(Vector2 position, Vector2 motion)
        {
            if (Main.dedServ || !Main.rand.NextBool(2))
                return;
            Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool(3) ? DustID.PurpleTorch : DustID.Demonite, motion * 0.12f + Main.rand.NextVector2Circular(1.5f, 1.5f), 80, default, Main.rand.NextFloat(0.9f, 1.5f));
            dust.noGravity = Main.rand.NextBool();
        }

        // An enemy was hit: a smaller shake and a dull thump.
        public static void Hit(Vector2 contact, Vector2 away, bool playSound)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 14; i++)
            {
                Vector2 velocity = away.RotatedByRandom(1f) * Main.rand.NextFloat(2f, 7f);
                Dust dust = Dust.NewDustPerfect(contact, Main.rand.NextBool(3) ? DustID.PurpleTorch : DustID.Demonite, velocity, 60, default, Main.rand.NextFloat(1f, 1.7f));
                dust.noGravity = i % 3 != 0;
            }
            if (playSound)
                SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = PurpleClubberfishTuning.HitSoundVolume, Pitch = -0.6f, PitchVariance = 0.15f, MaxInstances = 3 }, contact);
            CameraShake.Punch(contact, PurpleClubberfishTuning.EnemyHitShake, 10);
        }

        // The head hit a tile at 'point'; 'normal' points out of the surface into the open air. A strong shake, a heavy thud,
        // dust and smoke thrown along the surface.
        public static void TileImpact(Vector2 point, Vector2 normal, int tileX, int tileY)
        {
            if (Main.dedServ)
                return;
            Vector2 tangent = new Vector2(-normal.Y, normal.X);

            if (!TileSound.PlayHit(tileX, tileY))
                SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.8f, Pitch = -0.4f }, point);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = PurpleClubberfishTuning.ThudVolume, Pitch = -0.75f, PitchVariance = 0.1f }, point);
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = PurpleClubberfishTuning.HitSoundVolume, Pitch = -0.6f, PitchVariance = 0.15f, MaxInstances = 3 }, point);

            // The dust of the tiles along the surface (grass dust off grass, stone dust off stone, ...); dirt dust if the game will not say.
            int[] types = new int[5];
            int known = 0;
            for (int k = -2; k <= 2; k++)
            {
                Vector2 along = point + tangent * (16f * k);
                for (int step = 0; step < 4; step++)
                {
                    Vector2 inside = along - normal * (step * 8f);
                    int x = (int)(inside.X / 16f);
                    int y = (int)(inside.Y / 16f);
                    if (!TileDust.IsSolid(x, y))
                        continue;
                    if (TileDust.TypeOf(x, y, out int type))
                        types[known++] = type;
                    break;
                }
            }
            int count = System.Math.Max(0, PurpleClubberfishTuning.TileDustCount);
            for (int i = 0; i < count; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                Vector2 velocity = tangent * side * Main.rand.NextFloat(1.5f, 7f) + normal * Main.rand.NextFloat(0.5f, 3.5f);
                Vector2 spot = point + normal * 2f + tangent * side * Main.rand.NextFloat(0f, 10f);
                int dustType = known > 0 ? types[Main.rand.Next(known)] : DustID.Dirt;
                Dust dust = Dust.NewDustPerfect(spot, dustType, velocity, 0, default, Main.rand.NextFloat(1.1f, 1.3f));
                dust.noGravity = false;
            }
            for (int i = 0; i < 6; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                Vector2 velocity = tangent * side * Main.rand.NextFloat(0.5f, 3f) + normal * Main.rand.NextFloat(0.2f, 1.5f);
                Dust smoke = Dust.NewDustPerfect(point + normal * 3f, DustID.Smoke, velocity, 120, new Color(120, 90, 150), Main.rand.NextFloat(1.2f, 2f));
                smoke.noGravity = true;
            }
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = (tangent * (i % 2 == 0 ? 1f : -1f) * 0.8f + normal).RotatedByRandom(0.5) * Main.rand.NextFloat(2f, 6f);
                Dust glow = Dust.NewDustPerfect(point + normal * 2f, DustID.PurpleTorch, velocity, 80, default, Main.rand.NextFloat(1f, 1.6f));
                glow.noGravity = true;
            }
            CameraShake.Punch(point, PurpleClubberfishTuning.TileShake, PurpleClubberfishTuning.TileShakeFrames);
        }
    }
}