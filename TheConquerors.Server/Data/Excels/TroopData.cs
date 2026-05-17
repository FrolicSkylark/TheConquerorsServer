public record TroopData(
    int id,
    string name,
    float hp,
    float cost,
    float speed,
    float damage,
    TerrainType terrainType,
    List<TerrainType> targetType,
    TargetGroupType targetGroupType
);