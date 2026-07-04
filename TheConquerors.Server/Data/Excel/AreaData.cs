using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Data.Excel
{
    public record AreaData : BaseExcel
    {
        public string name { get; set; } = "";
        public AreaType areaType { get; set; } = default;
        public float speed { get; set; } = 0f;
        public float damage { get; set; } = 0f;
        public float range { get; set; } = 0f;
        public Game.Enum.TerrainType terrainType { get; set; } = default;
        public List<TerrainType> targetType { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; } = default;
    }
}