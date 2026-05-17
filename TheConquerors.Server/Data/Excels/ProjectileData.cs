public record ProjectileData(
    int id,
    string name,
    float speed,
    TerrainType terrainType,
    List<TerrainType> targetType,
    TargetGroupType targetGroupType
);