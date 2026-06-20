using System;
using System.Collections.Generic;

namespace TheConquerors.Server.Game.Enum
{
    public enum TerrainType
    {
        INVALID = 0,
        LAND = 1,
        SEA = 2,
        AIR = 3
    }

    public static class TerrainTypeExtensions
    {
        public static List<TerrainType> getValidPositions(this TerrainType type)
        {
            return type switch
            {
                TerrainType.LAND => new List<TerrainType> { TerrainType.LAND },
                TerrainType.SEA => new List<TerrainType> { TerrainType.SEA },
                TerrainType.AIR => new List<TerrainType> { TerrainType.LAND, TerrainType.SEA, TerrainType.AIR },
                TerrainType.INVALID => new(),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        public static bool isValidPosition(this TerrainType type, TileData tile)
        {
            return type.getValidPositions().Contains(tile.terrainType);
        }

        public static TerrainType getTypeByChar(char symbol)
        {
            return symbol switch
            {
                'G' => TerrainType.LAND,
                'S' => TerrainType.LAND,
                'W' => TerrainType.SEA,
                'A' => TerrainType.AIR,
                '.' => TerrainType.INVALID,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}