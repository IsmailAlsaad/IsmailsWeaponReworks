using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.WoodenSwords;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.StylishScissors
{
    /// <summary>
    /// The one-half swing's numbers: the wooden and ore swords' swing and idle pose, with the scissors' own length, damage and knockback
    /// (the sprite is gripped by its origin, so no grip offset).
    /// </summary>
    public class StylishScissorsBladeTune : IChargedBladeTuning
    {
        readonly WoodenSwordBladeTune inner;

        public StylishScissorsBladeTune(int itemType)
        {
            inner = new WoodenSwordBladeTune(itemType);
        }

        public float BladeLength => StylishScissorsTuning.BladeLength;
        public float ReadyArmDeg => inner.ReadyArmDeg;
        public float ReadyTiltDeg => inner.ReadyTiltDeg;
        public float SwingLowDeg => inner.SwingLowDeg;
        public float SwingHighDeg => inner.SwingHighDeg;
        public float TiltLowDeg => inner.TiltLowDeg;
        public float TiltHighDeg => inner.TiltHighDeg;
        public int ChainAnticipateTicks => inner.ChainAnticipateTicks;
        public int AnticipateTicks => inner.AnticipateTicks;
        public float ChainAnticipateDeg => inner.ChainAnticipateDeg;
        public float AnticipateDeg => inner.AnticipateDeg;
        public int SwingTicks => inner.SwingTicks;
        public int RecoverTicks => inner.RecoverTicks;
        public float SwingEasePower => inner.SwingEasePower;
        public float OvershootDeg => inner.OvershootDeg;
        public float AnticipateTiltDeg => inner.AnticipateTiltDeg;
        public float SwordScale => inner.SwordScale;
        public float ChargedAt => inner.ChargedAt;
        public float ChargeSyncStep => inner.ChargeSyncStep;
        public float ChargeShowEase => inner.ChargeShowEase;
        public float OutlineFade => inner.OutlineFade;
        public int IdleBobTicks => inner.IdleBobTicks;
        public float IdleBobDeg => inner.IdleBobDeg;
        public float IdleEase => inner.IdleEase;
        public float StabBlendOut => inner.StabBlendOut;
        public float SparkleChance => inner.SparkleChance;
        public int FlashTicks => inner.FlashTicks;
        public int StabBufferTicks => inner.StabBufferTicks;
        public int StabTurnTicks => inner.StabTurnTicks;
        public int StabAimTicks => inner.StabAimTicks;
        public int StabPlungeTicks => inner.StabPlungeTicks;
        public float StabArmDeg => inner.StabArmDeg;
        public float StabChestOffsetY => inner.StabChestOffsetY;
        public float StabAimDistance => inner.StabAimDistance;
        public float StabDepth => inner.StabDepth;
        public float StabShake => inner.StabShake;
        public int StabHoldTicks => inner.StabHoldTicks;
        public float StabHitShake => inner.StabHitShake;
        public float MaxSpeedScale => inner.MaxSpeedScale;
        public float SpeedCurvePower => inner.SpeedCurvePower;
        public float AttackSpeedInfluence => inner.AttackSpeedInfluence;
        public float MinSpeed => inner.MinSpeed;
        public float MaxSpeed => inner.MaxSpeed;
        public int TrailSamplesPerTick => OreSwordTuning.TrailSamplesPerTick;
        public float TrailLagTicks => OreSwordTuning.TrailLagTicks;
        public float TrailOuter => OreSwordTuning.TrailOuter;
        public float TrailInnerLow => OreSwordTuning.TrailInnerLow;
        public float TrailInnerHigh => OreSwordTuning.TrailInnerHigh;
        public float TrailExpandBy => OreSwordTuning.TrailExpandBy;
        public int SweepHitSteps => inner.SweepHitSteps;
        public float HitLengthScale => inner.HitLengthScale;
        public float HitWidth => inner.HitWidth;
        public float DamageMultiplier => StylishScissorsTuning.SwingDamageMultiplier;
        public float KnockbackMultiplier => StylishScissorsTuning.SwingKnockbackMultiplier;
        public float HitShake => OreSwordTuning.HitShake;
        public float ChargePerHit => inner.ChargePerHit;
        public float GripOffset => 0f;
        public float GlowMaxAlpha => inner.GlowMaxAlpha;
        public Color OutlineColor => inner.OutlineColor;
        public float GlowScale => inner.GlowScale;
        public int OutlinePulseTicks => inner.OutlinePulseTicks;
        public float OutlineMin => inner.OutlineMin;
        public float OutlineMax => inner.OutlineMax;
        public float OutlineWidth => inner.OutlineWidth;
        public Color OutlineCoreColor => inner.OutlineCoreColor;
        public Color CoreColor => inner.CoreColor;
        public bool ShowBladeDebug => inner.ShowBladeDebug;
    }
}
