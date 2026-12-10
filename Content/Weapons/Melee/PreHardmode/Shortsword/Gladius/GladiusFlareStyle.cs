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

    /// <summary>The flare on the javelin's tip: grows from zero over its whole life and fades out at the end while still expanding.</summary>
    public class GladiusTipFlareStyle : GladiusFlareStyle
    {
        public override float PeakScale => GladiusTuning.TipFlarePeakScale;
        public override float FadeStart => GladiusTuning.TipFlareFadeStart;
        public override float GrowPower => GladiusTuning.TipFlareGrowPower;
        public override float SpinMin => GladiusTuning.TipFlareSpinMin;
        public override float SpinMax => GladiusTuning.TipFlareSpinMax;
    }
}