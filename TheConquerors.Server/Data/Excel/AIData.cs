using TheConquerors.Server.Data.Common;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Excel
{
    public record AIData : BaseExcel
    {
        public string name { get; set; } = "";
        public AIType type { get; set; } = default;
        public List<InitialResources> initialResources { get; set; } = new();
        public List<AIAction> onInit { get; set; } = new();
        public List<AIAction> onTroopSpawn { get; set; } = new();
        public List<AIAction> onTick { get; set; } = new();
    }
}