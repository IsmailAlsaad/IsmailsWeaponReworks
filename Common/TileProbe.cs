using Microsoft.Xna.Framework;
using System;
using Terraria;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>Small world probes that more than one weapon needs. Extracted from PhasebladePlantedProjectile when the Blade of Grass needed the same ground search.</summary>
    public static class TileProbe
    {
        // The first solid tile (or platform) below the point (x, fromY), looking down 'distance' pixels: false when there is none.
        public static bool FindTileBelow(float x, float fromY, float distance, out Vector2 ground)
        {
            return FindTileBelow(x, fromY, distance, float.MinValue, out ground);
        }

        // The same, but top-solid tiles (platforms, tables) that lie entirely above 'topSolidFromY' are passed through. A thrown blade gives the
        // height of the cursor it was aimed at.
        public static bool FindTileBelow(float x, float fromY, float distance, float topSolidFromY, out Vector2 ground)
        {
            for (float y = fromY; y <= fromY + distance; y += 2f)
            {
                int tileX = (int)(x / 16f);
                int tileY = (int)(y / 16f);
                if (!WorldGen.InWorld(tileX, tileY, 10))
                    break;
                Tile tile = Main.tile[tileX, tileY];
                if (tile.HasTile && !tile.IsActuated && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]))
                {
                    if (Main.tileSolidTop[tile.TileType] && (tileY + 1) * 16f <= topSolidFromY)
                        continue;
                    ground = new Vector2(x, y);
                    return true;
                }
            }
            ground = default;
            return false;
        }

        // The first wall (a solid tile that is not top-solid) going sideways from 'from' by 'distance' pixels (negative = left). False when 'from'
        // is already inside one, so something stuck in a block does not bounce back and forth.
        public static bool FindWall(Vector2 from, float distance, out Vector2 contact)
        {
            contact = default;
            int side = Math.Sign(distance);
            for (float d = 0f; d <= Math.Abs(distance); d += 2f)
            {
                Vector2 point = from + new Vector2(side * d, 0f);
                int tileX = (int)(point.X / 16f);
                int tileY = (int)(point.Y / 16f);
                if (!WorldGen.InWorld(tileX, tileY, 10))
                    return false;
                Tile tile = Main.tile[tileX, tileY];
                if (tile.HasTile && !tile.IsActuated && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
                {
                    contact = point;
                    return d > 0f;
                }
            }
            return false;
        }
    }
}