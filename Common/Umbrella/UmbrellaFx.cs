using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Common.Umbrella
{
    /// <summary>The umbrellas' dust, sparks and sounds. Client only, never synced.</summary>
    public static class UmbrellaFx
    {


        public static void Windup(Vector2 center)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f, Volume = 0.6f }, center);
        }

        // The canopy pops: a ring of air along the rim, thrown forward.
        public static void Pop(UmbrellaTuning tune, Vector2 center, Vector2 direction, float halfWidth)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item32 with { Pitch = 0.2f }, center);
            Vector2 side = direction.RotatedBy(MathHelper.PiOver2);
            for (int i = 0; i < tune.OpenDustCount; i++)
            {
                float across = MathHelper.Lerp(-1f, 1f, i / (float)System.Math.Max(1, tune.OpenDustCount - 1));
                Vector2 offset = Vector2.Normalize(direction) * Main.rand.NextFloat(0f,16f);
                Dust dust = Dust.NewDustPerfect(center + side * across * halfWidth + offset, tune.OpenDust,
                    direction * Main.rand.NextFloat(1.5f, 8f) + side * across * 2.5f, 100, default, 1.2f);
                dust.noGravity = true;
            }
        }

        public static void Fold(UmbrellaTuning tune, Vector2 center)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Pitch = 0.4f, Volume = 0.7f }, center);
            for (int i = 0; i < 5; i++)
            {
                Dust dust = Dust.NewDustPerfect(center, tune.OpenDust, Main.rand.NextVector2Circular(2f, 2f), 120);
                dust.noGravity = true;
            }
        }

        // Wind streaming past the rim while it holds a fall.
        public static void Glide(UmbrellaTuning tune, Vector2 center, Vector2 direction, float halfWidth)
        {
            if (Main.dedServ || !Main.rand.NextBool(4))
                return;
            Vector2 side = direction.RotatedBy(MathHelper.PiOver2) * (Main.rand.NextBool() ? 1f : -1f);
            float offset = Main.rand.NextFloat(0f, 0.8f);
            Dust dust = Dust.NewDustPerfect(center + side * halfWidth * offset, tune.OpenDust, new Vector2(0f, -Main.rand.NextFloat(1f, 2.5f)), 150, default, 0.8f);
            dust.noGravity = true;
        }

        public static void Deflect(UmbrellaTuning tune, Vector2 contact, Vector2 holder)
        {
            if (Main.dedServ)
                return;
            //SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = 0.35f }, contact);
            SoundEngine.PlaySound(SoundID.Item56 with { Volume = 0.5f }, contact);
            MetalSparks.Burst(contact, holder, tune.SparkColor);
            CameraShake.Punch(contact, tune.DeflectShake, 12, "UmbrellaDeflect");
        }

        public static void Break(UmbrellaTuning tune, Vector2 center, Vector2 holder, Func<Vector2> headPoint)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(tune.TearSound, center);
            MetalSparks.Burst(center, holder, tune.SparkColor);
            CameraShake.Punch(center, tune.BreakShake, 16, "UmbrellaBreak");
            for (int i = 0; i < tune.BreakDustCount; i++)
            {
                Dust dust = Dust.NewDustPerfect(headPoint(), tune.OpenDust, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.5f);
                dust.noGravity = true;
            }
        }

        public static void Smoulder(UmbrellaTuning tune, float gravDir, Func<Vector2> headPoint)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < tune.SmokePerPuff; i++)
            {
                Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(0.8f, 2f) * gravDir);
                Dust dust = Dust.NewDustPerfect(headPoint(), tune.OpenDust, velocity, 120, default, Main.rand.NextFloat(1f, 1.5f));
                dust.noGravity = true;
            }
        }

        public static void Repair(UmbrellaTuning tune, Vector2 center, Func<Vector2> headPoint)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item32 with { Pitch = 0.6f }, center);
            //SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.6f }, center);
            //for (int i = 0; i < 12; i++)
            //{
            //    Vector2 around = (MathHelper.TwoPi * i / 12f).ToRotationVector2();
            //    Dust dust = Dust.NewDustPerfect(headPoint(), tune.OpenDust, -around, 100, default, 1.1f);
            //    dust.noGravity = true;
            //}
        }

        public static void TombThud(Vector2 bottom, float speed)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Dig with { Pitch = -0.4f }, bottom);
            for (int i = 0; i < 8; i++)
                Dust.NewDustPerfect(bottom, DustID.Stone, new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), -Main.rand.NextFloat(0.5f, 2f)));
            CameraShake.Punch(bottom, MathHelper.Clamp(speed * 0.4f, 1f, 4f), 10, "UmbrellaTomb");
        }

        public static void TombShatter(Vector2 center)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Dig, center);
            SoundEngine.PlaySound(SoundID.NPCDeath6 with { Volume = 0.35f, Pitch = 0.3f }, center);
            for (int i = 0; i < 22; i++)
                Dust.NewDustPerfect(center + Main.rand.NextVector2Circular(12f, 12f), DustID.Stone, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.2f);
            for (int i = 0; i < 8; i++)
            {
                Dust smoke = Dust.NewDustPerfect(center, DustID.Smoke, Main.rand.NextVector2Circular(1.5f, 1.5f), 120, default, 1.6f);
                smoke.noGravity = true;
            }
        }
    }
}