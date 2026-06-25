using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;
using TheConquerors.Server.Data.Common;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.Entity;

public class AIUtils
{
    public static Building? FindSpawnerForTroop(AIController ai, uint troopId)
    {
        foreach (BaseEntity entity in ai.world.entities.Values)
        {
            if (entity is not Building building) continue;
            if (building.controllerID != ai.player.controllerId) continue;
            if (building.buildingData.spawnables.Contains(troopId)) return building;
        }
        return null;
    }
}