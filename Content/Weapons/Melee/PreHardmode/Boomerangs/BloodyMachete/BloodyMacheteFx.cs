using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.BloodyMachete
{
    /// <summary>Vanilla dust and sounds of the Bloody Machete. Visual only: every machine calls these for itself.</summary>
    public static class BloodyMacheteFx
    {
        static void Dust(Vector2 position, int type, Vector2 velocity, float scale)
        {
            Dust dust = Terraria.Dust.NewDustPerfect(position, type, velocity, 0, default, scale);
            dust.noGravity = type != DustID.Blood;
        }

        public static void Throw(Vector2 position, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.9f, Pitch = -0.15f, PitchVariance = 0.1f }, position);
            SoundEngine.PlaySound(SoundID.Item19 with { Volume = 0.5f, PitchVariance = 0.15f }, position);
            float aim = direction.ToRotation();
            for (int i = 0; i < 10; i++)
                Dust(position, DustID.Blood, (aim + Main.rand.NextFloat(-0.4f, 0.4f)).ToRotationVector2() * Main.rand.NextFloat(2f, 6f), 1.1f);
            //Dust(position, i % 2 == 0 ? DustID.Blood : DustID.Silver, (aim + Main.rand.NextFloat(-0.4f, 0.4f)).ToRotationVector2() * Main.rand.NextFloat(2f, 6f), 1.1f);
        }

        // Once per full turn, so the whooshes follow the spin.
        public static void Whoosh(Vector2 position)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.45f, Pitch = -0.1f, PitchVariance = 0.15f }, position);
        }

        public static void Flick(Vector2 tip, Vector2 velocity)
        {
            if (!Main.dedServ)
                Dust(tip, DustID.Blood, velocity * 0.2f, 1f);
            //Dust(tip, Main.rand.NextBool(3) ? DustID.Silver : DustID.Blood, velocity * 0.2f, 1f);
        }

        public static void Implant(Vector2 ground)
        {
            if (Main.dedServ)
                return;
            if (!TileSound.PlayHit((int)(ground.X / 16f), (int)(ground.Y / 16f)))
                SoundEngine.PlaySound(SoundID.Dig, ground);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.8f, Pitch = -0.2f }, ground);
            for (int i = 0; i < 12; i++)
                Dust(ground, DustID.Smoke, new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-1.5f, 0f)), 1.1f);
            CameraShake.Punch(ground, BloodyMacheteTuning.ImpactShake, 10);
            Sparks(ground - new Vector2(0f, 4f), -Vector2.UnitY);
        }

        // 'side' is the way it was going into the wall (+1 right, -1 left).
        public static void Bounce(Vector2 contact, int side)
        {
            if (Main.dedServ)
                return;
            if (!TileSound.PlayHit((int)(contact.X / 16f), (int)(contact.Y / 16f)))
                SoundEngine.PlaySound(SoundID.Dig, contact);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.8f, Pitch = -0.2f }, contact);
            CameraShake.Punch(contact, BloodyMacheteTuning.BounceShake, 8);
            Sparks(contact - new Vector2(side * 4f, 0f), new Vector2(-side, -0.5f));
        }

        // The blade ringing while it shakes; 'left' goes from 1 to 0.
        public static void Rattle(Vector2 ground, float left)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.35f * left, Pitch = 0.5f, MaxInstances = 4 }, ground);
            //Dust(ground + new Vector2(Main.rand.NextFloat(-6f, 6f), -2f), DustID.Smoke, new Vector2(0f, -0.6f), 0.8f);
        }

        public static void Sparks(Vector2 position, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            Common.Sparks.Burst<BloodyMacheteSparkStyle>(position, direction, MathHelper.ToRadians(BloodyMacheteTuning.SparkSpreadDeg),
                BloodyMacheteTuning.SparkCount, BloodyMacheteTuning.SparkMinSpeed, BloodyMacheteTuning.SparkMaxSpeed, BloodyMacheteTuning.SparkColor);

            SoundEngine.PlaySound(new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/MetalSword/MetalSword", 1, 3) with { Volume = 0.45f, Pitch = 0.4f }, position);
        }

        public static void PullOut(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.7f, Pitch = 0.3f }, position);
            //for (int i = 0; i < 8; i++)
            //    Dust(position, DustID.Smoke, Main.rand.NextVector2Circular(2f, 2f) - new Vector2(0f, 1f), 1f);
        }

        public static void Catch(Vector2 position)
        {
            if (Main.dedServ)
                return;
            //SoundEngine.PlaySound(SoundID.Grab with { Volume = 0.8f, PitchVariance = 0.1f }, position);
            for (int i = 0; i < 6; i++)
                Dust(position, DustID.Blood, Main.rand.NextVector2Circular(2.5f, 2.5f), 0.9f);
            //    Dust(position, DustID.Silver, Main.rand.NextVector2Circular(2.5f, 2.5f), 0.9f);
        }

        public static void Vanish(Vector2 position)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 12; i++)
                Dust(position, DustID.Blood, Main.rand.NextVector2Circular(3f, 3f), 1.2f);
        }

        // 'contact' is where the tip went in; 'outward' points from the enemy back along the blade.
        public static void Latch(Vector2 contact, Vector2 outward)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.8f, Pitch = -0.3f }, contact);
            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.6f, Pitch = -0.2f }, contact);
            for (int i = 0; i < 10; i++)
                Dust(contact, DustID.Blood, outward.RotatedByRandom(0.9f) * Main.rand.NextFloat(1f, 4f), 1.2f);
        }

        // 't' runs from 0 to 1 over the frenzy: louder, higher and bloodier.
        public static void FrenzyHit(Vector2 contact, Vector2 outward, float t)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.35f + 0.35f * t, Pitch = -0.2f + 0.7f * t, PitchVariance = 0.1f, MaxInstances = 5 }, contact);
            int count = 4 + (int)(8f * t);
            for (int i = 0; i < count; i++)
                Dust(contact, DustID.Blood, outward.RotatedByRandom(1.4f) * Main.rand.NextFloat(1f, 3f + 4f * t), 1f + 0.5f * t);
        }

        public static void Snap(Vector2 contact, Vector2 outward)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCDeath1 with { Volume = 0.9f, Pitch = -0.2f }, contact);
            SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.8f, Pitch = 0.1f }, contact);
            for (int i = 0; i < 30; i++)
                Dust(contact, DustID.Blood, outward.RotatedByRandom(0.7f) * Main.rand.NextFloat(3f, 11f), Main.rand.NextFloat(1.2f, 2f));
            for (int i = 0; i < 20; i++)
                Dust(contact, DustID.Blood, Main.rand.NextVector2Circular(6f, 6f), 1.4f);
            CameraShake.Punch(contact, BloodyMacheteTuning.SnapShake, 14);
        }

        // The enemy died (or can no longer be hit) with the blade in it.
        public static void LatchLost(Vector2 contact)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.6f, Pitch = 0.2f }, contact);
            for (int i = 0; i < 14; i++)
                Dust(contact, DustID.Blood, Main.rand.NextVector2Circular(4f, 4f), 1.2f);
        }

        public static void Hit(Vector2 position)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.5f, PitchVariance = 0.2f, MaxInstances = 4 }, position);
            for (int i = 0; i < 12; i++)
                Dust(position, DustID.Blood, Main.rand.NextVector2Circular(4f, 4f), 1.3f);
        }
    }
}
