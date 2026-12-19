using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BeeKeeper
{
    /// <summary>
    /// The Bee Keeper swings like the ore broadswords (OreLikeBladeTune = the shared charged blade's swing, the ore swords' arcs, wrist and idle pose), but
    /// keeps its OWN swing speed (BeeKeeperTuning: AnticipateTicks, SwingTicks, RecoverTicks, SwingEasePower), its blade size, hit line and trail. A swing that
    /// is chained out of the previous one winds up for AnticipateTicks + RecoverTicks, so a held button swings exactly as often as the old swing did
    /// (wind-up + strike + recover). Every property forwards live, so hot reload works.
    /// </summary>
    public class BeeKeeperBladeTune : OreLikeBladeTune
    {
        public BeeKeeperBladeTune() : base(ItemID.BeeKeeper) { }

        // ---- size ----
        public override float BladeLength => BeeKeeperTuning.BladeLength;
        public override float SwordScale => BeeKeeperTuning.SwordScale;

        // ---- swing speed (the sword's own) ----
        public override int AnticipateTicks => BeeKeeperTuning.AnticipateTicks;
        public override int ChainAnticipateTicks => BeeKeeperTuning.AnticipateTicks + BeeKeeperTuning.RecoverTicks;
        public override int SwingTicks => BeeKeeperTuning.SwingTicks;
        public override int RecoverTicks => BeeKeeperTuning.RecoverTicks;
        public override float SwingEasePower => BeeKeeperTuning.SwingEasePower;

        // ---- hits ----
        public override int SweepHitSteps => BeeKeeperTuning.SweepHitSteps;
        public override float HitLengthScale => BeeKeeperTuning.HitLengthScale;
        public override float HitWidth => BeeKeeperTuning.HitWidth;
        public override float HitShake => BeeKeeperTuning.HitShake / 0.6f; // the shared blade scales the punch by 0.6 without a charge
        public override float DamageMultiplier => 1f;                      // the sword keeps the full damage of the item

        // ---- trail (the old swing measured it from 0.9 of the blade length, so those two fractions keep the look) ----
        public override int TrailSamplesPerTick => BeeKeeperTuning.TrailSamplesPerTick;
        public override float TrailLagTicks => BeeKeeperTuning.TrailLagTicks;
        public override float TrailOuter => BeeKeeperTuning.TrailOuter * 0.9f;
        public override float TrailInnerLow => BeeKeeperTuning.TrailInner * 0.9f;
        public override float TrailInnerHigh => BeeKeeperTuning.TrailInner * 0.9f;
        public override float TrailExpandBy => BeeKeeperTuning.TrailExpandBy;
    }
}
