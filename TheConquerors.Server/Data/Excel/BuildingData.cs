using TheConquerors.Shared.Network;
using TheConquerors.Server.Data.Common;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Excel
{
    public record BuildingData : BaseExcel
    {
        public string name { get; set; } = "";
        public BuildingType buildingType { get; set; } = default;
        public float hp { get; set; } = 0f;
        public float range { get; set; } = 0f;
        public uint cost { get; set; } = 0;
        public Game.Enum.TerrainType terrainType { get; set; } = default;
        public int damagePerLevel { get; set; } = 0;
        public List<uint> spawnables { get; set; } = new();
        public List<uint> abilityList { get; set; } = new();
        public int healPerLevel { get; set; } = 0;
        public List<Game.Enum.TerrainType> targetType { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; } = default;
        public TroopType troopType { get; set; } = default;
        public int maxCapIncreasePerLevel { get; set; } = 0;
        public List<int> dimensions { get; set; } = new();
        public PlacementRequirementsData placementRequirements { get; set; } = new();
        public bool isPlayerCannotBuild { get; set; } = false;
        public string prefabPath { get; set; } = "Prefabs/Default";
    }
}