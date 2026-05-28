using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Excel;

public record AreaData
{
    public int id { get; init; } = 0;
    public string name { get; init; } = "";
    public AreaType areaType { get; init; } = default;
    public float speed { get; init; } = 0f;
    public float damage { get; init; } = 0f;
    public TerrainType terrainType { get; init; } = default;
    public List<TerrainType> targetType { get; init; } = new();
    public TargetGroupType targetGroupType { get; init; } = default;
}