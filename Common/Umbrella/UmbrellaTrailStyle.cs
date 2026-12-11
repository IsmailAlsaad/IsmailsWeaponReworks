using System;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Common.Umbrella
{
    /// <summary>The streak behind a deflected projectile or a flying tombstone.</summary>
    public class UmbrellaTrailStyle : PixelTrailStyle
    {
        readonly UmbrellaTuning tune;

        public UmbrellaTrailStyle(UmbrellaTuning tune)
        {
            this.tune = tune;
        }

        public override int LifeTicks => Math.Max(1, tune.TrailLifeTicks);
        public override float GetWidth(int layer, float age) => tune.TrailWidth * (1f - age);
        public override Color GetColor(int layer, float age) => tune.TrailColor * (0.8f * (1f - age));
    }
}