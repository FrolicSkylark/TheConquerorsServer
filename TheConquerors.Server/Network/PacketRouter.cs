using Google.Protobuf;
using TheConquerors.Server.Game.Player;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Network;

public class PacketRouter
{
    public void HandlePacket(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        switch (packet.opCode)
        {
            case PacketOpCodes.PlayerLoginReq: HandlePlayerLoginReq(session, packet, send); break;
            // case PacketOpCodes.CreateSceneReq: HandleCreateSceneReq(session, packet, send); break;
            // case PacketOpCodes.JoinSceneReq: HandleJoinSceneReq(session, packet, send); break;
            // case PacketOpCodes.EnterSceneReadyReq: HandleEnterSceneReadyReq(session, packet, send); break;
            default:
                Console.WriteLine($"Unhandled opcode: {packet.opCode}");
                break;
        }
    }

    private void HandlePlayerLoginReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        PlayerLoginReq req = PlayerLoginReq.Parser.ParseFrom(packet.payload);
        PlayerData player = session.player;
        player.playerId = ++GameServer.nextPlayerId;
        player.playerName = req.PlayerName;
        player.isLoggedIn = true;

        // TODO: To sent permanent resources of the player
        send(session, new PlayerDataNotify { PlayerId = player.playerId });
        send(session, new PlayerLoginRsp { Retcode = Retcode.Success, PlayerId = player.playerId });

        Console.WriteLine($"Player logged in: {player.playerName} ({player.playerId})");
    }

    //     private void HandleCreateSceneReq(GameSession session, BasePacket packet, Action<GameSession, BasePacket, DeliveryMethod> send)
    //     {
    //         session.WorldId = _world.WorldId;

    //         var rsp = new CreateSceneRsp
    //         {
    //             Retcode = Retcode.Success,
    //             WorldId = _world.WorldId
    //         };

    //         send(session.Peer, new BasePacket
    //         {
    //             OpCode = PacketOpCodes.CreateSceneRsp,
    //             RequestId = packet.RequestId,
    //             Payload = rsp.ToByteArray()
    //         }, DeliveryMethod.ReliableOrdered);

    //         var notify = new PlayerEnterSceneNotify
    //         {
    //             WorldId = _world.WorldId
    //         };

    //         send(session.Peer, new BasePacket
    //         {
    //             OpCode = PacketOpCodes.PlayerEnterSceneNotify,
    //             RequestId = 0,
    //             Payload = notify.ToByteArray()
    //         }, DeliveryMethod.ReliableOrdered);
    //     }

    //     private void HandleJoinSceneReq(GameSession session, BasePacket packet, Action<GameSession, BasePacket, DeliveryMethod> send)
    //     {
    //         var req = JoinSceneReq.Parser.ParseFrom(packet.Payload);
    //         session.WorldId = req.WorldId;

    //         var rsp = new JoinSceneRsp
    //         {
    //             Retcode = Retcode.Success,
    //             WorldId = req.WorldId
    //         };

    //         send(session.Peer, new BasePacket
    //         {
    //             OpCode = PacketOpCodes.JoinSceneRsp,
    //             RequestId = packet.RequestId,
    //             Payload = rsp.ToByteArray()
    //         }, DeliveryMethod.ReliableOrdered);
    //     }

    //     private void HandleEnterSceneReadyReq(GameSession session, BasePacket packet, Action<GameSession, BasePacket, DeliveryMethod> send)
    //     {
    //         var req = EnterSceneReadyReq.Parser.ParseFrom(packet.Payload);

    //         var sceneData = new SceneDataNotify
    //         {
    //             MapData = _world.MapData
    //         };

    //         send(session.Peer, new BasePacket
    //         {
    //             OpCode = PacketOpCodes.SceneDataNotify,
    //             RequestId = packet.RequestId,
    //             Payload = sceneData.ToByteArray()
    //         }, DeliveryMethod.ReliableOrdered);

    //         var appearNotify = new SceneEntityAppearNotify();
    //         appearNotify.EntityList.AddRange(_world.GetInitialEntities());

    //         send(session.Peer, new BasePacket
    //         {
    //             OpCode = PacketOpCodes.SceneEntityAppearNotify,
    //             RequestId = 0,
    //             Payload = appearNotify.ToByteArray()
    //         }, DeliveryMethod.ReliableOrdered);

    //         var rsp = new EnterSceneReadyRsp
    //         {
    //             Retcode = Retcode.Success,
    //             WorldId = req.WorldId
    //         };

    //         send(session.Peer, new BasePacket
    //         {
    //             OpCode = PacketOpCodes.EnterSceneReadyRsp,
    //             RequestId = packet.RequestId,
    //             Payload = rsp.ToByteArray()
    //         }, DeliveryMethod.ReliableOrdered);

    //         Console.WriteLine(\$"Player {session.PlayerId} entered world {req.WorldId}");
    //     }
}