using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>The visuals and sounds of the Gladius's ground javelin (vanilla dust and sounds only). Every machine calls these for the same event; nothing here is synced.</summary>
    public static class GladiusFx
    {
        // The cue when a javelin is called up.
        public static void SpawnSound(Vector2 ground)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.4f, Pitch = 0.5f, PitchVariance = 0.1f }, ground);
        }

        // The flare on the tip as it stabs. DetachedFlares ticks and draws it; the javelin moves it with MoveTo.
        public static FlareParticleSet TipFlare(Vector2 tip)
        {
            if (Main.dedServ)
                return null;
            FlareParticleSet set = new FlareParticleSet(new GladiusTipFlareStyle());
            set.Add(tip, Color.Lerp(Color.White, GladiusTuning.Tint, 0.6f));
            DetachedFlares.Hand(set);
            return set;
        }

        // A few glints rising off the ground while the javelin waits buried.
        public static void FlareTick(Vector2 ground, int age)
        {
            if (Main.dedServ || age % 2 != 0)
                return;
            Dust dust = Dust.NewDustPerfect(ground + new Vector2(Main.rand.NextFloat(-8f, 8f), -2f), DustID.GoldFlame, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), Main.rand.NextFloat(-1.6f, -0.6f)), 0, default, 0.9f);
            dust.noGravity = true;
        }

        // The tick the javelin shoots out of the ground: the stab sound, the tile's own thud, rubble and a shake.
        public static void StabStart(Vector2 ground, Vector2 tip, float shake)
        {
            if (Main.dedServ)
                return;
            ThrustFx.PlayThrust(ground, -0.35f);
            //if (!TileSound.PlayHit((int)(ground.X / 16f), (int)(ground.Y / 16f)))
            //    SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.7f }, ground);
            for (int i = 0; i < GladiusTuning.DebrisDust; i++)
            {
                Dust dust = Dust.NewDustPerfect(ground + new Vector2(Main.rand.NextFloat(-6f, 6f), -2f), DustID.GoldFlame, new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), Main.rand.NextFloat(-4.5f, -1f)), 0, default, Main.rand.NextFloat(1f, 1.5f));
                dust.noGravity = true;
            }
            CameraShake.Punch(ground, shake, GladiusTuning.ShakeFrames, "GladiusJavelin");
        }

        // Sparks off the tip while it shoots up.
        public static void RiseTick(Vector2 tip, Vector2 direction)
        {
            if (Main.dedServ)
                return;
            Dust dust = Dust.NewDustPerfect(tip - direction * Main.rand.NextFloat(0f, 12f), DustID.GoldFlame, direction * Main.rand.NextFloat(-1f, 0.5f) + Main.rand.NextVector2Circular(0.8f, 0.8f), 0, default, 1f);
            dust.noGravity = true;
        }

        // A small flare where the javelin hit an enemy.
        public static void HitFlare(Vector2 point)
        {
            if (Main.dedServ)
                return;
            FlareParticleSet set = new FlareParticleSet(new GladiusFlareStyle());
            set.Add(point, Color.Lerp(Color.White, GladiusTuning.Tint, 0.8f));
            DetachedFlares.Hand(set);
        }

        // The tip highlight: GladiusJavelinHighlight.png has the javelin sprite's canvas and layout and is drawn exactly over it. tick is 0 on the
        // tick the javelin shoots out (full opacity); from there it grows about the TIP (so the glow stays on the tip) while fading to nothing.
        // A null texture (the PNG is missing) draws nothing.
        public static void DrawTipHighlight(Texture2D art, Vector2 tip, Vector2 direction, float javelinScale, int tick, bool upright)
        {
            if (Main.dedServ || art == null || tick < 0)
                return;

            float t = tick / (float)Math.Max(1, GladiusTuning.HighlightTicks);
            if (t >= 1f)
                return;
            float opacity = (1f - (float)Math.Pow(t, Math.Max(0.01f, GladiusTuning.HighlightFadePower))) * GladiusTuning.HighlightOpacity;
            if (opacity <= 0f)
                return;

            float grow = 1f - (1f - t) * (1f - t);
            float scale = javelinScale * MathHelper.Lerp(GladiusTuning.HighlightScaleStart, GladiusTuning.HighlightScaleEnd, grow);
            float length = (upright ? art.Height : (float)Math.Sqrt(art.Width * art.Width + art.Height * art.Height)) * scale;
            Vector2 center = tip - direction * (length * 0.45f);   // the tip stays where it is as the art grows
            float rotation = direction.ToRotation() + (upright ? MathHelper.PiOver2 : -(float)Math.Atan2(-art.Height, art.Width));

            Color tint = Color.Lerp(Color.White, GladiusTuning.Tint, GladiusTuning.HighlightTint);
            Color color = GladiusTuning.HighlightAdditive ? new Color(tint.R, tint.G, tint.B, 0) * opacity : tint * opacity;
            Main.EntitySpriteDraw(art, center - Main.screenPosition, null, color, rotation, art.Size() * 0.5f, scale, SpriteEffects.None, 0);
        }
    }
}