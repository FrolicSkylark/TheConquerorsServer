using TheConquerors.Server.Data.Common;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Data.Excel
{
    public record AbilityData : BaseExcel
    {
        public string name { get; set; } = "";
        public AbilityLimitType abilityLimitType { get; set; } = default;
        public uint cooldown { get; set; } = 0;

        public List<AbilityAction> onInit { get; set; } = new();
        public List<AbilityAction> onDeath { get; set; } = new();
        public List<AbilityAction> onTroopSpawn { get; set; } = new();
        public List<AbilityAction> onTick { get; set; } = new();
    }
}