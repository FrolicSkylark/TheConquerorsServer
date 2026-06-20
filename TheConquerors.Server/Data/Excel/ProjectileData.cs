using System.Collections.Generic;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Excel
{
    public record ProjectileData : BaseExcel
    {
        public string name { get; set; } = "";
        public float speed { get; set; }
        public TerrainType terrainType { get; set; }
        public List<TerrainType> targetType { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; }
    }
}