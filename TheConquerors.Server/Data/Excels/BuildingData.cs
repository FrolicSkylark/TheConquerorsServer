public record BuildingData(
    int id,
    string name,
    BuildingType buildingType,
    float hp,
    float cost,
    TerrainType terrainType,
    List<int> spawnables,
    List<ResourceData> resources,
    int damagePerLevel,
    int healPerLevel,
    int troopId,
    int maxCapIncreasePerLevel
);