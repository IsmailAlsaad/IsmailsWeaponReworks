using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// Owns the Purple Clubberfish's bent-sprite mesh (ClosedMouthClubberFish.png, the vanilla item sprite until it exists; the drawing
    /// itself is Common/BentSpriteMesh) and disposes it when the mod unloads. The open-mouth mesh (OpenMouthClubberFish.png) and the bubble texture (CursedBubble.png) live here too.
    /// </summary>
    public class PurpleClubberfishMesh : ModSystem
    {
        static readonly BentSpriteMesh closed = new BentSpriteMesh(
            "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/PurpleClubberfish/ClosedMouthClubberFish", "ClosedMouthClubberFish.png", ItemID.PurpleClubberfish);

        /// <summary>Length of the art along its diagonal, in texture pixels.</summary>
        public static float SpineLength => closed.SpineLength;

        static readonly BentSpriteMesh open = new BentSpriteMesh(
            "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/PurpleClubberfish/OpenMouthClubberFish", "OpenMouthClubberFish.png", ItemID.PurpleClubberfish);

        static readonly PremultipliedTexture bubble = new PremultipliedTexture(
            "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/PurpleClubberfish/CursedBubble", "CursedBubble.png");

        /// <summary>See BentSpriteMesh.Draw. mouthOpen picks OpenMouthClubberFish.png (the burp) instead of ClosedMouthClubberFish.png.</summary>
        public static void Draw(Vector2[] spine, int count, float scale, float mirror, bool mouthOpen = false)
        {
            if (mouthOpen)
                open.Draw(spine, count, scale, mirror);
            else
                closed.Draw(spine, count, scale, mirror);
        }

        /// <summary>CursedBubble.png, or null while it does not exist (the bubble then draws a vanilla bubble).</summary>
        public static Microsoft.Xna.Framework.Graphics.Texture2D Bubble() => bubble.Texture();

        public override void Unload()
        {
            closed.Dispose();
            open.Dispose();
            bubble.Dispose();
        }
    }
}