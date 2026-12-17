using System;
using System.Collections.Generic;
using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// The edge of the Bone Sword, snapped off when the heavy swing breaks it (BrokenBoneSwordEdge.png, 24 x 24, hilt end bottom-left, tip top-right).
    /// It is thrown away from the hit, tumbles, and the first floor it touches it drives its tip into (a wall only makes it bounce off and keep
    /// falling), where it rattles, stays a while and fades. PURELY VISUAL: it hurts nobody and nothing depends on it.
    /// ai[0] = roll 0..1 (spin speed and the tilt it ends up stuck at), ai[1] = the blade's angle at the break (the edge starts pointing along it),
    /// ai[2] = facing (+1 / -1; a left-facing sword is drawn mirrored, so the edge is too). localAI[0] = age in ticks, localAI[1] = the age it
    /// stuck at (0 = still flying).
    /// MULTIPLAYER: the owner's client spawns it (BoneSwordBladeProjectile.OnOwnerHit; a normal projectile, so the position, the throw velocity and
    /// ai[] reach everyone in the spawn packet); every machine then simulates the flight, the landing, the rattle and the fade itself from those and
    /// ends it on its own clock. Nothing else is synced, so a machine that lands a pixel differently only sees a pixel of difference.
    /// </summary>
    public class BoneSwordEdgeProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.BoneSword;   // a placeholder so the mod loads; the art is BrokenBoneSwordEdge.png

        float Roll => MathHelper.Clamp(Projectile.ai[0], 0f, 1f);
        int Facing => Projectile.ai[2] >= 0f ? 1 : -1;
        // The direction of the tip in the sprite, relative to its rotation: top-right of the texture (up-right), or top-left when mirrored.
        float TipOffset => Facing >= 0 ? -MathHelper.PiOver4 : -3f * MathHelper.PiOver4;
        float Age => Projectile.localAI[0];
        bool Stuck => Projectile.localAI[1] > 0f;
        float SinceStuck => Age - Projectile.localAI[1];

        Vector2 landCenter;     // where the sprite was when it touched the floor (per machine)
        float landRotation;
        Vector2 surface;        // the floor point under it
        bool rattled;
        bool rattledAgain;

        public override void SetDefaults()
        {
            Projectile.width = BoneSwordTuning.EdgeBoxPx;
            Projectile.height = BoneSwordTuning.EdgeBoxPx;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.damage = 0;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;   // walls, ceilings and the floor are probed in Fly(), like the Bloody Machete
            Projectile.ignoreWater = true;
            Projectile.timeLeft = BoneSwordTuning.EdgeFlightMaxTicks;
            Projectile.hide = BehindTiles;   // DrawBehind is only asked for hidden projectiles
        }

        public override bool? CanDamage()
        {
            return false;
        }

        // Drawn behind the tiles (the ground hides the part of the edge that is driven into it). EdgeBehindTilesWhileFlying false = only once it is stuck.
        bool BehindTiles => BoneSwordTuning.EdgeDrawBehindTiles && (Stuck || BoneSwordTuning.EdgeBehindTilesWhileFlying);

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (BehindTiles)
                behindNPCsAndTiles.Add(index);
        }

        // Half the sprite's diagonal times EdgeTipFactor: how far the tip is from the sprite's middle.
        float TipDistance
        {
            get
            {
                Texture2D texture = BoneSwordSprites.Edge;
                float size = texture != null ? new Vector2(texture.Width, texture.Height).Length() : 24f * 1.414f;
                return 0.5f * size * BoneSwordTuning.EdgeTipFactor * DrawScale;
            }
        }

        float DrawScale => BoneSwordSprites.Edge != null ? 1f : BoneSwordTuning.EdgeFallbackScale;

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
                Projectile.rotation = Projectile.ai[1] - TipOffset;   // starts pointing along the blade
            Projectile.localAI[0]++;
            Projectile.hide = BehindTiles;

            if (Stuck)
            {
                StuckStep();
                return;
            }

            Fly();
        }

        // The flight, with the Bloody Machete's ground search instead of a tile-collision box (the box hit the floor with the sprite still in the air,
        // and the speed that was left was thrown away, so the edge stuck in the air). A wall only turns it round, a ceiling stops the rise, and the
        // floor is probed below the lowest point of the tumbling sprite: the first floor it reaches takes it (Land).
        void Fly()
        {
            Vector2 velocity = Projectile.velocity;
            velocity.Y = Math.Min(velocity.Y + BoneSwordTuning.EdgeGravity, BoneSwordTuning.EdgeMaxFallSpeed);
            velocity.X *= BoneSwordTuning.EdgeAirDrag;

            Vector2 center = Projectile.Center;
            if (velocity.X != 0f)
            {
                int side = Math.Sign(velocity.X);
                if (TileProbe.FindWall(center, velocity.X + side * BoneSwordTuning.EdgeWallReachPx, out Vector2 wall))
                    velocity.X *= -BoneSwordTuning.EdgeWallBounce;
            }
            if (velocity.Y < 0f && !Collision.CanHitLine(center, 1, 1, center + new Vector2(0f, velocity.Y), 1, 1))
                velocity.Y = 0f;

            if (velocity.Y > 0f)
            {
                float reach = TipDistance * Math.Abs((float)Math.Sin(Projectile.rotation + TipOffset));
                if (TileProbe.FindTileBelow(center.X, center.Y, reach + velocity.Y, out Vector2 found))
                {
                    Land(found);
                    return;
                }
            }

            Projectile.velocity = velocity;
            Projectile.rotation += MathHelper.Lerp(BoneSwordTuning.EdgeSpinMin, BoneSwordTuning.EdgeSpinMax, Roll) * Facing;
            if (!Main.dedServ && Main.rand.NextFloat() < BoneSwordTuning.EdgeTrailChance)
                BoneSwordFx.EdgeTrail(Projectile.Center, Projectile.velocity);
        }

        // The exact top of the floor at x: TileProbe samples every 2 px and counts a half block as a whole tile, so a 2 x 2 box is dropped from just above
        // the probed point and Collision.TileCollision (which knows half blocks, slopes and platforms) says where it really stops.
        static float ExactFloor(Vector2 probed)
        {
            Vector2 box = new Vector2(probed.X - 1f, probed.Y - 6f);
            float drop = BoneSwordTuning.EdgeFloorSnapPx;
            Vector2 move = Collision.TileCollision(box, new Vector2(0f, drop), 2, 2, false, false, 1);
            if (move.Y >= drop - 0.01f)
                return probed.Y;   // nothing stopped the box (should not happen): keep the probed point
            return box.Y + 2f + move.Y;
        }

        // Every machine: the floor at 'probed' took the edge. The sprite plunges from where it is into its stuck pose (StuckStep).
        void Land(Vector2 probed)
        {
            landCenter = Projectile.Center;
            landRotation = Projectile.rotation;
            surface = new Vector2(probed.X, ExactFloor(probed));
            Projectile.velocity = Vector2.Zero;
            Projectile.localAI[1] = Math.Max(1f, Age);
            Projectile.timeLeft = BoneSwordTuning.EdgeSnapTicks + BoneSwordTuning.EdgeRattleTicks + BoneSwordTuning.EdgeStuckTicks + BoneSwordTuning.EdgeFadeTicks;
            BoneSwordFx.EdgeLand(surface);
        }

        // The tip's final angle: pointing down, tilted a little either way (the tilt comes from the synced roll, so every machine agrees).
        float StuckAngle => MathHelper.PiOver2 + (Roll * 2f - 1f) * MathHelper.ToRadians(BoneSwordTuning.EdgeStuckTiltDeg);

        // The pose of the stuck edge s ticks after landing: the tip fixed in the ground, the sprite wobbling about it while it rattles.
        void StuckPose(float s, out Vector2 center, out float rotation)
        {
            float amp = 0f;
            if (s < BoneSwordTuning.EdgeRattleTicks)
            {
                float left = 1f - s / Math.Max(1f, BoneSwordTuning.EdgeRattleTicks);
                amp = MathHelper.ToRadians(BoneSwordTuning.EdgeRattleAmpDeg) * left * left;
            }
            float wobble = (float)Math.Sin(s * MathHelper.TwoPi / Math.Max(1f, BoneSwordTuning.EdgeRattlePeriodTicks)) * amp;
            float angle = StuckAngle + wobble;
            Vector2 tipPoint = surface + StuckAngle.ToRotationVector2() * BoneSwordTuning.EdgeEmbedPx;
            center = tipPoint - angle.ToRotationVector2() * TipDistance;
            rotation = angle - TipOffset;
        }

        void StuckStep()
        {
            float s = SinceStuck;
            StuckPose(s, out Vector2 center, out float rotation);

            // The first ticks: the edge plunges from where it landed into the ground.
            float blend = MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp(s / Math.Max(1f, BoneSwordTuning.EdgeSnapTicks), 0f, 1f));
            Projectile.Center = Vector2.Lerp(landCenter, center, blend);
            Projectile.rotation = landRotation + MathHelper.WrapAngle(rotation - landRotation) * blend;

            if (!rattled && s >= BoneSwordTuning.EdgeSnapTicks * 0.5f)
            {
                rattled = true;
                BoneSwordFx.EdgeRattle(surface, 1f);
            }
            if (!rattledAgain && s >= BoneSwordTuning.EdgeRattleTicks * 0.45f)
            {
                rattledAgain = true;
                BoneSwordFx.EdgeRattle(surface, 0.5f);
            }
            if (s < BoneSwordTuning.EdgeRattleTicks && Main.rand.NextBool(4))
                BoneSwordFx.EdgeRattleDust(surface);
        }

        public override void OnKill(int timeLeft)
        {
            BoneSwordFx.EdgeFade(Stuck ? surface : Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float alpha = 1f;
            if (Stuck)
            {
                float fadeStart = BoneSwordTuning.EdgeSnapTicks + BoneSwordTuning.EdgeRattleTicks + BoneSwordTuning.EdgeStuckTicks;
                alpha = 1f - MathHelper.Clamp((SinceStuck - fadeStart) / Math.Max(1f, BoneSwordTuning.EdgeFadeTicks), 0f, 1f);
            }

            Texture2D texture = BoneSwordSprites.Edge ?? TextureAssets.Item[ItemID.BoneSword].Value;
            SpriteEffects effects = Facing >= 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor * alpha, Projectile.rotation, texture.Size() * 0.5f, DrawScale, effects, 0);
            return false;
        }
    }
}