using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>
    /// The reed's air puff: the vanilla cloud dust that hits blocks and spreads along them (platforms let it through). Client only.
    /// </summary>
    public class BreathingReedAirDust : ModDust
    {
        public override string Texture => null; // the vanilla dust sheet

        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.frame = new Rectangle(DustID.Cloud * 10 % 1000, DustID.Cloud * 10 / 1000 * 30 + Main.rand.Next(3) * 10, 8, 8);
        }

        public override bool Update(Dust dust)
        {
            Vector2 corner = dust.position - new Vector2(4f);
            Vector2 moved = Collision.TileCollision(corner, dust.velocity, 8, 8, true, true);
            dust.position += moved;

            // A blocked axis hands its speed to the other one, so the air splashes along walls and floors.
            Vector2 velocity = dust.velocity;
            float deflect = BreathingReedTuning.DustDeflect;
            if (moved.X != velocity.X)
            {
                float side = Math.Abs(velocity.Y) > 0.3f ? Math.Sign(velocity.Y) : (Main.rand.NextBool() ? 1f : -1f);
                velocity.Y += side * Math.Abs(velocity.X) * deflect;
                velocity.X = 0f;
            }
            if (moved.Y != dust.velocity.Y)
            {
                float side = Math.Abs(velocity.X) > 0.3f ? Math.Sign(velocity.X) : (Main.rand.NextBool() ? 1f : -1f);
                velocity.X += side * Math.Abs(velocity.Y) * deflect;
                velocity.Y = 0f;
            }

            dust.velocity = velocity * BreathingReedTuning.DustDrag;
            dust.rotation += dust.velocity.X * 0.05f;
            dust.scale -= BreathingReedTuning.DustShrink;
            if (dust.scale < 0.35f)
                dust.active = false;
            return false;
        }
    }
}