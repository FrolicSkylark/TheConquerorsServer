using Google.Protobuf;
using LiteNetLib;
using TheConquerors.Server.Game;
using TheConquerors.Shared;
using Game;

namespace TheConquerors.Server.Networking;

public class PacketRouter {
    private readonly Dictionary<NetPeer, ClientSession> _sessions;
    private readonly World _world;
    private uint _nextPlayerId = 1;

    public PacketRouter(Dictionary<NetPeer, ClientSession> sessions, ServerWorld world) {
        _sessions = sessions;
        _world = world;
    }

    public void HandlePacket(NetPeer peer, NetPacket packet, Action<NetPeer, NetPacket, DeliveryMethod> send) {
        if (!_sessions.TryGetValue(peer, out var session))
            return;

        switch (packet.OpCode)
        {
            case PacketOpCodes.PlayerLoginReq:
                HandlePlayerLoginReq(session, packet, send);
                break;

            case PacketOpCodes.CreateSceneReq:
                HandleCreateSceneReq(session, packet, send);
                break;

            case PacketOpCodes.JoinSceneReq:
                HandleJoinSceneReq(session, packet, send);
                break;

            case PacketOpCodes.EnterSceneReadyReq:
                HandleEnterSceneReadyReq(session, packet, send);
                break;

            default:
                Console.WriteLine(\$"Unhandled opcode: {packet.OpCode}");
                break;
        }
    }

    private void HandlePlayerLoginReq(ClientSession session, NetPacket packet, Action<NetPeer, NetPacket, DeliveryMethod> send)
    {
        var req = PlayerLoginReq.Parser.ParseFrom(packet.Payload);

        session.PlayerId = _nextPlayerId++;
        session.PlayerName = req.PlayerName;
        session.IsLoggedIn = true;

        var notify = new PlayerDataNotify
        {
            PlayerId = session.PlayerId
        };
        notify.PlayerPropMap.Add((int)PlayerPropType.Coin, 500);

        send(session.Peer, new NetPacket
        {
            OpCode = PacketOpCodes.PlayerDataNotify,
            RequestId = packet.RequestId,
            Payload = notify.ToByteArray()
        }, DeliveryMethod.ReliableOrdered);

        var rsp = new PlayerLoginRsp
        {
            Retcode = Retcode.Success,
            PlayerId = session.PlayerId
        };

        send(session.Peer, new NetPacket
        {
            OpCode = PacketOpCodes.PlayerLoginRsp,
            RequestId = packet.RequestId,
            Payload = rsp.ToByteArray()
        }, DeliveryMethod.ReliableOrdered);

        Console.WriteLine(\$"Player logged in: {session.PlayerName} ({session.PlayerId})");
    }

    private void HandleCreateSceneReq(ClientSession session, NetPacket packet, Action<NetPeer, NetPacket, DeliveryMethod> send)
    {
        session.WorldId = _world.WorldId;

        var rsp = new CreateSceneRsp
        {
            Retcode = Retcode.Success,
            WorldId = _world.WorldId
        };

        send(session.Peer, new NetPacket
        {
            OpCode = PacketOpCodes.CreateSceneRsp,
            RequestId = packet.RequestId,
            Payload = rsp.ToByteArray()
        }, DeliveryMethod.ReliableOrdered);

        var notify = new PlayerEnterSceneNotify
        {
            WorldId = _world.WorldId
        };

        send(session.Peer, new NetPacket
        {
            OpCode = PacketOpCodes.PlayerEnterSceneNotify,
            RequestId = 0,
            Payload = notify.ToByteArray()
        }, DeliveryMethod.ReliableOrdered);
    }

    private void HandleJoinSceneReq(ClientSession session, NetPacket packet, Action<NetPeer, NetPacket, DeliveryMethod> send)
    {
        var req = JoinSceneReq.Parser.ParseFrom(packet.Payload);
        session.WorldId = req.WorldId;

        var rsp = new JoinSceneRsp
        {
            Retcode = Retcode.Success,
            WorldId = req.WorldId
        };

        send(session.Peer, new NetPacket
        {
            OpCode = PacketOpCodes.JoinSceneRsp,
            RequestId = packet.RequestId,
            Payload = rsp.ToByteArray()
        }, DeliveryMethod.ReliableOrdered);
    }

    private void HandleEnterSceneReadyReq(ClientSession session, NetPacket packet, Action<NetPeer, NetPacket, DeliveryMethod> send)
    {
        var req = EnterSceneReadyReq.Parser.ParseFrom(packet.Payload);

        var sceneData = new SceneDataNotify
        {
            MapData = _world.MapData
        };

        send(session.Peer, new NetPacket
        {
            OpCode = PacketOpCodes.SceneDataNotify,
            RequestId = packet.RequestId,
            Payload = sceneData.ToByteArray()
        }, DeliveryMethod.ReliableOrdered);

        var appearNotify = new SceneEntityAppearNotify();
        appearNotify.EntityList.AddRange(_world.GetInitialEntities());

        send(session.Peer, new NetPacket
        {
            OpCode = PacketOpCodes.SceneEntityAppearNotify,
            RequestId = 0,
            Payload = appearNotify.ToByteArray()
        }, DeliveryMethod.ReliableOrdered);

        var rsp = new EnterSceneReadyRsp
        {
            Retcode = Retcode.Success,
            WorldId = req.WorldId
        };

        send(session.Peer, new NetPacket
        {
            OpCode = PacketOpCodes.EnterSceneReadyRsp,
            RequestId = packet.RequestId,
            Payload = rsp.ToByteArray()
        }, DeliveryMethod.ReliableOrdered);

        Console.WriteLine(\$"Player {session.PlayerId} entered world {req.WorldId}");
    }
}
