using TheConquerors.Shared.Network;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Common
{
    public record AIAction
    {
        public ActionType actionType { get; set; } = default;
        public List<Condition> conditions { get; set; } = new();

        // SPAWN_BUILDING
        public uint buildingId { get; set; } = 0;
        public float offsetX { get; set; } = 0;
        public float offsetY { get; set; } = 0;

        // TRAIN_TROOP
        public uint troopId { get; set; } = 0;
        public uint troopCount { get; set; } = 0;

        // MOVE_TROOP
        public TargetGroupType targetType { get; set; } = default;
    }
}