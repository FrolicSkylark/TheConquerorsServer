using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Google.Protobuf;
using LiteNetLib;
using LiteNetLib.Utils;
using TheConquerors.Server.Game.Player;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Network;

public class GameServer
{
    private readonly EventBasedNetListener listener;
    private readonly NetManager server;
    private readonly PacketRouter packetRouter = new();
    private readonly Dictionary<NetPeer, GameSession> sessions = new();
    //private readonly Dictionary<uint, PlayerData> players = new();
    private readonly Dictionary<uint, GameWorld> worlds = new();

    private static uint nextWorldId = 0;
    public static uint nextPlayerId = 0;

    public GameServer(int port)
    {
        listener = new EventBasedNetListener();
        server = new NetManager(listener);

        listener.ConnectionRequestEvent += request => request.AcceptIfKey("TheConquerorsKey");

        listener.PeerConnectedEvent += peer =>
        {
            // New client connected, create a new GameSession
            sessions[peer] = new GameSession(this, peer);
            Console.WriteLine($"Client connected: {peer.Address}");
        };

        listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
        {
            try
            {
                byte[] bytes = reader.GetRemainingBytes();
                BasePacket packet = BasePacket.FromBytes(bytes);

                if (!ServerGameConstants.LOOP_PACKET_SET.Contains(packet.opCode))
                {
                    Console.WriteLine($"\nReceived packet from {peer.Address} opcode={packet.opCode}, seq={packet.seqId}");
                }

                GameSession session = GetSessionByPeer(peer);
                if (session == null)
                {
                    Console.WriteLine("Session is null for peer");
                    return;
                }
                packetRouter.HandlePacket(session, packet, SendPacket);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Receive error: {ex}");
            }
            finally
            {
                reader.Recycle();
            }
        };

        listener.PeerDisconnectedEvent += (peer, info) =>
        {
            if (sessions.TryGetValue(peer, out var session))
            {
                var player = session.player;
                if (player?.gameWorld != null) player.gameWorld.RemovePlayer(player);
                OnSessionClose(session);
            }

            Console.WriteLine($"Client disconnected: {peer.Address}, reason={info.Reason}");
        };

        server.Start(port);
        Console.WriteLine("GameServer started.");
    }

    public void Poll()
    {
        server.PollEvents();
    }

    public void Stop()
    {
        server.Stop();
    }

    public void OnTick()
    {
        foreach (var session in sessions.Values)
        {
            session.OnTick();
        }

        foreach (var world in worlds.Values)
        {
            world.OnTick();
        }
    }

    public void OnSessionClose(GameSession session)
    {
        if (session.peer == null) return;
        sessions.Remove(session.peer);
    }

    public GameWorld? GetWorldById(uint worldId)
    {
        return worlds.TryGetValue(worldId, out var world) ? world : null;
    }

    public uint GetNextWorldId()
    {
        return ++nextWorldId;
    }

    private GameSession GetSessionByPeer(NetPeer peer)
    {
        return sessions[peer];
    }

    public GameSession CreateLocalSession()
    {
        return new GameSession(this, null);
    }

    public GameWorld CreateWorld(uint worldId, uint mapId, GameModeType mode, uint aiId)
    {
        if (worlds.ContainsKey(worldId)) return null;
        GameWorld world = new GameWorld(this, worldId, mapId, mode, aiId);
        worlds[worldId] = world;
        return world;
    }

    public void RemoveWorld(uint worldId)
    {
        worlds.Remove(worldId);
    }

    public void HandleLocalPacket<T>(GameSession session, T proto) where T : IMessage
    {
        bool succ = Enum.TryParse(proto.GetType().Name, out PacketOpCodes opCode);
        if (!succ)
        {
            Console.WriteLine($"{proto.GetType().Name} is not found in PacketOpCode!");
            return;
        }

        BasePacket packet = new BasePacket(++session.seqId, opCode, proto.ToByteArray());
        packetRouter.HandlePacket(session, packet, SendPacket);
    }

    public void SendPacket<T>(GameSession session, T proto) where T : IMessage
    {
        if (session == null) return;
        if (session.peer == null) return; // Local AI session, no network sent
        NetDataWriter writer = new NetDataWriter();
        bool succ = Enum.TryParse(proto.GetType().Name, out PacketOpCodes opCode);
        if (!succ)
        {
            Console.WriteLine($"{proto.GetType().Name} is not found in PacketOpCode!");
            return;
        }

        BasePacket packet = new BasePacket(++session.seqId, opCode, proto.ToByteArray());
        writer.Put(packet.ToBytes());
        session.peer.Send(writer, DeliveryMethod.ReliableOrdered);
    }
}