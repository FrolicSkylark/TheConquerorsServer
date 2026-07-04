using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Data.Excel
{
    public record ProjectileData : BaseExcel
    {
        public string name { get; set; } = "";
        public float speed { get; set; }
        public float damage { get; set; }
        public float range { get; set; }
        public Game.Enum.TerrainType terrainType { get; set; }
        public List<TerrainType> targetType { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; }
    }
}