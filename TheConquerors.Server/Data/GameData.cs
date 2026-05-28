using TheConquerors.Server.Data.Excel;

namespace TheConquerors.Server.Data;

public class GameData
{
    public static Dictionary<int, AreaData> areaDataMap = new Dictionary<int, AreaData>();
    public static Dictionary<int, BuildingData> buildingDataMap = new Dictionary<int, BuildingData>();
    public static Dictionary<int, ProjectileData> projectileDataMap = new Dictionary<int, ProjectileData>();
    public static Dictionary<int, TroopData> troopDataMap = new Dictionary<int, TroopData>();
}