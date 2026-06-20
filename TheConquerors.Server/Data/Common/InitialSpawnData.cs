using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Common
{
    public record InitialSpawnData
    {
        public uint resourceId { get; set; }
        public EntityType entityType { get; set; } = default;
        public int offsetX { get; set; }
        public int offsetY { get; set; }
    }
}