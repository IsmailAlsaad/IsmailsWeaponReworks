using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.FruitcakeChakram
{
    /// <summary>Hands the Fruitcake Chakram's numbers (FruitcakeChakramTuning) to the shared LatchingChakramProjectile.</summary>
    public class FruitcakeChakramTune : IChakramTuning
    {
        public int HitCooldownTicks => FruitcakeChakramTuning.HitCooldownTicks;
        public float ThrowSpeed => FruitcakeChakramTuning.ThrowSpeed;
        public float BrakeDistance => FruitcakeChakramTuning.BrakeDistance;
        public float BrakeMinSpeed => FruitcakeChakramTuning.BrakeMinSpeed;
        public float ReturnAcceleration => FruitcakeChakramTuning.ReturnAcceleration;
        public float ReturnDrag => FruitcakeChakramTuning.ReturnDrag;
        public float ReturnMaxSpeed => FruitcakeChakramTuning.ReturnMaxSpeed;
        public float CatchDistance => FruitcakeChakramTuning.CatchDistance;
        public int FlightMaxTicks => FruitcakeChakramTuning.FlightMaxTicks;
        public float SpinSpeed => FruitcakeChakramTuning.SpinSpeed;
        public int BurstFirstDelayTicks => FruitcakeChakramTuning.BurstFirstDelayTicks;
        public int BurstIntervalTicks => FruitcakeChakramTuning.BurstIntervalTicks;
        public int LatchTicks => FruitcakeChakramTuning.LatchTicks;
        public int ShredIntervalTicks => FruitcakeChakramTuning.ShredIntervalTicks;
        public float ShredDamageMultiplier => FruitcakeChakramTuning.ShredDamageMultiplier;
        public float LatchSpinMaxMultiplier => FruitcakeChakramTuning.LatchSpinMaxMultiplier;
        public int ExplosionCount => FruitcakeChakramTuning.ExplosionCount;
        public int ExplosionSecondDelayTicks => FruitcakeChakramTuning.ExplosionSecondDelayTicks;
        public int AfterimageTicks => FruitcakeChakramTuning.AfterimageTicks;
        public Color GlowColor => FruitcakeChakramTuning.GlowColor;
    }
}