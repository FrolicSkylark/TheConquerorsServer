using TheConquerors.Server.Data.Common;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Excel;

public record BuildingData
{
    public int id { get; init; } = 0;
    public string name { get; init; } = "";
    public BuildingType buildingType { get; init; } = default;
    public float hp { get; init; } = 0f;
    public float cost { get; init; } = 0f;
    public TerrainType terrainType { get; init; } = default;
    public int damagePerLevel { get; init; } = 0;
    public List<int> spawnables { get; init; } = new();
    public List<ResourceData> resources { get; init; } = new();
    public int healPerLevel { get; init; } = 0;
    public List<TerrainType> targetType { get; init; } = new();
    public TargetGroupType targetGroupType { get; init; } = default;
    public TroopType troopType { get; init; } = default;
    public int maxCapIncreasePerLevel { get; init; } = 0;
}