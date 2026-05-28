using Google.Protobuf;
using LiteNetLib;
using LiteNetLib.Utils;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Network;

public class GameServer
{
    private readonly EventBasedNetListener listener;
    private readonly NetManager server;
    private readonly Dictionary<NetPeer, GameSession> sessions = new();
    private readonly PacketRouter packetRouter = new();
    private readonly Dictionary<int, World> worlds = new();

    public static uint nextPlayerId = 0;

    public GameServer(int port)
    {
        listener = new EventBasedNetListener();
        server = new NetManager(listener);

        listener.ConnectionRequestEvent += request => request.AcceptIfKey("TheConquerorsKey");

        listener.PeerConnectedEvent += peer =>
        {
            sessions[peer] = new GameSession(peer);
            Console.WriteLine($"Client connected: {peer.Address}");
        };

        listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
        {
            try
            {
                byte[] bytes = reader.GetRemainingBytes();
                BasePacket packet = BasePacket.FromBytes(bytes);
                GameSession session = getSessionByPeer(peer);
                if (session == null) return;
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
            sessions.Remove(peer);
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

    private void SendPacket<T>(GameSession session, T proto) where T : IMessage
    {
        if (session == null) return;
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

    private GameSession getSessionByPeer(NetPeer peer)
    {
        return sessions[peer];
    }
}