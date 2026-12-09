using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Ruler
{
    /// <summary>
    /// A broken-off piece of the Ruler. It is thrown away from the hit the player took, spins as it falls, bounces a little, settles flat on
    /// the ground and hurts every enemy that touches it, again every FragmentHitCooldownTicks. It blinks for its last FragmentBlinkTicks and
    /// breaks into chips when its life ends. Drawn as one 16 x 16 cell of RulerFragment.png (ai[0] picks the style); a plain bar while the
    /// PNG is missing.
    /// ai[0] = style (0..FragmentStyles-1), ai[1] = piece number (0 also plays the break effect), ai[2] = life roll 0..1 (the owner rolls it,
    /// so every machine gives the piece the same life). localAI[0] = age in ticks.
    /// MULTIPLAYER: the owner's client spawns the pieces (RulerPlayer.OnHurt; normal spawned projectiles, so position and launch velocity are
    /// synced) and deals their damage; the fall, bounce and settle are simulated by every machine from that launch. Other machines add the
    /// hit chips themselves (RemoteHitTracker, visual only).
    /// </summary>
    public class RulerFragmentProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Ruler;   // a placeholder so the mod loads; the art is RulerFragment.png

        static Asset<Texture2D> art;

        float Age => Projectile.localAI[0];
        int Style => (int)Projectile.ai[0];
        int Piece => (int)Projectile.ai[1];

        RemoteHitTracker hitTracker; // other machines only
        bool resting;                // on the ground this tick
        bool landed;                 // has touched the ground at least once

        public override void Load()
        {
            if (Main.dedServ)
                return;
            ModContent.RequestIfExists<Texture2D>(RulerFx.FragmentPath, out art);
        }

        public override void Unload()
        {
            art = null;
        }

        public override void SetDefaults()
        {
            Projectile.width = RulerTuning.FragmentBoxPx;
            Projectile.height = RulerTuning.FragmentBoxPx;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = RulerTuning.FragmentLifeTicks;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = RulerTuning.FragmentHitCooldownTicks;
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (!RulerTuning.FragmentHurtsWhileFalling && !landed)
                return false;
            return null;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active)
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.localAI[0] == 0f)
            {
                if (Piece == 0)
                    RulerFx.Break(Projectile.Center);
                float roll = MathHelper.Clamp(Projectile.ai[2], 0f, 1f);   // synced at spawn, so the life is the same on every machine
                Projectile.timeLeft = Math.Max(1, RulerTuning.FragmentLifeTicks + (int)Math.Round(MathHelper.Lerp(-RulerTuning.FragmentLifeVariance, RulerTuning.FragmentLifeVariance, roll)));
                Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);   // visual only
            }
            Projectile.localAI[0]++;

            int g = owner.gravDir >= 0f ? 1 : -1;
            bool wasResting = resting;
            resting = false;

            Projectile.velocity.Y += RulerTuning.FragmentGravity * g;
            Projectile.velocity.Y = g > 0 ? Math.Min(Projectile.velocity.Y, RulerTuning.FragmentMaxFallSpeed) : Math.Max(Projectile.velocity.Y, -RulerTuning.FragmentMaxFallSpeed);
            Projectile.velocity.X *= RulerTuning.FragmentAirDrag;

            if (wasResting)
            {
                // On the ground: it turns to lie flat.
                float flat = (float)Math.Round(Projectile.rotation / MathHelper.Pi) * MathHelper.Pi;
                Projectile.rotation = MathHelper.Lerp(Projectile.rotation, flat, RulerTuning.FragmentSettle);
            }
            else
            {
                Projectile.rotation += (RulerTuning.FragmentSpin + 0.02f * Projectile.velocity.Length()) * (Piece % 2 == 0 ? 1f : -1f);
            }

            if (Projectile.owner != Main.myPlayer && !Main.dedServ && (landed || RulerTuning.FragmentHurtsWhileFalling))
            {
                hitTracker ??= new RemoteHitTracker();
                hitTracker.Update(Projectile, (int)(Age / Math.Max(1, RulerTuning.FragmentHitCooldownTicks)), npc => RulerFx.FragmentHit(npc.Center));
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            RulerFx.FragmentHit(Vector2.Lerp(Projectile.Center, target.Center, 0.5f)); // owner's client
        }

        // A tile: bounce a little, or settle when it lands softly. Returning false keeps the piece alive.
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            int g = Main.player[Projectile.owner].gravDir >= 0f ? 1 : -1;
            Vector2 velocity = Projectile.velocity;
            if (Projectile.velocity.X != oldVelocity.X)
                velocity.X = -oldVelocity.X * RulerTuning.FragmentBounceDamp;
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                bool feetSide = oldVelocity.Y * g > 0f;
                if (Math.Abs(oldVelocity.Y) < RulerTuning.FragmentRestSpeed)
                {
                    velocity.Y = 0f;
                    if (feetSide)
                    {
                        resting = true;
                        velocity.X = oldVelocity.X * RulerTuning.FragmentGroundFriction;
                    }
                }
                else
                {
                    velocity.Y = -oldVelocity.Y * RulerTuning.FragmentBounceDamp;
                    RulerFx.FragmentLand(Projectile.Center, Math.Abs(oldVelocity.Y));
                }
                if (feetSide)
                    landed = true;
            }
            Projectile.velocity = velocity;
            return false;
        }

        // Every machine: the end of its life, the cap evicting it, or the owner leaving.
        public override void OnKill(int timeLeft)
        {
            RulerFx.FragmentBreak(Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float opacity = 1f;
            if (Projectile.timeLeft < RulerTuning.FragmentBlinkTicks && (Projectile.timeLeft / 4) % 2 == 0)
                opacity = 0.35f;

            Vector2 position = Projectile.Center - Main.screenPosition;
            Texture2D own = art != null && art.IsLoaded ? art.Value : null;
            if (own != null)
            {
                int cell = RulerTuning.FragmentCellSize;
                int styles = Math.Max(1, Math.Min(RulerTuning.FragmentStyles, own.Width / Math.Max(1, cell)));
                Rectangle source = new Rectangle((Math.Abs(Style) % styles) * cell, 0, cell, Math.Min(cell, own.Height));
                Main.EntitySpriteDraw(own, position, source, lightColor * opacity, Projectile.rotation, source.Size() * 0.5f, 1f, SpriteEffects.None, 0);
                return false;
            }

            // Fallback: a short bar in the ruler's color.
            Color fallback = RulerTuning.FallbackFragment;
            Color color = new Color(fallback.R * lightColor.R / 255, fallback.G * lightColor.G / 255, fallback.B * lightColor.B / 255) * opacity;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, position, new Rectangle(0, 0, 1, 1), color, Projectile.rotation, new Vector2(0.5f), new Vector2(10f, 6f), SpriteEffects.None, 0);
            return false;
        }
    }
}