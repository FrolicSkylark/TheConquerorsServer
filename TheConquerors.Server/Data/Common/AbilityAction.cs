using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Data.Common
{
    public record AbilityAction
    {
        public AbilityType abilityType { get; set; } = default;
        public List<Condition> conditions { get; set; } = new();

        // GameEnd
        public TargetGroupType loser { get; set; } = default;

        // AddResource
        public PlayerPropType resourceType { get; set; } = default;
        public uint addAmount { get; set; } = 0;

        // SpawnTroop
        public uint troopID { get; set; } = 0;
        public uint spawnAmount { get; set; } = 0;
    }
}