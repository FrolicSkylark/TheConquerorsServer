using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;
using TheConquerors.Server.Data.Common;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.Entity;

public class AIController
{
    public readonly GameWorld world;
    public readonly WorldPlayer player;
    public readonly AIData aiData;
    public uint hostControllerId = 0;

    public ulong tickCount = 0;

    public AIController(GameWorld world, WorldPlayer player, uint aiId)
    {
        this.world = world;
        this.player = player;
        this.aiData = GameData.AIDataMap[aiId];

        foreach (InitialResources resource in aiData.initialResources)
        {
            player.resourceController.AddResource(resource.resourceType, resource.value);
        }

        ExecuteEventActions(aiData.onInit);
        Console.WriteLine($"[AI] Initialized AI ({aiData.name}) controllerId={player.controllerId} teamId={player.teamId}");
    }

    public void Reassign()
    {
        // Gets any player's controller id in the world's player list
        WorldPlayer? hostPlayer = world.players.Values.FirstOrDefault(p => p.aiController == null && p.isFinishedLoading);

        if (hostPlayer == null)
        {
            hostControllerId = 0;
            //Console.WriteLine($"[AI] No available host player for AI controllerId={player.controllerId}");
            return;
        }

        hostControllerId = hostPlayer.controllerId;

        AIClientStateNotify notify = new AIClientStateNotify
        {
            HostControllerId = hostControllerId,
            AiControllerId = player.controllerId
        };

        Console.WriteLine($"[AI] Assigned host controllerId={hostControllerId} for ai controllerId={player.controllerId}");

        world.SendAll(notify, true);
    }

    public void OnTick()
    {
        tickCount++;
        if (ServerDebugConstants.IS_AI_ENABLED) ExecuteEventActions(aiData.onTick);
    }

    private bool CheckAllConditions(List<Condition> conditions)
    {
        if (conditions == null || conditions.Count == 0) return true;

        foreach (Condition condition in conditions)
        {
            if (!CheckCondition(condition)) return false;
        }
        return true;
    }

    private bool CheckCondition(Condition condition)
    {
        switch (condition.conditionType)
        {
            case ConditionType.GET_AI_TICK_OFFSET:
                {
                    if (condition.paramList.Count == 0) return false;
                    uint interval = condition.paramList[0];
                    if (interval == 0) return false;
                    return tickCount % interval == 0; // Every 100 is 1s in the params array
                }

            default:
                return false;
        }
    }

    private void ExecuteEventActions(List<AIAction> actions)
    {
        foreach (AIAction action in actions)
        {
            if (!CheckAllConditions(action.conditions)) continue;
            ExecuteAction(action);
        }
    }

    private void ExecuteAction(AIAction action)
    {
        switch (action.actionType)
        {
            case ActionType.SPAWN_BUILDING:
                AIHandler.ExecuteSpawnBuilding(this, action);
                break;

            case ActionType.TRAIN_TROOP:
                AIHandler.ExecuteTrainTroop(this, action);
                break;

            case ActionType.MOVE_TROOP:
                AIHandler.ExecuteMoveTroop(this, action);
                break;
        }
    }
}