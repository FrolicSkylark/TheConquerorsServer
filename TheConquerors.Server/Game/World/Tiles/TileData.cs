using TheConquerors.Server.Game.Enum;

[System.Serializable]
public class TileData
{
    public char symbol;
    public TerrainType terrainType;
    public bool blockedByBuilding;

    public TileData(char symbol)
    {
        this.symbol = symbol;
        this.terrainType = TerrainTypeExtensions.getTypeByChar(symbol);
        this.blockedByBuilding = false;
    }
}