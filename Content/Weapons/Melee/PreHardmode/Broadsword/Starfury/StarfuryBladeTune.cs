using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.OreSwords;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Starfury
{
    /// <summary>
    /// The Starfury swings like the ore broadswords (OreLikeBladeTune = the shared charged blade's swing, the ore swords' arcs, wrist and idle pose), but
    /// keeps its OWN swing speed (StarfuryTuning: AnticipateTicks, SwingTicks, RecoverTicks, SwingEasePower), its blade size, hit line and trail. A swing that
    /// is chained out of the previous one winds up for AnticipateTicks + RecoverTicks, so a held button swings exactly as often as the old swing did
    /// (wind-up + strike + recover). The sword has no stab; its charge (blade hits, StarfuryPlayer.ChargeHits) is shown through the blade's charge
    /// (hits / MaxHits) and only strengthens the trail and the halo. Every property forwards live, so hot reload works.
    /// </summary>
    public class StarfuryBladeTune : OreLikeBladeTune
    {
        public StarfuryBladeTune() : base(ItemID.Starfury) { }

        // ---- size ----
        public override float BladeLength => StarfuryTuning.BladeLength;
        public override float SwordScale => StarfuryTuning.SwordScale;

        // ---- swing speed (the sword's own) ----
        public override int AnticipateTicks => StarfuryTuning.AnticipateTicks;
        public override int ChainAnticipateTicks => StarfuryTuning.AnticipateTicks + StarfuryTuning.RecoverTicks;
        public override int SwingTicks => StarfuryTuning.SwingTicks;
        public override int RecoverTicks => StarfuryTuning.RecoverTicks;
        public override float SwingEasePower => StarfuryTuning.SwingEasePower;

        // ---- hits ----
        public override int SweepHitSteps => StarfuryTuning.SweepHitSteps;
        public override float DamageMultiplier => 1f; // the sword keeps the full damage of the item

        // ---- trail ----
        public override int TrailSamplesPerTick => StarfuryTuning.TrailSamplesPerTick;
        public override float TrailLagTicks => StarfuryTuning.TrailLagTicks;
        public override float TrailOuter => StarfuryTuning.TrailOuter;
        public override float TrailInnerLow => StarfuryTuning.TrailInnerLow * StarfuryTuning.TrailOuter;
        public override float TrailInnerHigh => StarfuryTuning.TrailInnerHigh * StarfuryTuning.TrailOuter;
        public override float TrailExpandBy => StarfuryTuning.TrailExpandBy;
    }
}
