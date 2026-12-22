using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    /// <summary>The metal sparks, smaller and shorter lived, for the head scraping over tiles.</summary>
    public class ChainKnifeScrapeSparkStyle : MetalSparkStyle
    {
        public override float Length => ChainKnifeTuning.ScrapeSparkLength;
        public override int LifeTicks => ChainKnifeTuning.ScrapeSparkLifeTicks;
    }

    public static class ChainKnifeFx
    {
        public static void DrawOut(Vector2 hand)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.45f, Pitch = 0.5f, PitchVariance = 0.1f }, hand);
            Glint(hand, 4);
        }

        // The head sliding on a tile: little hot sparks thrown back from the contact, away from the surface.
        public static void Scrape(Vector2 contact, Vector2 slide, Vector2 normal, int count)
        {
            if (Main.dedServ)
                return;
            Vector2 back = -slide.SafeNormalize(Vector2.UnitX) - normal * 0.6f;
            Sparks.Burst<ChainKnifeScrapeSparkStyle>(contact, back, MathHelper.ToRadians(ChainKnifeTuning.ScrapeSparkSpreadDegrees), count,
                ChainKnifeTuning.ScrapeSparkMinSpeed, ChainKnifeTuning.ScrapeSparkMaxSpeed, ChainKnifeTuning.ScrapeSparkColor);
        }

        public static void ScrapeSound(Vector2 contact, float speed)
        {
            if (Main.dedServ)
                return;
            float strength = MathHelper.Clamp(speed / 8f, 0.25f, 1f);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.22f * strength, Pitch = 0.6f, PitchVariance = 0.3f }, contact);
        }

        public static void Clink(Vector2 head, float speed)
        {
            if (Main.dedServ)
                return;
            float strength = MathHelper.Clamp(speed / 10f, 0.2f, 1f);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.5f * strength, Pitch = 0.3f, PitchVariance = 0.2f }, head);
            for (int i = 0; i < 2 + (int)(5 * strength); i++)
            {
                Dust dust = Dust.NewDustPerfect(head, DustID.Torch, Main.rand.NextVector2Circular(2.5f, 2.5f) * strength, 0, default, 0.9f);
                dust.noGravity = false;
            }
        }

        public static void Windup(Vector2 center)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.5f, Pitch = -0.2f, PitchVariance = 0.1f }, center);
        }

        public static void SpinWhoosh(Vector2 head, float progress)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.35f + 0.3f * progress, Pitch = -0.1f + 0.6f * progress, MaxInstances = 4 }, head);
            Glint(head, 2);
        }

        public static void SpinStreak(Vector2 head, Vector2 velocity, float progress)
        {
            if (Main.dedServ || Main.rand.NextFloat() > progress)
                return;
            Dust dust = Dust.NewDustPerfect(head, DustID.SilverFlame, velocity * 0.15f, 140, default, 0.8f);
            dust.noGravity = true;
        }

        public static void Throw(Vector2 head, Vector2 velocity)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.8f, Pitch = 0.2f, PitchVariance = 0.1f }, head);
            SoundEngine.PlaySound(SoundID.Item19 with { Volume = 0.6f, Pitch = 0.3f, PitchVariance = 0.1f }, head);
            for (int i = 0; i < 10; i++)
            {
                Dust dust = Dust.NewDustPerfect(head, DustID.Smoke, velocity.RotatedByRandom(0.35f) * Main.rand.NextFloat(0.1f, 0.4f), 120, default, 1.1f);
                dust.noGravity = true;
            }
            Glint(head, 6);
        }

        // A streak along the head's path this tick.
        public static void Flight(Vector2 from, Vector2 to)
        {
            if (Main.dedServ)
                return;
            //for (int i = 0; i < 3; i++)
            //{
            //    Dust dust = Dust.NewDustPerfect(Vector2.Lerp(from, to, (i + Main.rand.NextFloat()) / 3f), DustID.SilverFlame, Vector2.Zero, 150, default, 0.8f);
            //    dust.noGravity = true;
            //}
        }

        // The chain snapping tight at full length.
        public static void Jerk(Vector2 head)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.6f, Pitch = -0.4f, PitchVariance = 0.15f }, head);
            Glint(head, 8);
            CameraShake.Punch(head, 1.5f, 10, "ChainKnifeJerk");
        }

        public static void Hit(Vector2 head, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.5f, Pitch = 0.4f, PitchVariance = 0.2f }, head);
            Sparks.Burst<ChainKnifeScrapeSparkStyle>(head, direction.SafeNormalize(-Vector2.UnitY), MathHelper.ToRadians(70f), 10, 2f, 7f,
                ChainKnifeTuning.ScrapeSparkColor);
            CameraShake.Punch(head, 2.5f, 12, "ChainKnifeHit");
        }

        // The head biting into a tile (on top of Hit): a hard clank and chips of that tile.
        public static void TileSnap(Vector2 head)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.35f, Pitch = 0.5f, PitchVariance = 0.15f }, head);
            for (int i = 0; i < 2; i++)
                Collision.HitTiles(head - new Vector2(12f), Vector2.Zero, 24, 24);
            Glint(head, 8);
        }

        // The head plucked out of the tile.
        public static void Unstick(Vector2 head, Vector2 into)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.55f, Pitch = -0.2f, PitchVariance = 0.15f }, head);
            Collision.HitTiles(head + into * 8f - new Vector2(8f), Vector2.Zero, 16, 16);
            Glint(head, 4);
        }

        public static void Pull(Vector2 center)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.7f, Pitch = -0.3f, PitchVariance = 0.1f }, center);
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.6f, Pitch = 0.6f, PitchVariance = 0.1f }, center);
            for (int i = 0; i < 12; i++)
            {
                Dust dust = Dust.NewDustPerfect(center, DustID.Smoke, Main.rand.NextVector2Circular(3f, 3f), 120, default, 1.2f);
                dust.noGravity = true;
            }
        }

        // Speed lines of dust left behind the pulled player.
        public static void PullStreak(Vector2 center, Vector2 velocity)
        {
            if (Main.dedServ || velocity.LengthSquared() < 16f)
                return;
            for (int i = 0; i < 2; i++)
            {
                Vector2 position = center + new Vector2(Main.rand.NextFloat(-8f, 8f), Main.rand.NextFloat(-18f, 18f));
                Dust dust = Dust.NewDustPerfect(position, DustID.SilverFlame, -velocity * 0.12f, 120, default, 1f);
                dust.noGravity = true;
            }
        }

        // The knife biting into an enemy (on top of Hit).
        public static void Latch(Vector2 head)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.6f, Pitch = -0.2f, PitchVariance = 0.15f }, head);
            Glint(head, 6);
        }

        public static void Whip(Vector2 hand)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item152 with { Volume = 0.8f, Pitch = 0.1f, PitchVariance = 0.1f }, hand);
            Glint(hand, 6);
        }

        // The crack that rips the head out: ring, sparks, a hard shake.
        public static void SnapOut(Vector2 head, Vector2 towardHand)
        {
            if (Main.dedServ)
                return;
            Vector2 back = towardHand.SafeNormalize(-Vector2.UnitY);
            SoundEngine.PlaySound(SoundID.Item153 with { Volume = 0.9f, PitchVariance = 0.1f }, head);
            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.6f, Pitch = -0.2f }, head);
            BurstRings.Spawn<DefaultBurstRingStyle>(head, back, Color.White);
            Sparks.Burst<ChainKnifeScrapeSparkStyle>(head, back, MathHelper.ToRadians(55f), 18, 3f, 10f, ChainKnifeTuning.ScrapeSparkColor);
            for (int i = 0; i < 14; i++)
            {
                Dust dust = Dust.NewDustPerfect(head, DustID.SilverFlame, back.RotatedByRandom(0.8f) * Main.rand.NextFloat(1f, 5f), 100, default, 1.1f);
                dust.noGravity = true;
            }
            CameraShake.Punch(head, 4.5f, 14, "ChainKnifeSnap");
        }

        public static void Reel(Vector2 head)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.4f, Pitch = 0.3f, PitchVariance = 0.1f }, head);
        }

        public static void Catch(Vector2 head)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.3f, Pitch = 0.5f, PitchVariance = 0.2f }, head);
            Glint(head, 4);
        }

        public static void Glint(Vector2 position, int count)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(3f, 3f), DustID.SilverFlame, Main.rand.NextVector2Circular(0.8f, 0.8f), 120, default, 0.7f);
                dust.noGravity = true;
            }
        }
    }
}