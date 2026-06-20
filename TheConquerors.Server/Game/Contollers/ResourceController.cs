using TheConquerors.Shared.Network;

public class ResourceController
{
    public WorldPlayer player;
    private Dictionary<TheConquerors.Server.Game.Enum.ResourceType, uint> currentResources = new();

    public ResourceController(WorldPlayer player)
    {
        this.player = player;
        currentResources[TheConquerors.Server.Game.Enum.ResourceType.COIN] = ServerGameConstants.INITIAL_COIN;
    }

    public bool IsCanAfford(TheConquerors.Server.Game.Enum.ResourceType type, uint amount)
    {
        if (currentResources[type] >= amount) return true;
        else return false;
    }

    public void AddResource(TheConquerors.Server.Game.Enum.ResourceType type, uint amount)
    {
        currentResources[type] += amount;
        SyncWithClient();
    }

    public bool SpendResource(TheConquerors.Server.Game.Enum.ResourceType type, uint amount)
    {
        if (!IsCanAfford(type, amount)) return false;
        currentResources[type] -= amount;
        SyncWithClient();
        return true;
    }

    public void SyncWithClient()
    {
        PlayerDataNotify proto = new PlayerDataNotify { ControllerId = player.controllerId };
        foreach (TheConquerors.Server.Game.Enum.ResourceType type in currentResources.Keys)
        {
            proto.PlayerPropMap.Add((uint)type, currentResources[type]);
        }
        player.SendPacket(proto);
    }
}