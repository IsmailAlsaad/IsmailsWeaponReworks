using IsmailsWeaponReworks.Common.Umbrella;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.TragicUmbrella
{
    /// <summary>The held Tragic Umbrella: its sprites (the stick changes too) and numbers.</summary>
    public class TragicUmbrellaHeldProjectile : UmbrellaProjectile
    {
        const string Folder = "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Shortsword/TragicUmbrella/";

        public static TragicUmbrellaTuning SharedTune { get; } = new TragicUmbrellaTuning();

        public override UmbrellaTuning Tune => SharedTune;
        public override int ItemType => ItemID.TragicUmbrella;
        protected override string ClosedHeadPath => Folder + "ClosedTragicUmbrellaHead";
        protected override string OpenHeadPath => Folder + "OpenTragicUmbrellaHead";
        protected override string BrokenHeadPath => Folder + "BrokenTragicUmbrellaHead";
        protected override string ClosedStickPath => Folder + "ClosedTragicUmbrellaStick";
        protected override string OpenStickPath => Folder + "OpenTragicUmbrellaStick";
    }
}