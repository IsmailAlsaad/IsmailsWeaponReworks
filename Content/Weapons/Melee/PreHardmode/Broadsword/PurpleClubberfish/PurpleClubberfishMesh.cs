using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// Owns the Purple Clubberfish's bent-sprite mesh (ClosedMouthClubberFish.png, the vanilla item sprite until it exists; the drawing
    /// itself is Common/BentSpriteMesh) and disposes it when the mod unloads. The open-mouth mesh joins it in C2.
    /// </summary>
    public class PurpleClubberfishMesh : ModSystem
    {
        static readonly BentSpriteMesh closed = new BentSpriteMesh(
            "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/PurpleClubberfish/ClosedMouthClubberFish", "ClosedMouthClubberFish.png", ItemID.PurpleClubberfish);

        /// <summary>Length of the art along its diagonal, in texture pixels.</summary>
        public static float SpineLength => closed.SpineLength;

        /// <summary>See BentSpriteMesh.Draw.</summary>
        public static void Draw(Vector2[] spine, int count, float scale, float mirror) => closed.Draw(spine, count, scale, mirror);

        public override void Unload() => closed.Dispose();
    }
}