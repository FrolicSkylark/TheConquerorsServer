using Google.Protobuf;
using TheConquerors.Server.Game.Player;
using TheConquerors.Server.Game.World;
using TheConquerors.Server.Network;
using TheConquerors.Shared.Network;

public class WorldPlayer
{
    public GameWorld gameWorld;
    public PlayerData playerData;
    public Position2D pos = Position2D.ZERO;
    public ResourceController resourceController;
    public uint controllerId;
    public uint teamId;
    public AIController? aiController;
    public bool isFinishedLoading;
    public ulong lastPingMs;

    public WorldPlayer(GameWorld gameWorld, PlayerData playerData, uint controllerId, uint teamId)
    {
        this.gameWorld = gameWorld;
        this.playerData = playerData;
        this.controllerId = controllerId;
        this.teamId = teamId;
        this.resourceController = new ResourceController(this);
        this.lastPingMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public void SendPacket<T>(T proto) where T : IMessage
    {
        GameSession session = playerData.session;
        if (session == null) return;
        session.gameServer.SendPacket(session, proto);
    }

    public uint GetPlayerId()
    {
        return playerData.playerId;
    }

    public void OnTick()
    {
        if (aiController != null) aiController.OnTick();

        ulong nowMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        ulong elapsedMs = nowMs - lastPingMs;

        if (aiController == null && elapsedMs > 5000)
        {
            Console.WriteLine($"Player {playerData.playerName} last pinged {elapsedMs}ms ago. Running Timeout Disconnect.");
            OnDisconnect();
        }
    }

    public void OnDisconnect()
    {
        // Save to DB if any

        // Relinquish AI rights
        // aiController.reassign();

        gameWorld.RemovePlayer(this);
    }
    public WorldPlayerInfo ToWorldPlayerInfo()
    {
        return new WorldPlayerInfo
        {
            ControllerId = controllerId,
            Pos = pos.ToProtoVector(),
            Name = playerData.playerName,
            TeamId = teamId
        };
    }
}