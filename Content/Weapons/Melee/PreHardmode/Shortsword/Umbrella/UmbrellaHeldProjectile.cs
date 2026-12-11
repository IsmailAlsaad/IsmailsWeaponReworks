using IsmailsWeaponReworks.Common.Umbrella;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Umbrella
{
    /// <summary>The held Umbrella: its sprites and numbers. Everything it does is in UmbrellaProjectile.</summary>
    public class UmbrellaHeldProjectile : UmbrellaProjectile
    {
        const string Folder = "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Shortsword/Umbrella/";

        public static UmbrellaTuning SharedTune { get; } = new UmbrellaTuning();

        public override UmbrellaTuning Tune => SharedTune;
        public override int ItemType => ItemID.Umbrella;
        protected override string ClosedHeadPath => Folder + "ClosedUmbrellaHead";
        protected override string OpenHeadPath => Folder + "OpenUmbrellaHead";
        protected override string BrokenHeadPath => Folder + "BrokenUmbrellaHead";
        protected override string ClosedStickPath => Folder + "UmbrellaStick";
        protected override string OpenStickPath => Folder + "UmbrellaStick";
    }
}