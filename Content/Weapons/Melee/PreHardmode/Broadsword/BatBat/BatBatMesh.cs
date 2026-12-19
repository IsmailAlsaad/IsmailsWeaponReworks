using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// Owns the Bat Bat's bent-sprite mesh (BatBat.png, the vanilla item sprite until it exists; the drawing itself is Common/BentSpriteMesh)
    /// and disposes it when the mod unloads.
    /// </summary>
    public class BatBatMesh : ModSystem
    {
        static readonly BentSpriteMesh mesh = new BentSpriteMesh(
            "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/BatBat/BatBat", "BatBat.png", ItemID.BatBat);

        /// <summary>Length of the art along its diagonal, in texture pixels.</summary>
        public static float SpineLength => mesh.SpineLength;

        /// <summary>See BentSpriteMesh.Draw.</summary>
        public static void Draw(Vector2[] spine, int count, float scale, float mirror) => mesh.Draw(spine, count, scale, mirror);

        public override void Unload() => mesh.Dispose();
    }
}