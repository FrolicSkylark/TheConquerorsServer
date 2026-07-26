using LiteNetLib;
using TheConquerors.Server.Game.Player;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Network;

public class GameSession
{
    public GameServer gameServer;
    public NetPeer? peer { get; }
    public uint seqId = 0;
    public PlayerData playerData; // BY RIGHT PLAYERDATA LOAD FROM DB
    public WorldPlayer? player;
    public ulong lastPingMs;

    public GameSession(GameServer gameServer, NetPeer peer)
    {
        this.gameServer = gameServer;
        this.peer = peer;
        this.playerData = new PlayerData(this);
        this.lastPingMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    private bool IsAI()
    {
        return peer == null;
    }

    public void OnTick()
    {
        ulong elapsedMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - lastPingMs;

        if (ServerDebugConstants.IS_CHECK_TIMEOUT && !IsAI() && elapsedMs > 5000)
        {
            Console.WriteLine($"Player {playerData.playerName} last pinged {elapsedMs}ms ago. Running Timeout Disconnect.");

            gameServer.SendPacket(this, new ServerDisconnectClientNotify());
            if (player != null) player.OnDisconnect();
            gameServer.OnSessionClose(this);
        }
    }
}