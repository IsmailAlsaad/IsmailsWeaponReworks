using System;
using System.Collections.Generic;
using System.IO;
using IsmailsWeaponReworks.Common.Net;
using IsmailsWeaponReworks.Common.Rework;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.TragicUmbrella;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Umbrella;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common.Umbrella
{
    /// <summary>
    /// The owner's side of the umbrellas: keeps the held umbrella alive, opens and closes it, and deflects. Also the slow fall.
    /// MULTIPLAYER: the owner decides everything. A deflect removes the enemy projectile on the owner's machine at once (that is
    /// where it would have hurt him), spawns the returning one (owned by the player, synced by the game), and sends one packet so
    /// the server and the others remove the original.
    /// </summary>
    public class UmbrellaPlayer : ModPlayer
    {
        // Owner's client only.
        public bool OpenHeld;   // set by the GlobalItem on a click, cleared when the button is let go
        int clock;              // ticks in the current state
        int reopenTicks;
        float sentAim;
        int sinceSync;

        class Wear
        {
            public int Taken;   // damage deflected so far

            public int Broken;  // ticks left broken
        }

        // Per item type, so swapping away does not repair it.
        readonly Dictionary<int, Wear> wears = new Dictionary<int, Wear>();

        Wear WearOf(int itemType)
        {
            if (!wears.TryGetValue(itemType, out Wear wear))
                wears[itemType] = wear = new Wear();
            return wear;
        }

        void TickWear()
        {
            foreach (Wear wear in wears.Values)
            {
                // The only way back to full: it tore, and the broken time ran out.
                if (wear.Broken > 0 && --wear.Broken == 0)
                    wear.Taken = 0;
            }
        }
        // Projectile slots are reused at once (identity IS the slot number), so an entry also remembers what the arrow was and where, and only
        // ever matches that: the next arrow of the same shooter lands in the same slot and must never be taken for the old one.
        struct Gone { public uint Until; public int Type; public Vector2 Position; }
        const float GoneRange = 160f;
        const uint GoneTicks = 20;
        readonly Dictionary<(int owner, int identity), Gone> gone = new Dictionary<(int, int), Gone>();

        static int HeldType(int itemType)
        {
            if (itemType == ItemID.Umbrella)
                return ModContent.ProjectileType<UmbrellaHeldProjectile>();
            if (itemType == ItemID.TragicUmbrella)
                return ModContent.ProjectileType<TragicUmbrellaHeldProjectile>();
            return -1;
        }

        public static UmbrellaProjectile Find(Player player)
        {
            if (!ReworkToggle.Holds(player, player.HeldItem.type))
                return null;
            int type = HeldType(player.HeldItem.type);
            if (type < 0)
                return null;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (p.active && p.owner == player.whoAmI && p.type == type)
                    return p.ModProjectile as UmbrellaProjectile;
            }
            return null;
        }

        // 1 = aiming straight up (slowest fall), 0 = sideways or below. aim is in the player's own frame, where up is -Y.
        public static float SlowStrength(Player player, UmbrellaTuning tune, float aim)
        {
            float fromUp = MathHelper.ToDegrees(Math.Abs(MathHelper.WrapAngle(aim + MathHelper.PiOver2)));
            float limit = Math.Max(1f, tune.NoSlowAngleDeg);
            if (fromUp >= limit)
                return 0f;
            return (float)Math.Cos(MathHelper.ToRadians(fromUp / limit * 90f));
        }

        public override void PreUpdateMovement()
        {
            UmbrellaProjectile umbrella = Find(Player);
            if (umbrella == null || Player.mount.Active || Player.grappling[0] >= 0 || Player.pulley)
                return;

            UmbrellaTuning tune = umbrella.Tune;
            bool spread = umbrella.State == UmbrellaProjectile.Open
                || (umbrella.State == UmbrellaProjectile.Opening && (Player.whoAmI != Main.myPlayer || clock >= tune.AnticipationTicks));
            if (!spread)
                return;

            float strength = SlowStrength(Player, tune, umbrella.Aim);
            if (strength <= 0f)
                return;

            // Any slowing at all means no fall damage.
            Player.fallStart = (int)(Player.position.Y / 16f);
            Player.fallStart2 = Player.fallStart;

            float cap = MathHelper.Lerp(Player.maxFallSpeed, tune.SlowestFallSpeed, strength);
            float fall = Player.velocity.Y * Player.gravDir;
            if (fall > cap)
                Player.velocity.Y = Math.Max(cap, fall - tune.BrakePerTick) * Player.gravDir;
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            if (!Player.controlUseItem)
                OpenHeld = false;
            if (reopenTicks > 0)
                reopenTicks--;
            RemoveReturned();
            TickWear();

            int type = HeldType(Player.HeldItem.type);
            if (type < 0 || !ReworkToggle.Holds(Player, Player.HeldItem.type) || Player.dead || Player.CCed || Player.noItems)
            {
                OpenHeld = false;
                clock = 0;
                return;
            }

            UmbrellaProjectile umbrella = Find(Player);
            if (umbrella == null)
            {
                clock = 0;
                Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), Player.MountedCenter, Vector2.Zero, type,
                    Player.GetWeaponDamage(Player.HeldItem), Player.GetWeaponKnockback(Player.HeldItem), Player.whoAmI,
                    WearOf(Player.HeldItem.type).Broken > 0 ? UmbrellaProjectile.Broken : UmbrellaProjectile.Closed, HeldAim.Capture(Player));
                return;
            }

            Projectile projectile = umbrella.Projectile;
            UmbrellaTuning tune = umbrella.Tune;
            float aim = HeldAim.Capture(Player);
            int state = umbrella.State;
            int next = state;
            clock++;

            if (WearOf(Player.HeldItem.type).Broken > 0)
            {
                next = UmbrellaProjectile.Broken;
                OpenHeld = false; // needs a fresh click after the repair
            }
            else if (state == UmbrellaProjectile.Broken)
                next = UmbrellaProjectile.Closed;
            else if (state == UmbrellaProjectile.Closed && OpenHeld && reopenTicks <= 0)
            {
                next = UmbrellaProjectile.Opening;
                projectile.damage = Math.Max(1, (int)(Player.GetWeaponDamage(Player.HeldItem) * tune.OpenDamageMult));
                projectile.knockBack = Player.GetWeaponKnockback(Player.HeldItem) * tune.OpenKnockbackMult;
            }
            else if (state == UmbrellaProjectile.Opening && clock >= umbrella.OpeningTicks)
                next = UmbrellaProjectile.Open; // a quick tap still opens fully, then closes
            else if (state == UmbrellaProjectile.Open && !OpenHeld)
            {
                next = UmbrellaProjectile.Closing;
                float speed = Math.Max(0.1f, Player.GetTotalAttackSpeed(DamageClass.Melee));
                reopenTicks = (int)(Player.HeldItem.useTime * tune.ReopenUseTimeMult / speed);
            }
            else if (state == UmbrellaProjectile.Closing && clock >= umbrella.ClosingTicks)
                next = UmbrellaProjectile.Closed;

            if (next != state)
                clock = 0;

            projectile.ai[0] = next;
            projectile.ai[1] = aim;
            sinceSync++;

            if (next != state || (sinceSync >= 3 && Math.Abs(MathHelper.WrapAngle(aim - sentAim)) > 0.03f))
            {
                projectile.netUpdate = true;
                sentAim = aim;
                sinceSync = 0;
            }

            // Once per opening, on the tick the canopy pops.
            if (next == UmbrellaProjectile.Opening && clock == tune.AnticipationTicks && tune is TragicUmbrellaTuning tragic)
                TombShot(umbrella, tragic, aim);

            bool parry = next == UmbrellaProjectile.Opening && (tune.DeflectDuringAnticipation || clock >= tune.AnticipationTicks);
            if (parry || next == UmbrellaProjectile.Open)
                Deflect(umbrella, aim);
        }

        void Deflect(UmbrellaProjectile umbrella, float aim)
        {
            UmbrellaTuning tune = umbrella.Tune;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!CanDeflect(p, tune) || !Reaches(umbrella, p, aim))
                    continue;
                Return(umbrella, p);
                // The opening is the parry window: no wear. Only a held-open umbrella takes damage.
                if (umbrella.State == UmbrellaProjectile.Open && Damage(umbrella, p.damage))
                    break; // broke: the rest get through
            }
        }

        // The hit that breaks it is still deflected. True = it broke.
        bool Damage(UmbrellaProjectile umbrella, int projectileDamage)
        {
            UmbrellaTuning tune = umbrella.Tune;
            Wear wear = WearOf(umbrella.ItemType);
            // A hostile projectile's damage number is doubled on hitting a player, then scaled by the difficulty.
            wear.Taken += (int)(projectileDamage * 2f * Main.GameModeInfo.EnemyDamageMultiplier);
            if (wear.Taken < tune.DeflectCapacity)
                return false;

            wear.Broken = tune.BrokenTicks;

            OpenHeld = false;
            clock = 0;
            reopenTicks = 0;
            umbrella.Projectile.ai[0] = UmbrellaProjectile.Broken;
            umbrella.Projectile.netUpdate = true;
            return true;
        }

        bool CanDeflect(Projectile p, UmbrellaTuning tune)
        {
            if (!p.active || !p.hostile || p.damage <= 0 || p.aiStyle == ProjAIStyleID.ThickLaser)
                return false;
            if (p.width > tune.DeflectMaxSize || p.height > tune.DeflectMaxSize)
                return false;
            // Only what is coming at the player.
            return Vector2.Dot(p.velocity, Player.Center - p.Center) > 0f;
        }

        // Also looks one tick ahead: the enemy projectile moves (and hits) before the umbrella is checked again.
        bool Reaches(UmbrellaProjectile umbrella, Projectile p, float aim)
        {
            int steps = Math.Max(1, p.MaxUpdates);
            for (int s = 0; s <= steps; s++)
            {
                Rectangle box = p.Hitbox;
                box.Offset((p.velocity * s).ToPoint());
                if (umbrella.Touches(box, Player, aim, 1f))
                    return true;
            }
            return false;
        }

        void Return(UmbrellaProjectile umbrella, Projectile p)
        {
            UmbrellaTuning tune = umbrella.Tune;
            Vector2 contact = p.Center;
            Vector2 back = Bounce(p.velocity, HeldAim.ToWorldDirection(Player, umbrella.Aim), tune);
            int weapon = Player.GetWeaponDamage(Player.HeldItem);
            int damage = (int)Math.Max(weapon * tune.DeflectMinDamageMult, p.damage * tune.DeflectDamageMult);
            float knockback = Player.GetWeaponKnockback(Player.HeldItem);

            if (umbrella.ItemType == ItemID.TragicUmbrella)
            {
                float speed = MathHelper.Clamp(back.Length() * p.MaxUpdates * tune.DeflectSpeedMult, tune.DeflectMinSpeed, tune.DeflectMaxSpeed);
                Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), contact, back.SafeNormalize(Vector2.UnitX) * speed,
                    ModContent.ProjectileType<TragicUmbrellaTombProjectile>(), damage, knockback, Player.whoAmI, Main.rand.Next(TragicUmbrellaTombProjectile.Styles));
            }
            else
            {
                // The same projectile type with the same state, so it keeps its own physics (UmbrellaDeflectedGlobalProjectile).
                Projectile.NewProjectile(new UmbrellaDeflectSource(Player, Player.HeldItem, p), contact, back, p.type, damage, knockback,
                    Player.whoAmI, p.ai[0], p.ai[1], p.ai[2]);
            }

            umbrella.Kick(tune.DeflectKick);
            UmbrellaFx.Deflect(tune, contact, Player.Center);

            gone[(p.owner, p.identity)] = new Gone { Until = Main.GameUpdateCount + GoneTicks, Type = p.type, Position = contact };
            if (Main.netMode == NetmodeID.MultiplayerClient)
                Send(p.owner, p.identity, p.type, Player.whoAmI, contact, -1);
            p.active = false;
        }

        // Mirrors the velocity off the canopy, which faces along the aim; the speed stays the same. A hit from the side or
        // behind the canopy's face is sent straight back.
        static Vector2 Bounce(Vector2 velocity, Vector2 facing, UmbrellaTuning tune)
        {
            float into = Vector2.Dot(velocity, facing);
            if (!tune.DeflectMirrorBounce || into >= 0f)
                return -velocity;
            return velocity - 2f * into * facing;
        }

        // The Tragic Umbrella sometimes spits a tombstone just by opening.
        void TombShot(UmbrellaProjectile umbrella, TragicUmbrellaTuning tune, float aim)
        {
            if (Main.rand.NextFloat() >= tune.TombShotChance)
                return;
            umbrella.HitLines(Player, aim, 1f, out _, out Vector2 center, out _, out _);
            if (!Collision.CanHitLine(Player.Center, 1, 1, center, 1, 1))
                center = Player.Center; // not inside a wall
            int damage = Math.Max(1, (int)(Player.GetWeaponDamage(Player.HeldItem) * tune.TombShotDamageMult));
            Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), center, HeldAim.ToWorldDirection(Player, aim) * tune.TombShotSpeed,
                ModContent.ProjectileType<TragicUmbrellaTombProjectile>(), damage, Player.GetWeaponKnockback(Player.HeldItem),
                Player.whoAmI, Main.rand.Next(TragicUmbrellaTombProjectile.Styles));
        }

        // A late sync from the server can bring a deflected projectile back for a moment.
        void RemoveReturned()
        {
            if (gone.Count == 0)
                return;
            List<(int, int)> expired = null;
            foreach (KeyValuePair<(int owner, int identity), Gone> entry in gone)
            {
                if (Main.GameUpdateCount > entry.Value.Until)
                    (expired ??= new List<(int, int)>()).Add(entry.Key);
                else
                    Remove(entry.Key.owner, entry.Key.identity, entry.Value.Type, entry.Value.Position);
            }
            if (expired != null)
                foreach ((int, int) key in expired)
                    gone.Remove(key);
        }

        public override bool CanBeHitByProjectile(Projectile proj)
        {
            return !(gone.TryGetValue((proj.owner, proj.identity), out Gone entry) && Matches(proj, entry.Type, entry.Position));
        }

        static bool Matches(Projectile p, int type, Vector2 position)
        {
            return p.hostile && p.type == type && p.Center.Distance(position) <= GoneRange;
        }

        static void Remove(int owner, int identity, int type, Vector2 position)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (p.active && p.owner == owner && p.identity == identity && Matches(p, type, position))
                    p.active = false; // no Kill: it must not explode or drop anything
            }
        }

        static void Send(int owner, int identity, int type, int player, Vector2 contact, int ignoreClient)
        {
            ModPacket packet = IwrNet.Start(IwrPacket.UmbrellaDeflect);
            packet.Write((byte)owner);
            packet.Write((short)identity);
            packet.Write((short)type);
            packet.Write((byte)player);
            packet.WriteVector2(contact);
            packet.Send(-1, ignoreClient);
        }

        // Server: remove it and tell the other clients. Client: remove it and show the deflect.
        public static void ReadDeflect(BinaryReader reader, int whoAmI)
        {
            int owner = reader.ReadByte();
            int identity = reader.ReadInt16();
            int type = reader.ReadInt16();
            int player = reader.ReadByte();
            Vector2 contact = reader.ReadVector2();

            Remove(owner, identity, type, contact);
            if (Main.netMode == NetmodeID.Server)
            {
                Send(owner, identity, type, whoAmI, contact, whoAmI);
                return;
            }

            UmbrellaProjectile umbrella = Find(Main.player[player]);
            if (umbrella == null)
                return;
            umbrella.Kick(umbrella.Tune.DeflectKick);
            UmbrellaFx.Deflect(umbrella.Tune, contact, Main.player[player].Center);
        }

        public override void UpdateDead()
        {
            OpenHeld = false;
            clock = 0;
            reopenTicks = 0;
            wears.Clear();
        }

        public override void OnEnterWorld()
        {
            gone.Clear();
            wears.Clear();
        }

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            // Vanilla draws a held umbrella above the head; the projectile draws ours.
            Player player = drawInfo.drawPlayer;
            if (HeldType(player.HeldItem.type) >= 0 && ReworkToggle.Holds(player, player.HeldItem.type))
                PlayerDrawLayers.HeldItem.Hide();
        }
    }
}