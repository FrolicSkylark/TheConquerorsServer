using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;
using TheConquerors.Server.Data.Common;
using TheConquerors.Server.Game.Entity;

public class AIHandler
{
    public static void ExecuteSpawnBuilding(AIController ai, AIAction action)
    {
        var req = new PlaceBuildingReq
        {
            BuildingId = action.buildingId,
            Pos = new Vector2
            {
                X = ai.player.pos.x + action.offsetX,
                Y = ai.player.pos.y + action.offsetY
            }
        };

        ai.world.server.HandleLocalPacket(ai.player.playerData.session, req);
    }

    public static void ExecuteTrainTroop(AIController ai, AIAction action)
    {
        Building? spawner = AIUtils.FindSpawnerForTroop(ai, action.troopId);
        if (spawner == null) return;

        var req = new TrainTroopReq
        {
            BuildingEntityId = spawner.entityID,
            TroopId = action.troopId,
            TroopCount = action.troopCount
        };

        ai.world.server.HandleLocalPacket(ai.player.playerData.session, req);
    }

    public static void ExecuteMoveTroop(AIController ai, AIAction action)
    {
        List<BaseEntity> entities = ai.world.getPlayerEntities(ai.player.controllerId);

        // TODO: Hardcode anchor point
        Position2D anchorPoint = new Position2D(15f, -5f);

        List<uint> entityIds = entities.Select(e => e.entityID).ToList();

        // TODO: Send fake SceneEntityMoveReq
        ai.world.AssignMoveTargets(ai.player, entityIds, anchorPoint);
    }
}