public class Building : BaseEntity {
    private int buildingID { get; } = 0;
    private BuildingData buildingData;

    public Building(int controllerID, int teamID, int buildingID) : base(controllerID, teamID) {
        this.entityType = EntityType.BUILDING;
        this.buildingID = buildingID;
        this.buildingData = GameData.buildingDataMap[buildingID];
    }
}