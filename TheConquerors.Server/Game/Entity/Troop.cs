using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Game.Entity;

public class Troop : BaseEntity {
    public int troopID { get; } = 0;
    public TroopData troopData { get; }

    public Troop(int controllerID, int teamID, int troopID) : base(controllerID, teamID) {
        this.entityType = EntityType.TROOP;
        this.troopID = troopID;
        this.troopData = GameData.troopDataMap[troopID];
    }
}
