using LiteNetLib;
using LiteNetLib.Utils;
using TheConquerors.Server.Game;
using TheConquerors.Shared;

namespace TheConquerors.Server.Networking;

public class GameServer {
    private readonly EventBasedNetListener _listener;
    private readonly NetManager _server;
    private readonly Dictionary<NetPeer, ClientSession> _sessions = new();
    private readonly PacketRouter _packetRouter;
    private readonly World _world = new();

    public GameServer(int port) {
        _listener = new EventBasedNetListener();
        _server = new NetManager(_listener);
        _packetRouter = new PacketRouter(_sessions, _world);

        _listener.ConnectionRequestEvent += request =>
        {
            request.AcceptIfKey("TheConquerorsKey");
        };

        _listener.PeerConnectedEvent += peer =>
        {
            _sessions[peer] = new ClientSession(peer);
            Console.WriteLine($"Client connected: {peer.EndPoint}");
        };

        _listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
        {
            try
            {
                var bytes = reader.GetRemainingBytes();
                var packet = NetPacket.FromBytes(bytes, bytes.Length);
                _packetRouter.HandlePacket(peer, packet, SendPacket);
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

        _listener.PeerDisconnectedEvent += (peer, info) =>
        {
            _sessions.Remove(peer);
            Console.WriteLine($"Client disconnected: {peer.EndPoint}, reason={info.Reason}");
        };

        _server.Start(port);
    }

    public void Start()
    {
        Console.WriteLine("GameServer started.");
    }

    public void Poll()
    {
        _server.PollEvents();
    }

    public void Stop()
    {
        _server.Stop();
    }

    private void SendPacket(NetPeer peer, NetPacket packet, DeliveryMethod method)
    {
        var writer = new NetDataWriter();
        writer.Put(packet.ToBytes());
        peer.Send(writer, method);
    }
}
