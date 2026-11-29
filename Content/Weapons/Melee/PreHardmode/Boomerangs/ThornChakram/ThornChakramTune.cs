using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.ThornChakram
{
    /// <summary>Hands the Thorn Chakram's numbers (ThornChakramTuning) to the shared LatchingChakramProjectile.</summary>
    public class ThornChakramTune : IChakramTuning
    {
        public int HitCooldownTicks => ThornChakramTuning.HitCooldownTicks;
        public float ThrowSpeed => ThornChakramTuning.ThrowSpeed;
        public float BrakeDistance => ThornChakramTuning.BrakeDistance;
        public float BrakeMinSpeed => ThornChakramTuning.BrakeMinSpeed;
        public float ReturnAcceleration => ThornChakramTuning.ReturnAcceleration;
        public float ReturnDrag => ThornChakramTuning.ReturnDrag;
        public float ReturnMaxSpeed => ThornChakramTuning.ReturnMaxSpeed;
        public float CatchDistance => ThornChakramTuning.CatchDistance;
        public int FlightMaxTicks => ThornChakramTuning.FlightMaxTicks;
        public float SpinSpeed => ThornChakramTuning.SpinSpeed;
        public int BurstFirstDelayTicks => ThornChakramTuning.BurstFirstDelayTicks;
        public int BurstIntervalTicks => ThornChakramTuning.BurstIntervalTicks;
        public int LatchTicks => ThornChakramTuning.LatchTicks;
        public int ShredIntervalTicks => ThornChakramTuning.ShredIntervalTicks;
        public float ShredDamageMultiplier => ThornChakramTuning.ShredDamageMultiplier;
        public float LatchSpinMaxMultiplier => ThornChakramTuning.LatchSpinMaxMultiplier;
        public int ExplosionCount => ThornChakramTuning.ExplosionCount;
        public int ExplosionSecondDelayTicks => ThornChakramTuning.ExplosionSecondDelayTicks;
        public int AfterimageTicks => ThornChakramTuning.AfterimageTicks;
        public Color GlowColor => ThornChakramTuning.GlowColor;
    }
}