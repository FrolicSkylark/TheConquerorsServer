public class Troop : BaseEntity {
    private int troopID { get; } = 0;
    public TroopData troopData { get; }

    public Troop(int controllerID, int teamID, int troopID) : base(controllerID, teamID) {
        this.entityType = EntityType.TROOP;
        this.troopID = troopID;
        this.troopData = GameData.troopDataMap[troopID];
    }
}
