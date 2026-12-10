using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>
    /// The held reed. Center = the mouth end. It draws the reed, poses the front arm, plays the effects and pushes enemies.
    /// MULTIPLAYER: spawned by the owner; ai[0] = state, ai[1] = aim (world angle), ai[2] = inhale counter, all written by BreathingReedPlayer. The push runs on
    /// every machine from those two values; the server's copy of the enemy is the authority and it re-syncs it. No packets.
    /// </summary>
    public class BreathingReedProjectile : ModProjectile, IBehindHandDrawer
    {
        public const int Idle = 0;
        public const int Blowing = 1;
        public const int Blocked = 2;
        public const int Coughing = 3;
        public const int Bubbling = 4;
        public const int StrainSteps = 5;

        public int Strain; // 0 = calm, up to StrainSteps = almost out of breath; set by the owner

        public override void SendExtraAI(BinaryWriter writer) => writer.Write((byte)Strain);
        public override void ReceiveExtraAI(BinaryReader reader) => Strain = reader.ReadByte();

        public static bool IsBlowing(int state) => state == Blowing || state == Bubbling;

        public static bool InLiquid(Vector2 point, out int liquid)
        {
            Tile tile = Framing.GetTileSafely(point.ToTileCoordinates());
            liquid = tile.LiquidType;
            float surface = ((int)(point.Y / 16f) + 1) * 16 - tile.LiquidAmount / 255f * 16f;
            return tile.LiquidAmount > 0 && point.Y >= surface;
        }

        // The vanilla item sprite is the projectile sprite (no art needed).
        public override string Texture => "Terraria/Images/Item_" + ItemID.BreathingReed;

        // Per-machine state, never synced.
        float aimLocal;           // the shown aim, facing-local (HeldSwordIdle eases and sways it)
        float tiltUnused;
        float sway = 1f;
        float walkBob;
        int ticks;
        int shownState;
        int stateTicks;
        bool posed;
        float shownInhale;
        BreathingReedLoopSound airSound;
        BreathingReedLoopSound bubblingSound;
        Texture2D measured;
        Vector2 spriteOrigin;
        float spriteAxis;
        float spriteLength;

        Player Owner => Main.player[Projectile.owner];
        int State => (int)Projectile.ai[0];

        public static Vector2 Mouth(Player player, int facing)
        {
            return player.MountedCenter + new Vector2(BreathingReedTuning.MouthX * facing, BreathingReedTuning.MouthY * player.gravDir + player.gfxOffY);
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.timeLeft = 2;
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.CCed || owner.noItems || !ReworkToggle.Holds(owner, ItemID.BreathingReed))
            {
                // Other machines wait for the owner's kill: their copy of the held item can lag a moment behind.
                if (Projectile.owner == Main.myPlayer || !owner.active || owner.dead)
                    Projectile.Kill();
                else
                    Projectile.timeLeft = 2;
                return;
            }
            Projectile.timeLeft = 2;

            // The same pose helper as the idle swords: eased toward the aim, a slow sway when standing still, the walking bob.
            float aim = Projectile.ai[1];
            int facing = Math.Cos(aim) >= 0.0 ? 1 : -1;
            owner.direction = facing;
            float target = MathHelper.WrapAngle(HeldSwordPose.ToWorld(facing, aim)); // the mirroring is its own inverse
            if (!posed)
            {
                aimLocal = target;
                shownInhale = Projectile.ai[2];
            }
            posed = true;
            float bob = IsBlowing(State) ? 0f : MathHelper.ToRadians(BreathingReedTuning.IdleBobDeg);
            HeldSwordIdle.Step(owner, ticks++, target, 0f, BreathingReedTuning.IdleBobTicks, bob, BreathingReedTuning.AimEase, ref aimLocal, ref tiltUnused, ref sway);
            float shownAim = HeldSwordPose.ToWorld(facing, aimLocal);

            Vector2 direction = shownAim.ToRotationVector2();
            Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem);
            float length = BreathingReedTuning.ReedLength * Projectile.scale;
            // The near end stays at the mouth; the shake turns the reed around it (looks only, the air still goes along the aim).
            float shake = Main.rand.NextFloat(-1f, 1f) * MathHelper.ToRadians(BreathingReedTuning.ShakeDeg) * Strain / StrainSteps;
            Vector2 mouth = Mouth(owner, facing) + HeldSwordIdle.WalkShift(owner, ref walkBob);
            Projectile.rotation = shownAim + shake;
            Vector2 held = Projectile.rotation.ToRotationVector2();
            Projectile.Center = mouth + held * BreathingReedTuning.ReedOffset * Projectile.scale;
            Projectile.spriteDirection = facing;
            Vector2 tip = Projectile.Center + direction * length;

            // The hand grips where the arm's reach crosses the reed, so it slides along it as the aim turns.
            Vector2 shoulder = owner.MountedCenter + new Vector2(-4f * facing, -2f * owner.gravDir + owner.gfxOffY);
            Vector2 offset = Projectile.Center - shoulder;
            float b = Vector2.Dot(offset, held);
            float reach = BreathingReedTuning.ArmReach;
            float grip = Math.Max(0f, -b + (float)Math.Sqrt(Math.Max(0f, b * b - offset.LengthSquared() + reach * reach)));
            float arm = (offset + held * grip).ToRotation();
            if (owner.gravDir == -1f)
                arm = -arm;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, arm - MathHelper.PiOver2);
            owner.heldProj = Projectile.whoAmI;

            if (State != shownState)
            {
                shownState = State;
                stateTicks = 0;
                if (State == Coughing)
                    BreathingReedFx.Cough(owner.Male, Projectile.Center, direction);
            }

            if (Projectile.ai[2] != shownInhale)
            {
                shownInhale = Projectile.ai[2];
                BreathingReedFx.Inhale(owner.Male, Projectile.Center);
            }

            if (!Main.dedServ && State == Blowing)
            {
                airSound ??= new BreathingReedLoopSound("IsmailsWeaponReworks/Assets/Sounds/BlowingAir", Blowing);
                airSound.Update(Projectile, BreathingReedTuning.BlowVolume);
            }
            else if (!Main.dedServ && State == Bubbling)
            {
                bubblingSound ??= new BreathingReedLoopSound("IsmailsWeaponReworks/Assets/Sounds/BubblingWater", Bubbling);
                bubblingSound.Update(Projectile, BreathingReedTuning.BubblingVolume);
            }

            if (State == Blowing)
            {
                BreathingReedFx.Blow(tip, direction);
                Push(tip, direction);
            }
            else if (State == Bubbling)
                BreathingReedFx.Bubbling(tip, direction);
            else if (State == Blocked)
                BreathingReedFx.Muffled(tip, stateTicks);

            stateTicks++;
        }

        // Blows enemies along the aim. Bosses, worms, immortal targets and knockback-immune enemies do not move.
        static void Push(Vector2 tip, Vector2 direction)
        {
            float range = BreathingReedTuning.PushRange;
            float spread = (float)Math.Tan(MathHelper.ToRadians(BreathingReedTuning.PushHalfAngleDeg));

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.immortal || npc.boss || npc.knockBackResist <= 0f || npc.realLife >= 0)
                    continue;

                Vector2 to = npc.Center - tip;
                float size = Math.Max(npc.width, npc.height) * 0.5f;
                float along = Vector2.Dot(to, direction);
                if (along < -size || along > range + size)
                    continue;

                float across = (to - direction * along).Length();
                if (across > BreathingReedTuning.PushStartWidth + Math.Max(0f, along) * spread + size)
                    continue;
                if (BreathingReedTuning.PushNeedsLineOfSight && !Collision.CanHitLine(tip, 1, 1, npc.position, npc.width, npc.height))
                    continue;

                float strength = MathHelper.Lerp(1f, BreathingReedTuning.PushFarStrength, MathHelper.Clamp(along / Math.Max(1f, range), 0f, 1f));
                float speed = Vector2.Dot(npc.velocity, direction);
                float add = Math.Min(BreathingReedTuning.PushAccel * strength * npc.knockBackResist, BreathingReedTuning.PushMaxSpeed - speed);
                if (add <= 0f)
                    continue;

                // Never drive an enemy into a block: many AIs bounce off at speed, which flings it back at the player.
                Vector2 push = direction * add;
                Vector2 pushed = npc.velocity + push;
                if (!npc.noTileCollide)
                {
                    Vector2 allowed = Collision.TileCollision(npc.position, pushed, npc.width, npc.height, true, true);
                    if (push.X != 0f && allowed.X != pushed.X)
                        pushed.X = allowed.X;
                    if (push.Y != 0f && allowed.Y != pushed.Y)
                        pushed.Y = allowed.Y;
                }
                npc.velocity = pushed;
                if (Main.netMode == NetmodeID.Server && Main.GameUpdateCount % (uint)Math.Max(1, BreathingReedTuning.NetUpdateTicks) == 0)
                    npc.netUpdate = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // The reed itself is drawn by BehindHandLayer (AddBehindHandDrawData), over the body and under the hand.
            if (posed && BreathingReedTuning.ShowHitboxDebug)
                DrawCone(Projectile.Center + Projectile.rotation.ToRotationVector2() * BreathingReedTuning.ReedLength * Projectile.scale, Projectile.rotation);
            return false;
        }

        // Called by BehindHandLayer on every machine.
        public void AddBehindHandDrawData(ref PlayerDrawSet drawInfo)
        {
            if (!posed)
                return;
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            if (measured != texture)
                Measure(texture);
            float axis = spriteAxis + MathHelper.ToRadians(BreathingReedTuning.SpriteTurnDeg);
            float scale = Projectile.scale * BreathingReedTuning.ReedLength / spriteLength;
            Color light = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            // Floored like the player's own sprite, so the reed does not shake against the body while moving.
            Vector2 position = (Projectile.Center - Main.screenPosition).Floor();
            drawInfo.DrawDataCache.Add(new DrawData(texture, position, null, light, Projectile.rotation - axis, spriteOrigin, scale, SpriteEffects.None, 0));
        }

        // Finds the two ends of the drawn pixels, so the mouth end sits exactly on the anchor whatever padding the sprite has.
        void Measure(Texture2D texture)
        {
            measured = texture;
            Color[] pixels = new Color[texture.Width * texture.Height];
            texture.GetData(pixels);

            Vector2 rough = texture.Height >= texture.Width * 1.6f ? -Vector2.UnitY
                : texture.Width >= texture.Height * 1.6f ? Vector2.UnitX
                : Vector2.Normalize(new Vector2(1f, -1f));
            var solid = new System.Collections.Generic.List<Vector2>();
            float min = float.MaxValue;
            float max = float.MinValue;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].A == 0)
                    continue;
                Vector2 p = new Vector2(i % texture.Width + 0.5f, i / texture.Width + 0.5f);
                solid.Add(p);
                min = Math.Min(min, Vector2.Dot(p, rough));
                max = Math.Max(max, Vector2.Dot(p, rough));
            }

            Vector2 near = Vector2.Zero;
            Vector2 far = Vector2.Zero;
            int nearCount = 0;
            int farCount = 0;
            foreach (Vector2 p in solid)
            {
                float t = Vector2.Dot(p, rough);
                if (t <= min + 2f) { near += p; nearCount++; }
                if (t >= max - 2f) { far += p; farCount++; }
            }
            near /= Math.Max(1, nearCount);
            far /= Math.Max(1, farCount);

            Vector2 along = (far - near).SafeNormalize(rough);
            float start = 0f;
            float end = 0f;
            foreach (Vector2 p in solid)
            {
                start = Math.Min(start, Vector2.Dot(p - near, along));
                end = Math.Max(end, Vector2.Dot(p - near, along));
            }
            spriteAxis = along.ToRotation();
            spriteOrigin = near + along * (start - 0.5f);
            spriteLength = Math.Max(1f, end - start + 1f);
        }

        static void DrawCone(Vector2 tip, float aim)
        {
            Vector2 direction = aim.ToRotationVector2();
            Vector2 side = direction.RotatedBy(MathHelper.PiOver2);
            float range = BreathingReedTuning.PushRange;
            float near = BreathingReedTuning.PushStartWidth;
            float far = near + range * (float)Math.Tan(MathHelper.ToRadians(BreathingReedTuning.PushHalfAngleDeg));

            Vector2[] points =
            {
                tip + side * near,
                tip + direction * range + side * far,
                tip + direction * range - side * far,
                tip - side * near,
                tip + side * near
            };
            PixelLine.Draw(points, new float[points.Length], points.Length, 2f, t => 2f, t => Color.Magenta);
        }
    }
}