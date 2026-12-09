using IsmailsWeaponReworks.Common;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>The flare that shines on the ground before the javelin stabs up.</summary>
    public class GladiusFlareStyle : FlareParticleStyle
    {
        public override string AssetPath => "IsmailsWeaponReworks/Assets/Effects/SmallFlare";
        public override int LifeTicks => GladiusTuning.FlareLifeTicks;
        public override float PeakScale => GladiusTuning.FlarePeakScale;
        public override float GrowFraction => GladiusTuning.FlareGrowFraction;
        public override float SpinMin => GladiusTuning.FlareSpinMin;
        public override float SpinMax => GladiusTuning.FlareSpinMax;
        public override float Opacity => GladiusTuning.FlareOpacity;
        public override float Light => GladiusTuning.FlareLight;
        public override int MaxParticles => GladiusTuning.FlareMax;
    }
}