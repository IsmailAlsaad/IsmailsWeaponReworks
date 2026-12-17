using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.WoodenSwords;
using Microsoft.Xna.Framework;
using System;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// Hands the swing numbers to the shared charged blade (Common/ChargedBlade). The sword has two swings: 'broken' says which set is read (the blade
    /// latches it when a swing begins, so a swing keeps its own numbers even after the sword breaks in the middle of it). Everything that is not a swing
    /// number is the wooden swords' (WoodenSwordBladeTune). Every property forwards live, so hot reload of a number still takes effect. Add a line
    /// here only when IChargedBladeTuning gets a new member.
    /// </summary>
    public class BoneSwordBladeTune : IChargedBladeTuning
    {
        readonly WoodenSwordBladeTune inner;
        readonly Func<bool> broken;

        public BoneSwordBladeTune(int itemType, Func<bool> broken)
        {
            inner = new WoodenSwordBladeTune(itemType);
            this.broken = broken;
        }

        bool B => broken();

        // Hand to tip: the diagonal of IntactBoneSword.png once it exists (the handle's canvas is the same size), otherwise measured from the vanilla item sprite.
        public float BladeLength
        {
            get
            {
                var sprite = BoneSwordSprites.Intact;
                if (sprite != null)
                    return (float)Math.Sqrt(sprite.Width * sprite.Width + sprite.Height * sprite.Height) * WoodenSwordTuning.BladeLengthFactor;
                return inner.BladeLength;
            }
        }

        // ---- the two swings ----
        public float SwingLowDeg => B ? BoneSwordTuning.BrokenSwingLowDeg : BoneSwordTuning.HeavySwingLowDeg;
        public float SwingHighDeg => B ? BoneSwordTuning.BrokenSwingHighDeg : BoneSwordTuning.HeavySwingHighDeg;
        public int ChainAnticipateTicks => B ? BoneSwordTuning.BrokenChainAnticipateTicks : BoneSwordTuning.HeavyChainAnticipateTicks;
        public int AnticipateTicks => B ? BoneSwordTuning.BrokenAnticipateTicks : BoneSwordTuning.HeavyAnticipateTicks;
        public float ChainAnticipateDeg => B ? BoneSwordTuning.BrokenChainAnticipateDeg : BoneSwordTuning.HeavyChainAnticipateDeg;
        public float AnticipateDeg => B ? BoneSwordTuning.BrokenAnticipateDeg : BoneSwordTuning.HeavyAnticipateDeg;
        public int SwingTicks => B ? BoneSwordTuning.BrokenSwingTicks : BoneSwordTuning.HeavySwingTicks;
        public int RecoverTicks => B ? BoneSwordTuning.BrokenRecoverTicks : BoneSwordTuning.HeavyRecoverTicks;
        public float SwingEasePower => B ? BoneSwordTuning.BrokenSwingEasePower : BoneSwordTuning.HeavySwingEasePower;
        public float OvershootDeg => B ? BoneSwordTuning.BrokenOvershootDeg : BoneSwordTuning.HeavyOvershootDeg;
        public float AnticipateTiltDeg => B ? BoneSwordTuning.BrokenAnticipateTiltDeg : BoneSwordTuning.HeavyAnticipateTiltDeg;
        public float TrailLagTicks => B ? BoneSwordTuning.BrokenTrailLagTicks : BoneSwordTuning.HeavyTrailLagTicks;
        public float TrailOuter => B ? BoneSwordTuning.BrokenTrailOuter : BoneSwordTuning.HeavyTrailOuter;
        public float TrailInnerLow => B ? BoneSwordTuning.BrokenTrailInnerLow : BoneSwordTuning.HeavyTrailInnerLow;
        public float TrailExpandBy => B ? BoneSwordTuning.BrokenTrailExpandBy : BoneSwordTuning.HeavyTrailExpandBy;
        public float HitLengthScale => B ? BoneSwordTuning.BrokenHitLengthScale : BoneSwordTuning.HeavyHitLengthScale;
        public float HitWidth => B ? BoneSwordTuning.BrokenHitWidth : BoneSwordTuning.HeavyHitWidth;
        public float DamageMultiplier => B ? BoneSwordTuning.BrokenDamageMultiplier : BoneSwordTuning.HeavyDamageMultiplier;
        public float KnockbackMultiplier => B ? BoneSwordTuning.BrokenKnockbackMultiplier : BoneSwordTuning.HeavyKnockbackMultiplier;
        public float HitShake => B ? BoneSwordTuning.BrokenHitShake : BoneSwordTuning.HeavyHitShake;
        public float GripOffset => BoneSwordTuning.GripOffset;

        // ---- the same for both (the wooden swords' numbers) ----
        public float ReadyArmDeg => inner.ReadyArmDeg;
        public float ReadyTiltDeg => inner.ReadyTiltDeg;
        public float TiltLowDeg => inner.TiltLowDeg;
        public float TiltHighDeg => inner.TiltHighDeg;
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
        public int TrailSamplesPerTick => inner.TrailSamplesPerTick;
        public float TrailInnerHigh => inner.TrailInnerHigh;
        public int SweepHitSteps => B ? BoneSwordTuning.BrokenSweepHitSteps : BoneSwordTuning.HeavySweepHitSteps;
        public float ChargePerHit => inner.ChargePerHit;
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