using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>Sounds and particles of the Mandible Blade. Local only, every machine plays its own.</summary>
    public static class MandibleBladeFx
    {
        public static void Creak(Vector2 at, float charge)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.35f + 0.3f * charge, Pitch = -0.4f + 1f * charge, MaxInstances = 3 }, at);
        }

        public static void Sand(Vector2 tip)
        {
            if (Main.dedServ)
                return;
            Dust dust = Dust.NewDustPerfect(tip + Main.rand.NextVector2Circular(3f, 3f), DustID.Sand,
                new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(0.2f, 1f)));
            dust.scale = Main.rand.NextFloat(0.7f, 1.1f);
        }

        public static void Loaded(Vector2 hinge, Vector2 topTip, Vector2 bottomTip)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Unlock with { Volume = 0.8f, Pitch = 0.3f }, hinge);
            Glint(topTip);
            Glint(bottomTip);
        }

        static void Glint(Vector2 at)
        {
            // A small four pointed star.
            for (int arm = 0; arm < 4; arm++)
            {
                Vector2 direction = (arm * MathHelper.PiOver2).ToRotationVector2();
                for (int i = 1; i <= 3; i++)
                {
                    Dust dust = Dust.NewDustPerfect(at, DustID.GoldFlame, direction * i * 0.7f);
                    dust.noGravity = true;
                    dust.scale = 1.3f - i * 0.2f;
                }
            }
        }

        public static void SnapStart(Vector2 hinge)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.9f, Pitch = 0.5f }, hinge);
        }

        // Sand thrown out of the tips in the direction of the snap (a cone, not a circle).
        static void SandBurst(Vector2 at, Vector2 direction)
        {
            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            float middle = direction.ToRotation();
            float spread = MathHelper.ToRadians(tune.SandSpreadDeg);
            for (int i = 0; i < tune.SandCount; i++)
            {
                float angle = middle + Main.rand.NextFloat(-0.5f, 0.5f) * spread;
                Dust dust = Dust.NewDustPerfect(at, DustID.Sand, angle.ToRotationVector2() * Main.rand.NextFloat(tune.SandMinSpeed, tune.SandMaxSpeed));
                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(1f, 1.4f);
            }
        }

        // The squished rings (Common/BurstRings) flying out along the snap, each one behind the last a bit bigger.
        static void Rings(Vector2 at, Vector2 direction)
        {
            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            for (int i = 0; i < tune.RingCount; i++)
            {
                BurstRing ring = BurstRings.Spawn<MandibleSnapRingStyle>(at + direction * (i * tune.RingGapPx), direction, new Color(235, 200, 130));
                if (ring != null)
                    ring.SizeScale = 1f + i * tune.RingSizeStep;
            }
        }

        // A charge let go before it was full: the jaws start to lock slowly back.
        public static void Release(Vector2 hinge)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.4f, Pitch = -0.6f, MaxInstances = 2 }, hinge);
        }

        // The slow lock back is done.
        public static void Lock(Vector2 hinge)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Unlock with { Volume = 0.35f, Pitch = -0.4f, MaxInstances = 2 }, hinge);
        }

        // One enemy bitten. Every machine plays it (the owner directly, the others from the MandibleSnap packet).
        public static void Bite(Vector2 point, Vector2 attacker)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.9f, Pitch = -0.4f, MaxInstances = 4 }, point);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.35f, Pitch = 0.3f, MaxInstances = 2 }, point);
            MetalSparks.Burst(point, attacker, new Color(235, 200, 130), 16);
            Vector2 away = (point - attacker).SafeNormalize(Vector2.UnitX);
            for (int i = 0; i < 10; i++)
            {
                Dust dust = Dust.NewDustPerfect(point, DustID.Blood, away * Main.rand.NextFloat(1f, 5f) + Main.rand.NextVector2Circular(2f, 2f), 0, default, Main.rand.NextFloat(1f, 1.6f));
                dust.noGravity = Main.rand.NextBool(3);
            }
            CameraShake.Punch(point, MandibleBladeProjectile.Tune.BiteShake, 14, "MandibleBite");
        }

        // The jaws shut on a tile (every machine finds it itself).
        public static void TileSnap(Vector2 point, Vector2 away)
        {
            if (Main.dedServ)
                return;
            //SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.9f, Pitch = -0.3f }, point);
            //SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.8f, Pitch = -0.5f }, point);
            MetalSparks.Burst(point, point - away * 16f, new Color(235, 200, 130), 16);
            for (int i = 0; i < 14; i++)
            {
                Dust dust = Dust.NewDustPerfect(point, DustID.Sand, away * Main.rand.NextFloat(1f, 5f) + Main.rand.NextVector2Circular(1.5f, 1.5f));
                dust.scale = Main.rand.NextFloat(0.9f, 1.4f);
            }
            CameraShake.Punch(point, MandibleBladeProjectile.Tune.BiteShake, 14, "MandibleTile");
        }

        // A flung enemy hits a wall or another enemy (ThrownNPC calls this on every machine).
        public static void WallImpact(Vector2 point, Vector2 normal, float speed)
        {
            if (Main.dedServ)
                return;
            float strength = MathHelper.Clamp(speed / System.Math.Max(1f, MandibleBladeProjectile.Tune.ImpactReferenceSpeed), 0.3f, 1f);
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = strength, Pitch = -0.4f, MaxInstances = 4 }, point);
            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.6f * strength, Pitch = -0.6f, MaxInstances = 4 }, point);
            int count = 6 + (int)(10f * strength);
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = normal * Main.rand.NextFloat(1f, 6f * strength + 1f) + Main.rand.NextVector2Circular(2f, 2f);
                Dust dust = Dust.NewDustPerfect(point, i % 2 == 0 ? DustID.Blood : DustID.Sand, velocity, 0, default, Main.rand.NextFloat(1f, 1.5f));
                dust.noGravity = Main.rand.NextBool(3);
            }
        }

        // The jaws meet. 'direction' is where the snap points: the sand and the rings go that way.
        public static void Clack(Vector2 tip, Vector2 ownerCenter, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SandBurst(tip, direction);
            Rings(tip, direction);
            CameraShake.Punch(tip, MandibleBladeProjectile.Tune.ClackShake, 14, "MandibleClack");
            //SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 1f, Pitch = -0.2f }, tip);
            SoundEngine.PlaySound(new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/MetalSword/MetalSword",1,3) with { Volume = 0.4f, Pitch = 0.8f }, tip);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.4f }, tip);
            MetalSparks.Burst(tip, ownerCenter, new Color(235, 200, 130), 10);
        }
    }
}