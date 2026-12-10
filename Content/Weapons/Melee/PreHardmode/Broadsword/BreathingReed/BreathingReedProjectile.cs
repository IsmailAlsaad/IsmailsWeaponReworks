using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>
    /// The held reed. Center = the mouth end. It draws the reed, poses the front arm, plays the effects and pushes enemies.
    /// MULTIPLAYER: spawned by the owner; ai[0] = state, ai[1] = aim (world angle), both written by BreathingReedPlayer. The push runs on
    /// every machine from those two values; the server's copy of the enemy is the authority and it re-syncs it. No packets.
    /// </summary>
    public class BreathingReedProjectile : ModProjectile
    {
        public const int Idle = 0;
        public const int Blowing = 1;
        public const int Blocked = 2;
        public const int Coughing = 3;

        // The vanilla item sprite is the projectile sprite (no art needed).
        public override string Texture => "Terraria/Images/Item_" + ItemID.BreathingReed;

        // Per-machine state, never synced.
        float shownAim;
        int shownState;
        int stateTicks;
        bool posed;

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

            if (!posed || Projectile.owner == Main.myPlayer)
                shownAim = Projectile.ai[1];
            else
                shownAim += MathHelper.WrapAngle(Projectile.ai[1] - shownAim) * BreathingReedTuning.AimEase;
            posed = true;

            int facing = Math.Cos(shownAim) >= 0.0 ? 1 : -1;
            owner.direction = facing;

            Vector2 direction = shownAim.ToRotationVector2();
            Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem);
            float length = BreathingReedTuning.ReedLength * Projectile.scale;
            Projectile.Center = Mouth(owner, facing);
            Projectile.rotation = shownAim;
            Projectile.spriteDirection = facing;
            Vector2 tip = Projectile.Center + direction * length;

            // The front arm reaches to the grip point.
            Vector2 shoulder = owner.MountedCenter + new Vector2(-4f * facing, -2f * owner.gravDir);
            float arm = (Projectile.Center + direction * length * BreathingReedTuning.GripFraction - shoulder).ToRotation();
            if (owner.gravDir == -1f)
                arm = -arm;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, arm - MathHelper.PiOver2);
            owner.heldProj = Projectile.whoAmI;

            if (State != shownState)
            {
                shownState = State;
                stateTicks = 0;
                if (State == Coughing)
                    BreathingReedFx.Cough(Projectile.Center, direction);
            }

            if (State == Blowing)
            {
                BreathingReedFx.Blow(tip, direction, stateTicks);
                Push(tip, direction);
            }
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

                npc.velocity += direction * add;
                if (Main.netMode == NetmodeID.Server && Main.GameUpdateCount % (uint)Math.Max(1, BreathingReedTuning.NetUpdateTicks) == 0)
                    npc.netUpdate = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            // Which way the sprite lies: upright, flat, or diagonal like the sword sprites. The mouth end is the bottom / left.
            float axis;
            float spriteLength;
            if (texture.Height >= texture.Width * 1.6f)
            {
                axis = -MathHelper.PiOver2;
                spriteLength = texture.Height;
            }
            else if (texture.Width >= texture.Height * 1.6f)
            {
                axis = 0f;
                spriteLength = texture.Width;
            }
            else
            {
                axis = -MathHelper.PiOver4;
                spriteLength = new Vector2(texture.Width, texture.Height).Length();
            }
            axis += MathHelper.ToRadians(BreathingReedTuning.SpriteTurnDeg);

            Vector2 origin = new Vector2(texture.Width, texture.Height) * 0.5f - axis.ToRotationVector2() * spriteLength * 0.5f;
            float scale = Projectile.scale * BreathingReedTuning.ReedLength / spriteLength;
            Color light = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, light, Projectile.rotation - axis, origin, scale, SpriteEffects.None);

            if (BreathingReedTuning.ShowHitboxDebug)
                DrawCone(Projectile.Center + Projectile.rotation.ToRotationVector2() * BreathingReedTuning.ReedLength * Projectile.scale, Projectile.rotation);
            return false;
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