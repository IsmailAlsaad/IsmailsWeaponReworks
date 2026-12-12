using System;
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
            //SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.35f + 0.3f * charge, Pitch = -0.4f + 1f * charge, MaxInstances = 3 }, at);
        }

        public static void Sand(Vector2 tip, Vector2 hinge)
        {
            if (Main.dedServ)
                return;
            Vector2 offset = Vector2.Normalize(hinge - tip) * Main.rand.NextFloat(0f,24f);
            Dust dust = Dust.NewDustPerfect(tip + Main.rand.NextVector2Circular(3f, 3f) + offset, DustID.Sand,
                new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(0.2f, 1f)));
            dust.scale = Main.rand.NextFloat(0.7f, 1.1f);
        }

        // One of the 5 ratchet clips, once per charge. The sound watches the blade itself, so it fades out when the charge is
        // dropped (let go early, weapon switched, death) even if the blade is gone by then, and faster once the charge is full.
        public static void ChargeSound(Projectile blade)
        {
            if (Main.dedServ)
                return;
            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            int index = blade.whoAmI;
            int identity = blade.identity;
            int owner = blade.owner;
            int type = blade.type;
            float level = 1f;
            int fadeTicks = 0;   // 0 = still charging
            SoundStyle style = new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/Ratchet/RatchetCharge", 1, 5)
            {
                Volume = tune.ChargeSoundVolume,
                MaxInstances = 0   // a new charge must not cut off the one still fading
            };

            SoundEngine.PlaySound(style, blade.Center, sound =>
            {
                Projectile p = Main.projectile[index];
                bool mine = p.active && p.type == type && p.owner == owner && p.identity == identity;
                if (mine)
                    sound.Position = p.Center;
                if (fadeTicks == 0 && (!mine || (int)p.ai[0] != MandibleBladeProjectile.Charging))
                {
                    bool dropped = !mine || (int)p.ai[0] == MandibleBladeProjectile.Closing || (int)p.ai[0] == MandibleBladeProjectile.Idle;
                    fadeTicks = Math.Max(1, dropped ? tune.ChargeSoundFadeTicks : tune.ChargeSoundFullFadeTicks);
                }
                if (fadeTicks > 0)
                    level = Math.Max(0f, level - 1f / fadeTicks);
                sound.Volume = level;
                return level > 0f;
            });
        }

        public static void Loaded(Vector2 hinge)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/Ratchet/RatchetClick") with { Volume = 0.8f, Pitch = 0.3f }, hinge);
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
        static void Rings(Vector2 at, Vector2 direction, Player owner)
        {
            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            for (int i = 0; i < tune.RingCount; i++)
            {
                BurstRing ring = BurstRings.Spawn<MandibleSnapRingStyle>(at + direction * (i * tune.RingGapPx), direction, new Color(235, 200, 130));
                if (ring == null)
                    continue;
                ring.SizeScale = 1f + i * tune.RingSizeStep;
                if (owner.whoAmI == Main.myPlayer)
                    owner.GetModPlayer<MandibleBladePlayer>().TrackRing(ring);   // the hitbox is the owner's job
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
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 1.2f, Pitch = -0.4f, MaxInstances = 4 }, point);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.95f, Pitch = 0.3f, MaxInstances = 2 }, point);
            MetalSparks.Burst(point, attacker, new Color(235, 200, 130), 16);
            Vector2 away = (point - attacker).SafeNormalize(Vector2.UnitX);
            //for (int i = 0; i < 10; i++)
            //{
            //    Dust dust = Dust.NewDustPerfect(point, DustID.Blood, away * Main.rand.NextFloat(1f, 5f) + Main.rand.NextVector2Circular(2f, 2f), 0, default, Main.rand.NextFloat(1f, 1.6f));
            //    dust.noGravity = Main.rand.NextBool(3);
            //}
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
                Dust dust = Dust.NewDustPerfect(point,DustID.Sand, velocity, 0, default, Main.rand.NextFloat(1f, 1.5f));
                dust.noGravity = Main.rand.NextBool(3);
            }
        }

        // An air ring shoves an enemy: a puff of sand along the push.
        public static void Push(Vector2 at, Vector2 velocity)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.6f, Pitch = -0.4f, MaxInstances = 3 }, at);
            Vector2 direction = velocity.SafeNormalize(Vector2.UnitX);
            for (int i = 0; i < 8; i++)
            {
                Dust dust = Dust.NewDustPerfect(at, DustID.Sand, direction * Main.rand.NextFloat(1f, 5f) + Main.rand.NextVector2Circular(1.5f, 1.5f));
                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(1f, 1.3f);
            }
        }

        // The jaws meet. 'direction' is where the snap points: the sand and the rings go that way.
        public static void Clack(Vector2 tip, Player owner, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            SandBurst(tip, direction);
            Rings(tip, direction, owner);
            CameraShake.Punch(tip, MandibleBladeProjectile.Tune.ClackShake, 14, "MandibleClack");
            //SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 1f, Pitch = -0.2f }, tip);
            SoundEngine.PlaySound(new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/MetalSword/MetalSword",1,3) with { Volume = 0.4f, Pitch = 0.8f }, tip);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 1f, Pitch = 0.4f }, tip);
            MetalSparks.Burst(tip, owner.Center, new Color(235, 200, 130), 10);
        }
    }
}