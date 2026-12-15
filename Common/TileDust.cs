using System;
using System.Reflection;
using Terraria;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// The dust a tile makes when it is hit (dirt dust for dirt, stone dust for stone, grass, ice, snow, a modded tile's own), so debris thrown
    /// off a surface matches it. It asks the game's own WorldGen.KillTile_MakeTileDust (private, found by reflection once), notes the type of the dust
    /// that appeared and removes it again. If the method cannot be found or fails, TypeOf returns false so the caller can use a fallback dust.
    /// Client only, never synced. Also holds the solid-tile test the Purple Clubberfish uses (no platforms, no actuated tiles).
    /// </summary>
    public static class TileDust
    {
        static MethodInfo make;
        static bool unavailable;

        public static bool IsSolid(int x, int y)
        {
            if (!WorldGen.InWorld(x, y, 10))
                return false;
            Tile tile = Main.tile[x, y];
            return tile.HasTile && !tile.IsActuated && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType];
        }

        public static bool TypeOf(int i, int j, out int dustType)
        {
            dustType = 0;
            if (Main.dedServ || unavailable || !WorldGen.InWorld(i, j, 1))
                return false;
            try
            {
                if (make == null)
                {
                    make = typeof(WorldGen).GetMethod("KillTile_MakeTileDust", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(int), typeof(int), typeof(Tile) }, null);
                    if (make == null)
                    {
                        unavailable = true;
                        return false;
                    }
                }
                Dust[] dusts = Main.dust;
                bool[] was = new bool[dusts.Length];
                for (int k = 0; k < dusts.Length; k++)
                    was[k] = dusts[k].active;
                make.Invoke(null, new object[] { i, j, Main.tile[i, j] });
                bool found = false;
                for (int k = 0; k < dusts.Length; k++)
                {
                    if (was[k] || !dusts[k].active)
                        continue;
                    if (!found)
                        dustType = dusts[k].type;
                    found = true;
                    dusts[k].active = false; // only a probe: the caller spawns its own dust
                }
                return found;
            }
            catch (Exception)
            {
                unavailable = true;
                return false;
            }
        }
    }
}