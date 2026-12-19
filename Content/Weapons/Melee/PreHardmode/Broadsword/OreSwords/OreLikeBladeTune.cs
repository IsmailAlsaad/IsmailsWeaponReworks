using IsmailsWeaponReworks.Common.ChargedBlade;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords
{
    /// <summary>
    /// "Swings like the ore broadswords", for a sword that is not an ore sword (the Bee Keeper, the Starfury): every number is the ore swords' (that is,
    /// the wooden swords': OreSwordBladeTune), and every property is virtual, so the weapon's own tune overrides only what stays its own (its
    /// swing speed, its blade size, its trail). Properties forward live, so hot reload still works. Add a line here only when IChargedBladeTuning
    /// gets a new member (and the same line to OreSwordBladeTune).
    /// </summary>
    public class OreLikeBladeTune : IChargedBladeTuning
    {
        readonly OreSwordBladeTune inner;

        // 'itemType' is the sword whose sprite the blade length is measured from (unless the weapon overrides BladeLength).
        public OreLikeBladeTune(int itemType)
        {
            inner = new OreSwordBladeTune(itemType);
        }

        public virtual float BladeLength => inner.BladeLength;
        public virtual float ReadyArmDeg => inner.ReadyArmDeg;
        public virtual float ReadyTiltDeg => inner.ReadyTiltDeg;
        public virtual float SwingLowDeg => inner.SwingLowDeg;
        public virtual float SwingHighDeg => inner.SwingHighDeg;
        public virtual float TiltLowDeg => inner.TiltLowDeg;
        public virtual float TiltHighDeg => inner.TiltHighDeg;
        public virtual int ChainAnticipateTicks => inner.ChainAnticipateTicks;
        public virtual int AnticipateTicks => inner.AnticipateTicks;
        public virtual float ChainAnticipateDeg => inner.ChainAnticipateDeg;
        public virtual float AnticipateDeg => inner.AnticipateDeg;
        public virtual int SwingTicks => inner.SwingTicks;
        public virtual int RecoverTicks => inner.RecoverTicks;
        public virtual float SwingEasePower => inner.SwingEasePower;
        public virtual float OvershootDeg => inner.OvershootDeg;
        public virtual float AnticipateTiltDeg => inner.AnticipateTiltDeg;
        public virtual float SwordScale => inner.SwordScale;
        public virtual float ChargedAt => inner.ChargedAt;
        public virtual float ChargeSyncStep => inner.ChargeSyncStep;
        public virtual float ChargeShowEase => inner.ChargeShowEase;
        public virtual float OutlineFade => inner.OutlineFade;
        public virtual int IdleBobTicks => inner.IdleBobTicks;
        public virtual float IdleBobDeg => inner.IdleBobDeg;
        public virtual float IdleEase => inner.IdleEase;
        public virtual float StabBlendOut => inner.StabBlendOut;
        public virtual float SparkleChance => inner.SparkleChance;
        public virtual int FlashTicks => inner.FlashTicks;
        public virtual int StabBufferTicks => inner.StabBufferTicks;
        public virtual int StabTurnTicks => inner.StabTurnTicks;
        public virtual int StabAimTicks => inner.StabAimTicks;
        public virtual int StabPlungeTicks => inner.StabPlungeTicks;
        public virtual float StabArmDeg => inner.StabArmDeg;
        public virtual float StabChestOffsetY => inner.StabChestOffsetY;
        public virtual float StabAimDistance => inner.StabAimDistance;
        public virtual float StabDepth => inner.StabDepth;
        public virtual float StabShake => inner.StabShake;
        public virtual int StabHoldTicks => inner.StabHoldTicks;
        public virtual float StabHitShake => inner.StabHitShake;
        public virtual float MaxSpeedScale => inner.MaxSpeedScale;
        public virtual float SpeedCurvePower => inner.SpeedCurvePower;
        public virtual float AttackSpeedInfluence => inner.AttackSpeedInfluence;
        public virtual float MinSpeed => inner.MinSpeed;
        public virtual float MaxSpeed => inner.MaxSpeed;
        public virtual int TrailSamplesPerTick => OreSwordTuning.TrailSamplesPerTick;
        public virtual float TrailLagTicks => OreSwordTuning.TrailLagTicks;
        public virtual float TrailOuter => OreSwordTuning.TrailOuter;
        public virtual float TrailInnerLow => OreSwordTuning.TrailInnerLow;
        public virtual float TrailInnerHigh => OreSwordTuning.TrailInnerHigh;
        public virtual float TrailExpandBy => OreSwordTuning.TrailExpandBy;
        public virtual int SweepHitSteps => inner.SweepHitSteps;
        public virtual float HitLengthScale => inner.HitLengthScale;
        public virtual float HitWidth => inner.HitWidth;
        public virtual float DamageMultiplier => inner.DamageMultiplier;
        public virtual float KnockbackMultiplier => inner.KnockbackMultiplier;
        public virtual float HitShake => OreSwordTuning.HitShake;
        public virtual float ChargePerHit => inner.ChargePerHit;
        public virtual float GripOffset => inner.GripOffset;
        public virtual float GlowMaxAlpha => inner.GlowMaxAlpha;
        public virtual Color OutlineColor => inner.OutlineColor;
        public virtual float GlowScale => inner.GlowScale;
        public virtual int OutlinePulseTicks => inner.OutlinePulseTicks;
        public virtual float OutlineMin => inner.OutlineMin;
        public virtual float OutlineMax => inner.OutlineMax;
        public virtual float OutlineWidth => inner.OutlineWidth;
        public virtual Color OutlineCoreColor => inner.OutlineCoreColor;
        public virtual Color CoreColor => inner.CoreColor;
        public virtual bool ShowBladeDebug => inner.ShowBladeDebug;
    }
}
