using TheConquerors.Shared.Network;
using TheConquerors.Server.Game.Enum;

public class ResourceController
{
    public WorldPlayer player;
    private Dictionary<PlayerPropType, uint> currentResources = new();

    public ResourceController(WorldPlayer player)
    {
        this.player = player;
        currentResources[PlayerPropType.Coin] = ServerGameConstants.INITIAL_COIN;
    }

    public bool IsCanAfford(PlayerPropType type, uint amount)
    {
        if (currentResources[type] >= amount) return true;
        else return false;
    }

    public void AddResource(PlayerPropType type, uint amount)
    {
        currentResources[type] += amount;
        SyncWithClient();
    }

    public bool SpendResource(PlayerPropType type, uint amount)
    {
        if (!IsCanAfford(type, amount)) return false;
        currentResources[type] -= amount;
        SyncWithClient();
        return true;
    }

    public void SyncWithClient()
    {
        PlayerDataNotify proto = new PlayerDataNotify { ControllerId = player.controllerId };
        foreach (PlayerPropType type in currentResources.Keys)
        {
            proto.PlayerPropMap.Add((uint)type, currentResources[type]);
        }
        player.SendPacket(proto);
    }
}