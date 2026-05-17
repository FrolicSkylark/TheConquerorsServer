public record AreaData(
    int id,
    string name,
    float speed,
    float damage,
    TerrainType terrainType,
    List<TerrainType> targetType,
    TargetGroupType targetGroupType,
    AreaType areaType
);