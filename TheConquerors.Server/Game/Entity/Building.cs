using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Game.Entity;

public class Building : BaseEntity {
    private int buildingID { get; } = 0;
    private BuildingData buildingData;

    public Building(int controllerID, int teamID, int buildingID) : base(controllerID, teamID) {
        this.entityType = EntityType.BUILDING;
        this.buildingID = buildingID;
        this.buildingData = GameData.buildingDataMap[buildingID];
    }
}