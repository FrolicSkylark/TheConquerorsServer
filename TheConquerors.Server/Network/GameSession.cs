using LiteNetLib;
using TheConquerors.Server.Game.Player;
using TheConquerors.Server.Game.World;

namespace TheConquerors.Server.Network;

public class GameSession
{
    public GameServer gameServer;
    public NetPeer? peer { get; }
    public uint seqId = 0;
    public PlayerData playerData; // BY RIGHT PLAYERDATA LOAD FROM DB
    public WorldPlayer? player;

    public GameSession(GameServer gameServer, NetPeer peer)
    {
        this.gameServer = gameServer;
        this.peer = peer;
        this.playerData = new PlayerData(this);
    }
}