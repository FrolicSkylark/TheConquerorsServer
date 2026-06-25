using TheConquerors.Shared.Network;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Common
{
    public record Condition
    {
        public ConditionType conditionType { get; set; } = default;
        public List<uint> paramList { get; set; } = new();
    }
}