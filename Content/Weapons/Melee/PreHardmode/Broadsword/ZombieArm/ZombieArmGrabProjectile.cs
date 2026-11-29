using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Common.Rework;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.ZombieArm
{
    /// <summary>
    /// The Zombie Arm's right click (patch Z2: the lunge and the clamp). A fresh right click starts one of these: the player turns to the side of the
    /// cursor, the arm is drawn back a little (Windup), jumps a short way along the aim (Lunge, about one tile, no chain), and at its apex or on the
    /// first enemy it touches the hand clamps shut (Clamp: the sprite changes to ZombieArmClosed.png), then it comes back and the held blade forms
    /// again (Retract). While it runs it replaces the held ZombieArmBladeProjectile (every machine ends its own copy; ZombieArmPlayer does not spawn
    /// a new one meanwhile), so it alone poses the arm and draws the sprite. The retract ends in the held blade's ready pose.
    /// Z2 only finds out WHAT the hand touched: a movable enemy (Snarable.CanGrip), an immovable one (a boss, a worm, the target dummy) or nothing.
    /// As placeholders until Z3 and Z5: a movable enemy is frozen where it was caught (CarriedNPC.Hold) until the arm has retracted, and the two kinds
    /// have different dust (green = movable, orange = immovable). The grab never damages.
    /// MULTIPLAYER: the owner's client decides (the press, the aim, the hit test, movable or immovable). The spawn packet carries the aim (ai[0],
    /// the player's own frame); every machine then runs the same windup and lunge timers on its own copy. The clamp is the owner's decision and is
    /// sent in SendExtraAI (clamped, the extension it clamped at, the enemy's id, the kind, the contact point and the enemy's center); the other
    /// machines apply it at once (so the server relays the right state) and play the effects on their next tick. A frozen enemy is held by every
    /// machine (CarriedNPC.Hold) from the synced center. No other packets.
    /// </summary>
    public class ZombieArmGrabProjectile : ModProjectile
    {
        // The arm draws the item sprite (and the closed sprite); this is only a placeholder.
        public override string Texture => "Terraria/Images/Item_" + ItemID.ZombieArm;

        const string ClosedPath = "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/ZombieArm/ZombieArmClosed";

        enum ArmPhase { Windup, Lunge, Clamp, Retract }
        enum GripKind { None, Movable, Immovable }

        Player Owner => Main.player[Projectile.owner];
        bool IsOwner => Projectile.owner == Main.myPlayer;
        float Aim => Projectile.ai[0];   // the cursor direction at the click, in the player's own frame (HeldAim)
        int Facing => HeldAim.Facing(Aim);

        IChargedBladeTuning tune;
        IChargedBladeTuning Tune => tune ?? (tune = new OreSwordBladeTune(ItemID.ZombieArm));

        ArmPhase phase;
        float phaseTimer;
        int ticks;
        float extension;          // px along the aim from the hand to the arm's hilt (negative = pulled back)
        float clampExtension;     // the extension the hand clamped at
        int targetId = -1;
        GripKind kind;
        Vector2 contact;          // where the hand touched the enemy (or the tip at an empty clamp)
        Vector2 targetCenter;     // the enemy's center at the clamp (the placeholder hold keeps it there)
        bool clampFxPending;      // a clamp arrived from the owner and its effects have not played yet
        Vector2 prevTip;
        Vector2 tip;
        Asset<Texture2D> closedArt;
        bool closedLooked;

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.friendly = false; // the grab never damages (the throw's damage comes in Z4)
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10000; // ended by the AI
        }

        public override bool? CanDamage()
        {
            return false;
        }

        // ---------------------------------------------------------------- start (owner) and helpers

        // True while this player's arm runs (every machine).
        public static bool Active(int owner)
        {
            int type = ModContent.ProjectileType<ZombieArmGrabProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (other.active && other.owner == owner && other.type == type)
                    return true;
            }
            return false;
        }

        // Owner only: starts the arm toward the cursor. Nothing happens while one already runs.
        public static bool TryStart(Player player, IEntitySource source, int damage, float knockback)
        {
            if (Active(player.whoAmI))
                return false;
            float aim = HeldAim.Capture(player);
            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<ZombieArmGrabProjectile>(), damage, knockback, player.whoAmI, aim);
            return true;
        }

        static float Length(ArmPhase phase)
        {
            switch (phase)
            {
                case ArmPhase.Windup: return Math.Max(1, ZombieArmTuning.WindupTicks);
                case ArmPhase.Lunge: return Math.Max(1, ZombieArmTuning.LungeTicks);
                case ArmPhase.Clamp: return Math.Max(1, ZombieArmTuning.ClampTicks);
                default: return Math.Max(1, ZombieArmTuning.RetractTicks);
            }
        }

        static float LerpAngle(float from, float to, float t)
        {
            return from + MathHelper.WrapAngle(to - from) * t;
        }

        // ---------------------------------------------------------------- AI

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.noItems || owner.CCed || !ReworkToggle.Holds(owner, ItemID.ZombieArm))
            {
                Projectile.Kill();
                return;
            }

            // The player faces the side of the cursor at the click for the whole arm: the cursor and the keys cannot turn him around.
            if (IsOwner)
                owner.ChangeDir(Facing);
            else
                owner.direction = Facing;

            EndHeldBlade(owner);
            Projectile.scale = Tune.SwordScale * owner.GetAdjustedItemScale(owner.HeldItem);

            if (clampFxPending)
            {
                clampFxPending = false;
                ClampFx();
            }

            // The extension and how much the arm is turned toward the aim (0 = the ready pose, 1 = pointing at the aim).
            float t = MathHelper.Clamp(phaseTimer / Length(phase), 0f, 1f);
            float aimBlend;
            switch (phase)
            {
                case ArmPhase.Windup:
                    aimBlend = MathHelper.SmoothStep(0f, 1f, t);
                    extension = -ZombieArmTuning.WindupPullPx * aimBlend;
                    break;
                case ArmPhase.Lunge:
                    aimBlend = 1f;
                    extension = MathHelper.Lerp(-ZombieArmTuning.WindupPullPx, ZombieArmTuning.LungeReachPx, 1f - (float)Math.Pow(1f - t, 3));
                    break;
                case ArmPhase.Clamp:
                    aimBlend = 1f;
                    extension = clampExtension;
                    break;
                default:
                    aimBlend = 1f - MathHelper.SmoothStep(0f, 1f, t);
                    extension = MathHelper.Lerp(clampExtension, 0f, MathHelper.SmoothStep(0f, 1f, t));
                    break;
            }
            ApplyPose(owner, aimBlend);

            if (ticks == 0)
            {
                prevTip = tip;
                ZombieArmFx.Windup(owner.MountedCenter);
            }

            if (IsOwner && phase == ArmPhase.Lunge)
                TryGrab();

            if (phase == ArmPhase.Clamp || phase == ArmPhase.Retract)
                HoldPlaceholder();

            if (Main.myPlayer == Projectile.owner || phase != ArmPhase.Lunge)
                Advance(owner);
            else if (phaseTimer < Length(phase) + 10f)
                phaseTimer++; // another machine's copy waits at the apex for the owner's clamp (a lost one is replaced by an empty clamp)
            else
                SetClamp(ZombieArmTuning.LungeReachPx, -1, GripKind.None, tip, tip);

            prevTip = tip;
            ticks++;
        }

        void Advance(Player owner)
        {
            phaseTimer++;
            if (phaseTimer < Length(phase))
                return;
            phaseTimer = 0f;
            switch (phase)
            {
                case ArmPhase.Windup:
                    phase = ArmPhase.Lunge;
                    ZombieArmFx.Lunge(owner.MountedCenter, Projectile.rotation.ToRotationVector2());
                    break;
                case ArmPhase.Lunge:
                    SetClamp(extension, -1, GripKind.None, tip, tip);   // the apex: the hand shuts on air
                    ClampFx();
                    break;
                case ArmPhase.Clamp:
                    phase = ArmPhase.Retract;
                    break;
                default:
                    Projectile.Kill();
                    break;
            }
        }

        // The held blade is gone for as long as the arm runs (every machine ends its own copy; ZombieArmPlayer does not make a new one meanwhile).
        void EndHeldBlade(Player owner)
        {
            int type = ModContent.ProjectileType<ZombieArmBladeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (other.active && other.owner == owner.whoAmI && other.type == type)
                    other.Kill();
            }
        }

        // Moves the owner's arm and puts the projectile where the arm is; the sprite points along Projectile.rotation.
        void ApplyPose(Player owner, float aimBlend)
        {
            int facing = Facing;
            float readyArm = HeldSwordPose.ToWorld(facing, MathHelper.ToRadians(Tune.ReadyArmDeg));
            float readyBlade = HeldSwordPose.ToWorld(facing, MathHelper.ToRadians(Tune.ReadyArmDeg + Tune.ReadyTiltDeg));
            float worldArm = LerpAngle(readyArm, Aim, aimBlend);
            float worldBlade = LerpAngle(readyBlade, Aim, aimBlend);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, worldArm - MathHelper.PiOver2);
            Vector2 hand = HeldSwordPose.HandWorld(owner, worldArm);
            float rotation = owner.gravDir == -1f ? -worldBlade : worldBlade;
            Vector2 direction = rotation.ToRotationVector2();
            Projectile.rotation = rotation;
            Projectile.spriteDirection = facing;
            Projectile.Center = hand + direction * extension;
            tip = Projectile.Center + direction * (Tune.BladeLength * Projectile.scale * ZombieArmTuning.GrabTipFraction);
            owner.heldProj = Projectile.whoAmI; // also ends the projectile when the player swaps items
        }

        // ---------------------------------------------------------------- the clamp

        // Owner only, every tick of the lunge: the first enemy the hand touches (the line the tip travelled this tick, ZombieArmTuning.GrabWidthPx
        // thick) is what it clamps on; a tile stops it too. A movable enemy (Snarable.CanGrip) and an immovable one are told apart here.
        void TryGrab()
        {
            NPC best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!Snarable.CanBite(npc) || !SegmentHit.Overlaps(npc.Hitbox, prevTip, tip, ZombieArmTuning.GrabWidthPx))
                    continue;
                float distance = Vector2.DistanceSquared(prevTip, npc.Center);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = npc;
                }
            }

            if (best != null)
            {
                GripKind grip = Snarable.CanGrip(best, ZombieArmTuning.GripMaxSize) ? GripKind.Movable : GripKind.Immovable;
                SetClamp(extension, best.whoAmI, grip, Contact.EntryPoint(prevTip, tip, best.Hitbox), best.Center);
                ClampFx();
                return;
            }
            if (Collision.SolidCollision(tip - new Vector2(4f), 8, 8))
            {
                SetClamp(extension, -1, GripKind.None, tip, tip);
                ClampFx();
            }
        }

        // The clamp's state (the owner decides it and sends it; the others apply what arrives, see ReceiveExtraAI).
        void SetClamp(float atExtension, int id, GripKind grip, Vector2 point, Vector2 center)
        {
            phase = ArmPhase.Clamp;
            phaseTimer = 0f;
            clampExtension = atExtension;
            targetId = id;
            kind = grip;
            contact = point;
            targetCenter = center;
            if (IsOwner)
                Projectile.netUpdate = true;
        }

        void ClampFx()
        {
            ZombieArmFx.Clamp(contact, kind != GripKind.None, kind == GripKind.Movable);
            if (kind != GripKind.None)
                CameraShake.Punch(contact, ZombieArmTuning.GrabShake, 8, "ZombieArmGrab");
        }

        // PLACEHOLDER (Z3 replaces it with the real hold): a movable enemy stays where it was caught until the arm has retracted.
        void HoldPlaceholder()
        {
            if (kind != GripKind.Movable || targetId < 0 || targetId >= Main.maxNPCs)
                return;
            NPC npc = Main.npc[targetId];
            if (npc.active && npc.life > 0)
                CarriedNPC.Hold(npc, targetCenter);
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Owner.GetModPlayer<ZombieArmPlayer>().Cooldown = ZombieArmTuning.CooldownTicks;
        }

        // ---------------------------------------------------------------- sync

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(phase == ArmPhase.Clamp || phase == ArmPhase.Retract);
            writer.Write(clampExtension);
            writer.Write((short)targetId);
            writer.Write((byte)kind);
            writer.Write(contact.X);
            writer.Write(contact.Y);
            writer.Write(targetCenter.X);
            writer.Write(targetCenter.Y);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            bool clamped = reader.ReadBoolean();
            float atExtension = reader.ReadSingle();
            int id = reader.ReadInt16();
            int grip = reader.ReadByte();
            Vector2 point = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            Vector2 center = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            if (IsOwner || !clamped || phase >= ArmPhase.Clamp)
                return; // the owner knows its own state; a clamp is applied once
            SetClamp(atExtension, id, (GripKind)grip, point, center);
            clampFxPending = true;
        }

        // ---------------------------------------------------------------- drawing

        Texture2D ClosedArt()
        {
            if (!closedLooked)
            {
                closedLooked = true;
                ModContent.RequestIfExists<Texture2D>(ClosedPath, out closedArt, AssetRequestMode.ImmediateLoad);
            }
            return closedArt != null && closedArt.IsLoaded ? closedArt.Value : null;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (ticks == 0)
                return false; // not posed yet
            Main.instance.LoadItem(ItemID.ZombieArm);
            Texture2D texture = TextureAssets.Item[ItemID.ZombieArm].Value;
            Color color = Color.Lerp(lightColor, Color.White, 0.3f);
            float scale = Projectile.scale;
            if (phase == ArmPhase.Clamp || phase == ArmPhase.Retract)
            {
                Texture2D closed = ClosedArt();
                if (closed != null)
                    texture = closed;
                else
                {
                    // PLACEHOLDER until ZombieArmClosed.png exists: the open sprite, squeezed a little and greener.
                    color = Color.Lerp(color, new Color(180, 215, 160), 0.4f);
                    scale *= 0.9f;
                }
            }
            HeldSwordPose.Sprite(texture, Projectile.spriteDirection, out Vector2 origin, out float rotationOffset, out SpriteEffects effects);
            Vector2 position = Projectile.Center + HeldSwordPose.GripShift(Projectile.rotation, Tune.GripOffset, Projectile.scale) - Main.screenPosition;
            Main.EntitySpriteDraw(texture, position, null, color, Projectile.rotation + rotationOffset, origin, scale, effects, 0);

            if (ZombieArmTuning.ShowHitboxDebug)
                DrawDebug();
            return false;
        }

        // ZombieArmTuning.ShowHitboxDebug: a magenta line along the tip's path this tick (the hit line) and a cyan dot at the tip.
        void DrawDebug()
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            float length = Vector2.Distance(prevTip, tip);
            int dots = Math.Max(2, (int)(length / 2f));
            for (int i = 0; i <= dots; i++)
            {
                Vector2 point = Vector2.Lerp(prevTip, tip, i / (float)dots) - Main.screenPosition;
                Main.spriteBatch.Draw(pixel, point, new Rectangle(0, 0, 1, 1), Color.Magenta, 0f, new Vector2(0.5f), new Vector2(2f), SpriteEffects.None, 0f);
            }
            Main.spriteBatch.Draw(pixel, tip - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.Cyan, 0f, new Vector2(0.5f), new Vector2(5f), SpriteEffects.None, 0f);
        }
    }
}