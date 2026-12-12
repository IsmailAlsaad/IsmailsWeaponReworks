using System;
using System.Collections.Generic;
using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>
    /// The owner's side of the Mandible Blade: keeps the held blade alive, charges it and snaps it.
    /// MULTIPLAYER: owner only; the state and aim travel in the projectile's ai values.
    /// </summary>
    public class MandibleBladePlayer : ModPlayer
    {
        // Owner's client only.
        public bool Clicked;    // set by the GlobalItem on a real click
        bool heldBefore;
        int clock;              // ticks in the current state
        float sentAim;
        int sinceSync;
        Vector2 kick;           // the push of the last snap (recoil and tile launch together)
        bool launched;          // thrown and not landed yet: no fall damage
        int groundTicks;        // ticks in a row without vertical speed while launched
        bool bitten;            // this snap already recoiled
        bool immuneGiven;       // this snap already gave its i-frames
        readonly List<BurstRing> rings = new List<BurstRing>();   // the air rings of the last snap: their hitbox
        readonly HashSet<int> ringPushed = new HashSet<int>();     // enemies already pushed by this snap's rings
        int pressBuffer;        // ticks a recent press still counts
        int needed;             // ticks the current charge or lock back takes
        float aimNow;           // the eased aim (the player's own frame), what the blade is actually pointing at

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            if (launched)
            {
                // Vanilla physics carry the throw; only the fall damage is held off until he lands (two ticks, the top of an arc is one).
                PlayerPull.HoldFall(Player);
                groundTicks = Player.velocity.Y == 0f ? groundTicks + 1 : 0;
                if (groundTicks >= 2)
                    launched = false;
            }

            PushWithRings();

            // A fresh press starts a charge (Clicked comes from a real click, never from the UI); the button staying down keeps it going.
            bool press = Clicked && !heldBefore;
            bool held = Player.controlUseItem;
            Clicked = false;
            heldBefore = held;
            if (press)
                pressBuffer = MandibleBladeProjectile.Tune.PressBufferTicks;
            else if (pressBuffer > 0)
                pressBuffer--;

            if (!ReworkToggle.Holds(Player, ItemID.AntlionClaw) || Player.dead || Player.CCed || Player.noItems)
            {
                clock = 0;
                return;
            }

            int type = ModContent.ProjectileType<MandibleBladeProjectile>();
            Projectile projectile = Find(type);
            if (projectile == null)
            {
                clock = 0;
                Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), Player.MountedCenter, Vector2.Zero, type,
                    Player.GetWeaponDamage(Player.HeldItem), Player.GetWeaponKnockback(Player.HeldItem), Player.whoAmI,
                    MandibleBladeProjectile.Idle, aimNow = HeldAim.Capture(Player));
                return;
            }

            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            int state = (int)projectile.ai[0];
            int next = state;
            clock++;

            MandibleBladeProjectile blade = (MandibleBladeProjectile)projectile.ModProjectile;
            bool start = pressBuffer > 0 && held;

            if (state == MandibleBladeProjectile.Idle)
            {
                if (start)
                    next = MandibleBladeProjectile.Charging;
            }
            else if (state == MandibleBladeProjectile.Charging)
            {
                if (!held)
                    next = MandibleBladeProjectile.Closing;     // let go early: it locks slowly back shut
                else if (clock >= needed)
                    next = MandibleBladeProjectile.Loaded;
            }
            else if (state == MandibleBladeProjectile.Loaded)
            {
                if (!held)
                    next = MandibleBladeProjectile.Snapping;    // letting go of a full charge snaps
            }
            else if (state == MandibleBladeProjectile.Closing)
            {
                if (start)
                    next = MandibleBladeProjectile.Charging;    // pressed again: picks up from where the jaws are
                else if (clock >= needed)
                    next = MandibleBladeProjectile.Idle;
            }
            else if (state == MandibleBladeProjectile.Snapping && clock >= Math.Max(1, tune.SnapTicks))
                next = MandibleBladeProjectile.Shut;
            else if (state == MandibleBladeProjectile.Shut && clock >= tune.ShutTicks)
                next = MandibleBladeProjectile.Idle;

            // How long the new state takes, from how open the jaws are right now.
            if (next == MandibleBladeProjectile.Charging && state != next)
            {
                needed = Math.Max(1, (int)(tune.ChargeTicks * (1f - blade.OpenFraction)));
                pressBuffer = 0;
            }
            else if (next == MandibleBladeProjectile.Closing && state != next)
                needed = Math.Max(1, (int)(tune.CloseBackTicks * blade.OpenFraction));

            if (next != state)
                clock = 0;

            // The aim is locked from the snap until the jaws start to open again.
            bool locked = next == MandibleBladeProjectile.Snapping || next == MandibleBladeProjectile.Shut;
            if (locked)
                aimNow = projectile.ai[1];
            else
            {
                // Eases toward the cursor: a fraction of the way each tick, never faster than AimMaxTurnDeg.
                float toCursor = MathHelper.WrapAngle(HeldAim.Capture(Player) - aimNow);
                float maxTurn = MathHelper.ToRadians(tune.AimMaxTurnDeg);
                aimNow = MathHelper.WrapAngle(aimNow + MathHelper.Clamp(toCursor * tune.AimEase, -maxTurn, maxTurn));
            }
            float aim = aimNow;

            projectile.ai[0] = next;
            projectile.ai[1] = aim;
            sinceSync++;

            if (next != state || (sinceSync >= 3 && Math.Abs(MathHelper.WrapAngle(aim - sentAim)) > 0.03f))
            {
                projectile.netUpdate = true;
                sentAim = aim;
                sinceSync = 0;
            }
        }

        // The projectile calls this when a snap starts (owner only): the recoil and the i-frames may happen once again.
        public void BeginSnap()
        {
            bitten = false;
            immuneGiven = false;
            rings.Clear();
            ringPushed.Clear();
        }

        public IReadOnlyList<BurstRing> Rings => rings;

        public void TrackRing(BurstRing ring) => rings.Add(ring);

        public override void OnEnterWorld() => rings.Clear();

        // The ring's hitbox: a line across its flight, as tall as the ring looks now. False once it is too faded to hit.
        public static bool RingLine(BurstRing ring, Vector2 center, out Vector2 from, out Vector2 to)
        {
            Vector2 half = (ring.Rotation + MathHelper.PiOver2).ToRotationVector2() * (ring.CurrentSize * ring.Style.Stretch.Y * 0.5f);
            from = center - half;
            to = center + half;
            return ring.Progress < MandibleBladeProjectile.Tune.RingHitLifeFraction;
        }

        // Owner only: every enemy an air ring passes over is shoved the way the ring flies, once per snap. No damage.
        void PushWithRings()
        {
            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                BurstRing ring = rings[i];
                if (!RingLine(ring, ring.Position, out Vector2 from, out Vector2 to))
                {
                    rings.RemoveAt(i);
                    continue;
                }
                RingLine(ring, ring.Position - ring.Velocity, out Vector2 prevFrom, out Vector2 prevTo);
                Vector2 direction = ring.Rotation.ToRotationVector2();

                for (int n = 0; n < Main.maxNPCs; n++)
                {
                    NPC npc = Main.npc[n];
                    // Bosses, worms and knockback immune enemies stay put; a bitten enemy keeps its own (stronger) fling.
                    if (!npc.active || npc.life <= 0 || npc.friendly || npc.townNPC || npc.dontTakeDamage || npc.immortal || npc.boss
                        || npc.knockBackResist <= 0f || npc.realLife >= 0 || ringPushed.Contains(n))
                        continue;
                    if (npc.GetGlobalNPC<ThrownNPC>().Launched || npc.GetGlobalNPC<CarriedNPC>().Held)
                        continue;
                    if (!SegmentHit.Sweep(npc.Hitbox, prevFrom, prevTo, from, to, tune.RingHitThicknessPx, 3))
                        continue;
                    if (!Collision.CanHit(Player.position, Player.width, Player.height, npc.position, npc.width, npc.height))
                        continue;   // no pushing through walls

                    ringPushed.Add(n);
                    float resist = MathHelper.Lerp(tune.FlingResistFloor, 1f, MathHelper.Clamp(npc.knockBackResist, 0f, 1f));
                    Vector2 push = direction * tune.RingPushSpeed * resist + new Vector2(0f, -tune.RingPushLift * Player.gravDir);
                    MandibleBladeNet.Push(Player, npc, push);
                }
            }
        }

        // An enemy was bitten: the recoil happens once per snap, however many enemies were in the jaws (owner only).
        public void Bitten(Vector2 recoil)
        {
            if (bitten)
                return;
            bitten = true;
            Kick(recoil);
        }

        // Pushes the player (owner only). Pushes in the same snap add up, capped; the first one of a snap also gives the i-frames.
        public void Kick(Vector2 velocity)
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            MandibleBladeTuning tune = MandibleBladeProjectile.Tune;
            kick = immuneGiven ? kick + velocity : velocity;   // a second push of the same snap adds to the first
            float max = Math.Max(tune.TileLaunchSpeed, tune.RecoilSpeed) * 1.4f;
            if (kick.Length() > max)
                kick = Vector2.Normalize(kick) * max;
            Player.velocity = kick;   // set once: gravity, air drag and tile collision are vanilla's from here
            launched = true;
            groundTicks = 0;
            PlayerPull.HoldFall(Player);
            if (!immuneGiven)
            {
                immuneGiven = true;
                Immunity.Grant(Player, tune.SnapImmuneTicks);
            }
        }

        Projectile Find(int type)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (p.active && p.owner == Player.whoAmI && p.type == type)
                    return p;
            }
            return null;
        }

        public override void UpdateDead()
        {
            Clicked = false;
            clock = 0;
            launched = false;
        }
    }
}