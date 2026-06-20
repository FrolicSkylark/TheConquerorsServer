using TheConquerors.Server.Game.World;
using TheConquerors.Server.Network;

namespace TheConquerors.Server.Game.Player;

public class PlayerData
{
    public uint playerId;
    public string playerName = "";
    public uint worldId = 0;

    // Transient (Not stored in DB)
    public GameSession session;

    public PlayerData(GameSession session)
    {
        this.session = session;
    }
}