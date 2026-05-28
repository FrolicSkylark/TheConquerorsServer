using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Excel;

public record TroopData
{
    public int id { get; init; }
    public string name { get; init; } = "";
    public float hp { get; init; }
    public float cost { get; init; }
    public float speed { get; init; }
    public float damage { get; init; }
    public TerrainType terrainType { get; init; }
    public List<TerrainType> targetType { get; init; } = new();
    public TargetGroupType targetGroupType { get; init; }
}