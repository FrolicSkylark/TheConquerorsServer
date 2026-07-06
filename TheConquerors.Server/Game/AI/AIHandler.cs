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

        List<uint> troopIds = entities
            .Where(e => e is Troop)
            .Select(e => e.entityID)
            .ToList();

        if (troopIds.Count == 0) return;

        // UPDATE THIS COORD TO CHANGE FINAL LOCATION
        Position2D anchorPoint = new Position2D(15f, -5f);

        SceneEntityMoveNotify req = new SceneEntityMoveNotify
        {
            LastMoveTime = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            AnchorPos = anchorPoint.ToProtoVector()
        };

        foreach (uint entityId in troopIds)
        {
            BaseEntity? entity = ai.world.getEntityById(entityId);
            if (entity == null) continue;

            req.SelectedEntityList.Add(entityId);
            req.EntityPositionMap[entityId] = entity.pos.ToProtoVector();
        }

        SceneEntityMoveNotify? notify = ai.world.BuildValidatedMoveNotify(ai.player.controllerId, req);
        if (notify == null) return;

        ai.world.SendAll(notify, false);

        Console.WriteLine($"[AI] Rebroadcast move for ai controllerId={ai.player.controllerId}, troopCount={notify.SelectedEntityList.Count}");
    }
}