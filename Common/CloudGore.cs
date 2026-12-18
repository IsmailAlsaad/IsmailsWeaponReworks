using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// Shared cloud gore: the vanilla chimney smoke pictures (GoreID.ChimneySmoke1-3, no custom art) as a mod gore, so a weapon can tint it and
    /// give it its own drag, rise, spin, growth and fade. A weapon makes one subclass of this (setting the numbers from its own Tuning) and three
    /// one-line variants of that subclass (Variant 0, 1 and 2), then throws them with Gore.NewGorePerfect. Update returns false: vanilla gore
    /// physics are skipped entirely. The gore starts with gore.alpha 0 (solid) to 255 (invisible) set by the caller and fades by FadePerTick.
    /// Gore only exists on clients, nothing is synced. Used by the Purple Clubberfish pop and the Bat Bat gust.
    /// </summary>
    public abstract class CloudGore : ModGore
    {
        protected abstract int Variant { get; }          // 0, 1 or 2: which of the three chimney smoke pictures

        protected abstract float Drag { get; }           // the speed is multiplied by this every tick
        protected abstract float Rise { get; }           // upward speed gained per tick
        protected abstract float SpinMax { get; }        // spin per tick (radians), the sign follows the horizontal speed
        protected abstract float GrowPerTick { get; }    // how much the scale grows every tick
        protected abstract int FadePerTick { get; }      // alpha added every tick
        protected abstract float LightInfluence { get; } // 0 = glows at its own color, 1 = dark where the world is dark
        protected abstract Color Tint { get; }           // the vanilla smoke is grey

        public override string Texture => "Terraria/Images/Gore_" + (GoreID.ChimneySmoke1 + Variant);

        public override bool Update(Gore gore)
        {
            gore.position += gore.velocity;
            gore.velocity *= Drag;
            gore.velocity.Y -= Rise;
            gore.rotation += SpinMax * (gore.velocity.X >= 0f ? 1f : -1f);
            gore.scale += GrowPerTick;
            gore.alpha += FadePerTick;
            if (gore.alpha >= 255)
                gore.active = false;
            return false;
        }

        // The tint, lit by the world only as much as LightInfluence says; fades out with gore.alpha.
        public override Color? GetAlpha(Gore gore, Color lightColor)
        {
            float opacity = Math.Max(0f, (255 - gore.alpha) / 255f);
            Color lit = Color.Lerp(Color.White, lightColor, LightInfluence);
            Color tint = Tint;
            return new Color((int)(tint.R * lit.R / 255f * opacity), (int)(tint.G * lit.G / 255f * opacity), (int)(tint.B * lit.B / 255f * opacity), (int)(255 * opacity));
        }
    }
}