using IsmailsWeaponReworks.Common;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>A wind streak of the gust: a thin additive line (the shared LineParticle art) that runs along the aim, stretching with its speed and fading as it slows.</summary>
    public class BatBatGustStreakStyle : SparkStyle
    {
        public override float Length => BatBatTuning.StreakLength;
        public override float Thickness => BatBatTuning.StreakThickness;
        public override int LifeTicks => BatBatTuning.StreakLifeTicks;
        public override float Drag => BatBatTuning.StreakDrag;
        public override float Opacity => BatBatTuning.StreakOpacity;
        public override bool Stretch => true;
        public override float StretchPerSpeed => BatBatTuning.StreakStretchPerSpeed;
    }
}