using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.World;

namespace TheConquerors.Server.Game.Entity;

public class Area : BaseEntity
{
    public int areaID { get; } = 0;
    public AreaData areaData { get; }

    public Area(int controllerID, int teamID, int areaID) : base(controllerID, teamID)
    {
        this.entityType = EntityType.AREA;
        this.areaID = areaID;
        this.areaData = GameData.areaDataMap[areaID];
    }

    public bool IsInRegion(Position2D pos)
    {
        // TODO: Switch case for each area type

        return true;
    }
}