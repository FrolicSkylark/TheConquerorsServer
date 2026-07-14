using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Data.Common
{
    public record PlacementRequirementsData
    {
        public List<EntityType> types { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; } = default;
        public uint radius { get; set; } = 0;
    }
}