using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// The pop's cloud: the vanilla chimney smoke pictures (GoreID.ChimneySmoke1-3, no custom art) as a mod gore so it can be tinted green and
    /// behave the way PurpleClubberfishTuning says (drag, rise, grow, spin, fade). Update returns false: vanilla gore physics are skipped entirely.
    /// Gore only exists on clients, nothing is synced.
    /// </summary>
    public abstract class PurpleClubberfishCloudGore : ModGore
    {
        protected abstract int Variant { get; }

        public override string Texture => "Terraria/Images/Gore_" + (GoreID.ChimneySmoke1 + Variant);

        public override bool Update(Gore gore)
        {
            gore.position += gore.velocity;
            gore.velocity *= PurpleClubberfishTuning.PopCloudDrag;
            gore.velocity.Y -= PurpleClubberfishTuning.PopCloudRise;
            gore.rotation += PurpleClubberfishTuning.PopCloudSpinMax * (gore.velocity.X >= 0f ? 1f : -1f);
            gore.scale += PurpleClubberfishTuning.PopCloudGrowPerTick;
            gore.alpha += PurpleClubberfishTuning.PopCloudFadePerTick;
            if (gore.alpha >= 255)
                gore.active = false;
            return false;
        }

        // The tint, lit by the world only as much as PopCloudLightInfluence says; fades out with gore.alpha.
        public override Color? GetAlpha(Gore gore, Color lightColor)
        {
            float opacity = Math.Max(0f, (255 - gore.alpha) / 255f);
            Color lit = Color.Lerp(Color.White, lightColor, PurpleClubberfishTuning.PopCloudLightInfluence);
            Color tint = PurpleClubberfishTuning.PopCloudColor;
            return new Color((int)(tint.R * lit.R / 255f * opacity), (int)(tint.G * lit.G / 255f * opacity), (int)(tint.B * lit.B / 255f * opacity), (int)(255 * opacity));
        }
    }

    public class PurpleClubberfishCloudGore1 : PurpleClubberfishCloudGore { protected override int Variant => 0; }
    public class PurpleClubberfishCloudGore2 : PurpleClubberfishCloudGore { protected override int Variant => 1; }
    public class PurpleClubberfishCloudGore3 : PurpleClubberfishCloudGore { protected override int Variant => 2; }
}