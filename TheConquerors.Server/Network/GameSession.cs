using LiteNetLib;
using TheConquerors.Server.Game.Player;

namespace TheConquerors.Server.Network;

public class GameSession
{
    public NetPeer peer { get; }
    public uint seqId = 0;
    public PlayerData player = new();

    public GameSession(NetPeer peer)
    {
        this.peer = peer;
    }
}