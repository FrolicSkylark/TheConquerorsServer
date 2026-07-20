using Google.Protobuf;
using Google.Protobuf.Collections;

using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Entity;
using TheConquerors.Server.Game.Player;
using TheConquerors.Server.Game.World;
using TheConquerors.Server.Network;
using TheConquerors.Shared.Network;

public class PacketRouter
{
    public void HandlePacket(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        switch (packet.opCode)
        {
            case PacketOpCodes.PlayerLoginReq: HandlePlayerLoginReq(session, packet, send); break;
            case PacketOpCodes.CreateSceneReq: HandleCreateSceneReq(session, packet, send); break;
            case PacketOpCodes.JoinSceneReq: HandleJoinSceneReq(session, packet, send); break;
            case PacketOpCodes.EnterSceneReadyReq: HandleEnterSceneReadyReq(session, packet, send); break;
            case PacketOpCodes.AddAiReq: HandleAddAiReq(session, packet, send); break;
            case PacketOpCodes.PlaceBuildingReq: HandlePlaceBuildingReq(session, packet, send); break;
            case PacketOpCodes.TrainTroopReq: HandleTrainTroopReq(session, packet, send); break;
            case PacketOpCodes.SceneEntityMoveNotify: HandleSceneEntityMoveNotify(session, packet, send); break;
            case PacketOpCodes.AIEntityStateReportNotify: HandleAIEntityStateReportNotify(session, packet, send); break;
            case PacketOpCodes.CombatInvocationNotify: HandleCombatInvocationNotify(session, packet, send); break;
            case PacketOpCodes.PingReq: HandlePingReq(session, packet, send); break;
            default:
                Console.WriteLine($"Unhandled opcode:{packet.opCode}");
                break;
        }
    }

    private void HandlePlayerLoginReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        PlayerLoginReq req = PlayerLoginReq.Parser.ParseFrom(packet.payload);

        // Assign playerId and playerName to PlayerData
        PlayerData player = session.playerData;
        player.playerId = ++GameServer.nextPlayerId;
        player.playerName = req.PlayerName;

        // TODO: To sent permanent resources of the player
        send(session, new PlayerLoginRsp { Retcode = Retcode.Success, PlayerId = player.playerId, PlayerName = req.PlayerName });
        Console.WriteLine($"[HandlePlayerLoginReq] Player logged in:{player.playerName} ({player.playerId})");
    }

    private void HandleCreateSceneReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        CreateSceneReq req = CreateSceneReq.Parser.ParseFrom(packet.payload);
        GameServer server = session.gameServer;

        // Creates a new GameWorld with the map ID
        Console.WriteLine($"[HandleCreateSceneReq] Player requested to create world with map ID:{req.MapId} and mode {req.GameModeType}");
        uint worldId = server.GetNextWorldId();
        GameWorld world = server.CreateWorld(worldId, req.MapId, req.GameModeType);
        if (world == null)
        {
            send(session, new CreateSceneRsp { Retcode = Retcode.WorldNotExist });
            return;
        }

        // Let client know the world is created and the world ID
        Console.WriteLine($"[HandleCreateSceneReq] World successfuly created WorldId:{worldId}");
        send(session, new PlayerEnterSceneNotify { WorldId = worldId, MapId = req.MapId });

        // Let client know the player is ready to move on to the next step
        send(session, new CreateSceneRsp { Retcode = Retcode.Success });
    }

    private void HandleJoinSceneReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        JoinSceneReq req = JoinSceneReq.Parser.ParseFrom(packet.payload);
        GameServer server = session.gameServer;

        Console.WriteLine($"[HandleJoinSceneReq] Player joining WorldId:{req.WorldId}");
        GameWorld? world = server.GetWorldById(req.WorldId);

        if (world == null)
        {
            send(session, new JoinSceneRsp { Retcode = Retcode.WorldNotExist });
            return;
        }

        if (world.players.Count >= world.teamManager.maxPlayers)
        {
            send(session, new JoinSceneRsp { Retcode = Retcode.WorldFull });
            return;
        }

        Console.WriteLine($"[HandleJoinSceneReq] Player successfully joined WorldId:{world.worldId}");
        send(session, new PlayerEnterSceneNotify { WorldId = world.worldId, MapId = world.mapId });
        send(session, new JoinSceneRsp { Retcode = Retcode.Success });
    }

    private void HandleEnterSceneReadyReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        EnterSceneReadyReq req = EnterSceneReadyReq.Parser.ParseFrom(packet.payload);
        Console.WriteLine($"[HandleEnterSceneReadyReq] Player({session.playerData.playerId}) requested to enter WorldId:{req.WorldId}");

        // Add player to world, auto creates initial entities
        // AddPlayer will call EnterScenePeerNotify
        GameWorld? world = session.gameServer.GetWorldById(req.WorldId);

        if (world == null)
        {
            send(session, new EnterSceneReadyRsp { Retcode = Retcode.WorldNotExist });
            return;
        }

        // Add this player to the world with the specficied world ID
        WorldPlayer player = world.AddPlayer(session.playerData, false);

        // Inform client of player properties (contoller ID & initial resources)
        player.resourceController.SyncWithClient();
        Console.WriteLine($"[HandleEnterSceneReadyReq] Player({session.playerData.playerId}) controller ID & initial resources assigned");

        // Inform the client of the occupied tiles
        world.mapController.SyncWithClient(true);
        Console.WriteLine($"[HandleEnterSceneReadyReq] Player({session.playerData.playerId}) occupied tiles updated");

        // Inform the client of all entities to spawn
        SceneEntityAppearNotify entityNotify = new SceneEntityAppearNotify();
        entityNotify.EntityList.Add(world.GetAllEntityProto());
        send(session, entityNotify);
        Console.WriteLine($"[HandleEnterSceneReadyReq] Player({session.playerData.playerId}) is informed of all spawn entities");

        // Inform the client of all other players
        WorldPlayerNotify playerNotify = new WorldPlayerNotify();
        playerNotify.PlayerList.Add(world.GetAllPlayerProto());
        send(session, playerNotify);
        Console.WriteLine($"[HandleEnterSceneReadyReq] Player({session.playerData.playerId}) is informed of all other players");

        // Inform the client end of the sequence
        player.isFinishedLoading = true;

        send(session, new EnterSceneReadyRsp { Retcode = Retcode.Success });
        Console.WriteLine($"[HandleEnterSceneReadyReq] Player({session.playerData.playerId}) game join sequence is completed");
    }

    private void HandleAddAiReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> sendPacket)
    {
        AddAiReq req = AddAiReq.Parser.ParseFrom(packet.payload);

        if (session.player == null)
        {
            sendPacket(session, new AddAiRsp { Retcode = Retcode.InternalServerError });
            return;
        }

        GameWorld world = session.player.gameWorld;
        if (world == null)
        {
            sendPacket(session, new AddAiRsp { Retcode = Retcode.InternalServerError });
            return;
        }

        world.AddAIPlayer(req.AiId);
        sendPacket(session, new AddAiRsp { Retcode = Retcode.Success });
    }


    private void HandlePlaceBuildingReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        PlaceBuildingReq req = PlaceBuildingReq.Parser.ParseFrom(packet.payload);
        GameWorld? world = session.gameServer.GetWorldById(session.playerData.worldId);
        Console.WriteLine($"[HandlePlaceBuildingReq] Player({session.playerData.playerId}) requested to place building ({req.BuildingId}) for WorldID:{session.playerData.worldId}");

        if (world == null || session.player == null)
        {
            send(session, new PlaceBuildingRsp { Retcode = Retcode.InternalServerError });
            return;
        }

        if (GameData.buildingDataMap.TryGetValue(req.BuildingId, out BuildingData? data))
        {
            // Checks if client has enough resource. 
            // If unsuccessful, return InsufficientResource retcode
            if (session.player.resourceController.IsCanAfford(PlayerPropType.Coin, data.cost))
            {
                // Attempt to place building. If successful, building entity class is created and broadcast SceneEntityAppearNotify to all players
                // As the entity class is created, ModifyObstacleToMap is called that broadcast occupied tiles to all players
                // If unsuccessful, retcode is returned and set to the players
                Retcode retcode = world.placeBuilding(session.player, req.BuildingId, Position2D.FromProtoVector(req.Pos));

                //If successful, deduct the resource spent and sync with client
                if (retcode == Retcode.Success) session.player.resourceController.SpendResource(PlayerPropType.Coin, data.cost);
                send(session, new PlaceBuildingRsp { Retcode = retcode, BuildingId = req.BuildingId });
            }
            else
            {
                send(session, new PlaceBuildingRsp { Retcode = Retcode.InsufficientResource, BuildingId = req.BuildingId });
            }
        }
        else
        {
            send(session, new PlaceBuildingRsp { Retcode = Retcode.InternalServerError, BuildingId = req.BuildingId });
        }
    }

    private void HandleTrainTroopReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        TrainTroopReq req = TrainTroopReq.Parser.ParseFrom(packet.payload);
        GameWorld? world = session.gameServer.GetWorldById(session.playerData.worldId);

        if (world == null || session.player == null)
        {
            send(session, new TrainTroopRsp { Retcode = Retcode.InternalServerError });
            return;
        }

        // Try to get the building gameobject in the world
        BaseEntity? entity = world.getEntityById(req.BuildingEntityId);
        if (entity is not Building building)
        {
            send(session, new TrainTroopRsp { Retcode = Retcode.InternalServerError });
            return;
        }

        // Attempts to train troop, function will do necessary checks
        Retcode retcode = building.TrainTroop(session.player, req.TroopId, req.TroopCount);
        send(session, new TrainTroopRsp { Retcode = retcode });
    }

    private void HandleSceneEntityMoveNotify(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        SceneEntityMoveNotify req = SceneEntityMoveNotify.Parser.ParseFrom(packet.payload);
        if (session.player == null) return;

        GameWorld world = session.player.gameWorld;
        if (world == null) return;

        SceneEntityMoveNotify? notify = world.BuildValidatedMoveNotify(session.player.controllerId, req);
        if (notify == null) return;

        world.SendAll(notify, false);

        Console.WriteLine($"[HandleSceneEntityMoveNotify] Rebroadcast {notify.SelectedEntityList.Count} troop moves from controllerId={session.player.controllerId}");
    }

    private void HandleAIEntityStateReportNotify(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        AIEntityStateReportNotify req = AIEntityStateReportNotify.Parser.ParseFrom(packet.payload);
        if (session.player == null) return;

        GameWorld world = session.player.gameWorld;
        if (world == null) return;

        WorldPlayer? aiPlayer = world.getPlayerByControllerId(req.AiControllerId);
        if (aiPlayer == null || aiPlayer.aiController == null) return;
        if (aiPlayer.aiController.hostControllerId != session.player.controllerId) return;

        world.UpdateTroopPositionsForController(req.AiControllerId, req.EntityPositionMap);
    }

    void HandleCombatInvocationNotify(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        CombatInvocationNotify notify = CombatInvocationNotify.Parser.ParseFrom(packet.payload);

        if (session.player == null) return;

        GameWorld world = session.player.gameWorld;
        if (world == null) return;

        // Run damage/heal event
        foreach (CombatInvokeEntry entry in notify.CombatList)
        {
            BaseEntity? target = world.getEntityById(entry.TargetId);
            if (target == null) continue;
            target.Damage(entry.Damage);
        }
    }

    private void HandlePingReq(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
    {
        if (session.player == null) return;
        session.player.lastPingMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        send(session, new PingRsp());
    }
}