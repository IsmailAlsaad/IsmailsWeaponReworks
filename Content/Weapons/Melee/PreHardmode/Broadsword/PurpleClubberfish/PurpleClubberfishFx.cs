using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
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
                Vector2 velocity = tangent * side * Main.rand.NextFloat(1.5f, 0f) + normal * Main.rand.NextFloat(0.5f, 5f);

                //Vector2 velocity = normal * Main.rand.NextFloat(0f, 5f);
                Vector2 spot = point + normal * 2f + tangent * side * Main.rand.NextFloat(0f, 40f);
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

        // The burp: cursed flame puffs out of the mouth along 'direction'.
        public static void Burp(Vector2 mouth, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item85 with { Volume = 0.8f, Pitch = -0.5f, PitchVariance = 0.1f }, mouth);
            SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.5f, Pitch = -0.4f, PitchVariance = 0.1f }, mouth);
            for (int i = 0; i < 16; i++)
            {
                Vector2 velocity = direction.RotatedByRandom(0.6) * Main.rand.NextFloat(1.5f, 6f);
                Dust dust = Dust.NewDustPerfect(mouth, DustID.CursedTorch, velocity, 80, default, Main.rand.NextFloat(1.1f, 1.8f));
                dust.noGravity = true;
            }
            for (int i = 0; i < 5; i++)
            {
                Dust smoke = Dust.NewDustPerfect(mouth, DustID.Smoke, direction.RotatedByRandom(0.8) * Main.rand.NextFloat(0.5f, 2.5f), 120, new Color(110, 140, 60), Main.rand.NextFloat(1.1f, 1.8f));
                smoke.noGravity = true;
            }
        }

        // The bubble pops (every machine): a ring of cursed flame and a pop.
        public static void Pop(Vector2 center)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item54 with { Volume = 0.9f, Pitch = -0.3f, PitchVariance = 0.1f }, center);
            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.6f, Pitch = -0.2f }, center);
            for (int i = 0; i < 26; i++)
            {
                Vector2 velocity = (MathHelper.TwoPi * i / 26f).ToRotationVector2() * Main.rand.NextFloat(2f, 7f);
                Dust dust = Dust.NewDustPerfect(center, DustID.CursedTorch, velocity, 60, default, Main.rand.NextFloat(1.3f, 2.2f));
                dust.noGravity = true;
            }
            for (int i = 0; i < PurpleClubberfishTuning.PopCloudCount; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(1f, 1f) * Main.rand.NextFloat() * PurpleClubberfishTuning.PopCloudSpeed + new Vector2(0f, -PurpleClubberfishTuning.PopCloudUpward);
                float radius = PurpleClubberfishTuning.PopCloudSpawnRadius;
                Vector2 spot = center + new Vector2(-8f, -8f) + Main.rand.NextVector2Circular(radius, radius);
                float scale = Main.rand.NextFloat(PurpleClubberfishTuning.PopCloudScaleMin, PurpleClubberfishTuning.PopCloudScaleMax);
                Gore gore = Gore.NewGorePerfect(new EntitySource_Misc("PurpleClubberfishPop"), spot, velocity, CloudGoreType(), scale);
                gore.alpha = PurpleClubberfishTuning.PopCloudStartAlpha;
                gore.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            }
        }

        // One of the three vanilla chimney smoke looks (see PurpleClubberfishCloudGore).
        static int CloudGoreType()
        {
            switch (Main.rand.Next(3))
            {
                case 0: return Terraria.ModLoader.ModContent.GoreType<PurpleClubberfishCloudGore1>();
                case 1: return Terraria.ModLoader.ModContent.GoreType<PurpleClubberfishCloudGore2>();
                default: return Terraria.ModLoader.ModContent.GoreType<PurpleClubberfishCloudGore3>();
            }
        }

        // The cloud: called every tick for the blast's life. 'life' runs 0 (just popped) to 1 (gone); it thins out as it ages.
        public static void CloudTick(Vector2 center, float radius, float life)
        {
            if (Main.dedServ)
                return;
            int count = life < 0.5f ? 3 : 1;
            for (int i = 0; i < count; i++)
            {
                if (Main.rand.NextFloat() < life)
                    continue;
                Vector2 spot = center + Main.rand.NextVector2Circular(radius * 0.8f, radius * 0.8f);
                Dust dust = Dust.NewDustPerfect(spot, DustID.CursedTorch, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(-1.2f, -0.2f)), 70, default, Main.rand.NextFloat(1.3f, 2.2f));
                dust.noGravity = true;
            }
            if (Main.rand.NextBool(3))
            {
                Vector2 spot = center + Main.rand.NextVector2Circular(radius * 0.7f, radius * 0.7f);
                Dust smoke = Dust.NewDustPerfect(spot, DustID.Smoke, new Vector2(0f, -0.5f), 130, new Color(110, 150, 60), Main.rand.NextFloat(1.4f, 2.2f));
                smoke.noGravity = true;
            }
        }
    }
}