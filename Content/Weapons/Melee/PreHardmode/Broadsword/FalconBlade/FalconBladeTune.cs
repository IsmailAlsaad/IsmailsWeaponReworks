using IsmailsWeaponReworks.Common.ChargedBlade;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.WoodenSwords;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.FalconBlade
{
    /// <summary>
    /// Hands the numbers to the shared charged blade: the swing and hit line are FalconBladeTuning's, the unused trail / charge / stab /
    /// outline knobs are the wooden swords'. Every property forwards live (hot reload).
    /// </summary>
    public class FalconBladeTune : IChargedBladeTuning
    {
        // Hand to tip: the diagonal of the item sprite.
        public float BladeLength
        {
            get
            {
                var asset = TextureAssets.Item[ItemID.FalconBlade];
                if (asset == null || !asset.IsLoaded)
                    return FalconBladeTuning.BladeLengthFallback;
                return asset.Value.Size().Length() * FalconBladeTuning.BladeLengthFactor;
            }
        }
        public float ReadyArmDeg => FalconBladeTuning.ReadyArmDeg;
        public float ReadyTiltDeg => FalconBladeTuning.ReadyTiltDeg;
        public float SwingLowDeg => FalconBladeTuning.SwingLowDeg;
        public float SwingHighDeg => FalconBladeTuning.SwingHighDeg;
        public float TiltLowDeg => FalconBladeTuning.TiltLowDeg;
        public float TiltHighDeg => FalconBladeTuning.TiltHighDeg;
        public int ChainAnticipateTicks => FalconBladeTuning.ChainAnticipateTicks;
        public int AnticipateTicks => FalconBladeTuning.AnticipateTicks;
        public float ChainAnticipateDeg => FalconBladeTuning.ChainAnticipateDeg;
        public float AnticipateDeg => FalconBladeTuning.AnticipateDeg;
        public int SwingTicks => FalconBladeTuning.SwingTicks;
        public int RecoverTicks => FalconBladeTuning.RecoverTicks;
        public float SwingEasePower => FalconBladeTuning.SwingEasePower;
        public float OvershootDeg => FalconBladeTuning.OvershootDeg;
        public float AnticipateTiltDeg => FalconBladeTuning.AnticipateTiltDeg;
        public float SwordScale => FalconBladeTuning.SwordScale;
        public float ChargedAt => WoodenSwordTuning.ChargedAt;
        public float ChargeSyncStep => WoodenSwordTuning.ChargeSyncStep;
        public float ChargeShowEase => WoodenSwordTuning.ChargeShowEase;
        public float OutlineFade => WoodenSwordTuning.OutlineFade;
        public int IdleBobTicks => WoodenSwordTuning.IdleBobTicks;
        public float IdleBobDeg => WoodenSwordTuning.IdleBobDeg;
        public float IdleEase => WoodenSwordTuning.IdleEase;
        public float StabBlendOut => WoodenSwordTuning.StabBlendOut;
        public float SparkleChance => WoodenSwordTuning.SparkleChance;
        public int FlashTicks => WoodenSwordTuning.FlashTicks;
        public int StabBufferTicks => WoodenSwordTuning.StabBufferTicks;
        public int StabTurnTicks => WoodenSwordTuning.StabTurnTicks;
        public int StabAimTicks => WoodenSwordTuning.StabAimTicks;
        public int StabPlungeTicks => WoodenSwordTuning.StabPlungeTicks;
        public float StabArmDeg => WoodenSwordTuning.StabArmDeg;
        public float StabChestOffsetY => WoodenSwordTuning.StabChestOffsetY;
        public float StabAimDistance => WoodenSwordTuning.StabAimDistance;
        public float StabDepth => WoodenSwordTuning.StabDepth;
        public float StabShake => WoodenSwordTuning.StabShake;
        public int StabHoldTicks => WoodenSwordTuning.StabHoldTicks;
        public float StabHitShake => WoodenSwordTuning.StabHitShake;
        public float MaxSpeedScale => WoodenSwordTuning.MaxSpeedScale;
        public float SpeedCurvePower => WoodenSwordTuning.SpeedCurvePower;
        public float AttackSpeedInfluence => FalconBladeTuning.AttackSpeedInfluence;
        public float MinSpeed => FalconBladeTuning.MinSpeed;
        public float MaxSpeed => FalconBladeTuning.MaxSpeed;
        public int TrailSamplesPerTick => WoodenSwordTuning.TrailSamplesPerTick;
        public float TrailLagTicks => WoodenSwordTuning.TrailLagTicks;
        public float TrailOuter => WoodenSwordTuning.TrailOuter;
        public float TrailInnerLow => WoodenSwordTuning.TrailInnerLow;
        public float TrailInnerHigh => WoodenSwordTuning.TrailInnerHigh;
        public float TrailExpandBy => WoodenSwordTuning.TrailExpandBy;
        public int SweepHitSteps => FalconBladeTuning.SweepHitSteps;
        public float HitLengthScale => FalconBladeTuning.HitLengthScale;
        public float HitWidth => FalconBladeTuning.HitWidth;
        public float DamageMultiplier => FalconBladeTuning.SwingDamageMultiplier;
        public float KnockbackMultiplier => FalconBladeTuning.SwingKnockbackMultiplier;
        public float HitShake => FalconBladeTuning.HitShake;
        public float ChargePerHit => WoodenSwordTuning.ChargePerHit;
        public float GripOffset => FalconBladeTuning.GripOffset;
        public float GlowMaxAlpha => WoodenSwordTuning.GlowMaxAlpha;
        public Color OutlineColor => WoodenSwordTuning.OutlineColor;
        public float GlowScale => WoodenSwordTuning.GlowScale;
        public int OutlinePulseTicks => WoodenSwordTuning.OutlinePulseTicks;
        public float OutlineMin => WoodenSwordTuning.OutlineMin;
        public float OutlineMax => WoodenSwordTuning.OutlineMax;
        public float OutlineWidth => WoodenSwordTuning.OutlineWidth;
        public Color OutlineCoreColor => WoodenSwordTuning.OutlineCoreColor;
        public Color CoreColor => WoodenSwordTuning.CoreColor;
        public bool ShowBladeDebug => FalconBladeTuning.ShowHitboxDebug;
    }
}