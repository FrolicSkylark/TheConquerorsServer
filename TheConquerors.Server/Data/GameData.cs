using System.Collections.Generic;
using TheConquerors.Server.Data.Excel;

namespace TheConquerors.Server.Data
{
    public class GameData
    {
        public static Dictionary<uint, AIData> AIDataMap = new Dictionary<uint, AIData>();
        public static Dictionary<uint, AbilityData> abilityDataMap = new Dictionary<uint, AbilityData>();
        public static Dictionary<uint, AreaData> areaDataMap = new Dictionary<uint, AreaData>();
        public static Dictionary<uint, BuildingData> buildingDataMap = new Dictionary<uint, BuildingData>();
        public static Dictionary<uint, MapData> mapDataMap = new Dictionary<uint, MapData>();
        public static Dictionary<uint, ProjectileData> projectileDataMap = new Dictionary<uint, ProjectileData>();
        public static Dictionary<uint, TroopData> troopDataMap = new Dictionary<uint, TroopData>();
    }
}