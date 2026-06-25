using TheConquerors.Shared.Network;
namespace TheConquerors.Server.Data.Excel
{
    public record TroopData : BaseExcel
    {
        public string name { get; set; } = "";
        public float hp { get; set; }
        public uint cost { get; set; }
        public float speed { get; set; }
        public float steeringSpeed { get; set; }
        public float damage { get; set; }
        public float range { get; set; }
        public float attackSpeed { get; set; }
        public float mass { get; set; }
        public float trainingTime { get; set; }
        public uint projectileId { get; set; }
        public Game.Enum.TerrainType terrainType { get; set; }
        public List<Game.Enum.TerrainType> targetType { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; }
    }
}