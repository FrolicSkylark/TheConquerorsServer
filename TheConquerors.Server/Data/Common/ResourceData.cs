using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Common
{
    public record ResourceData
    {
        public ResourceType resourceType { get; set; } = default;
        public int amountPerLevel { get; set; } = 0;
    }
}