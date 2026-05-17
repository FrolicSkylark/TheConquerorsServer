public class Area : BaseEntity {
    private int areaID { get; } = 0;
    public AreaData areaData { get; }

    public Area(int controllerID, int teamID, int areaID) : base(controllerID, teamID) {
        this.entityType = EntityType.AREA;
        this.areaID = areaID;
        this.areaData = GameData.areaDataMap[areaID];
    }

    bool isInRegion(Position2D pos) {
        // TODO: Switch case for each area type

        return true;
    }
}
