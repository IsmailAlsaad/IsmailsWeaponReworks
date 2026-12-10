using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>
    /// Counts the Gladius stabs that hit and, on every 10th, calls up the ground javelin under the enemy that was hit. Owner's client only
    /// (GladiusThrustProjectile calls CountStab from OnHitNPC, which only the owner runs); the javelin it spawns is a normal synced projectile.
    /// The count is not saved. If there is no ground within reach of the enemy (a flyer high up) nothing spawns and the count stays ready for
    /// the next hit that has ground below it.
    /// </summary>
    public class GladiusPlayer : ModPlayer
    {
        public int Stabs;

        public void CountStab(NPC target, Projectile stab)
        {
            Stabs++;
            if (Stabs < GladiusTuning.StabsPerJavelin)
                return;
            if (!TileProbe.FindTileBelow(target.Center.X, target.Bottom.Y - 1f, GladiusTuning.MaxGroundDistance, out Vector2 ground))
                return;

            ground.Y = (float)Math.Floor(ground.Y / 16f) * 16f;   // the top of that tile: the surface the javelin comes out of
            Stabs = 0;
            int damage = Math.Max(1, (int)(stab.damage * GladiusTuning.JavelinDamageMultiplier));
            float startOffset = 20f; 
            Projectile.NewProjectile(stab.GetSource_FromThis(), ground + new Vector2(1,0) * Main.rand.NextFloat(-startOffset, startOffset), Vector2.Zero, ModContent.ProjectileType<GladiusJavelinProjectile>(), damage, GladiusTuning.JavelinKnockback, Player.whoAmI, Main.rand.Next(10000), 0f, ground.X >= Player.Center.X ? 1f : -1f);
        }
    }
}