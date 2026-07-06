using Google.Protobuf;
using Google.Protobuf.Collections;

using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Entity;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.Player;
using TheConquerors.Server.Network;
using TheConquerors.Shared.Network;
using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Common;

namespace TheConquerors.Server.Game.World
{
    public class GameWorld
    {
        public GameServer server;
        public uint worldId;
        public uint mapId;

        public uint nextEntityId = 0;
        public uint nextControllerId = 0;
        public MapController mapController;
        public readonly Dictionary<uint, WorldPlayer> players = new();
        public readonly Dictionary<uint, List<WorldPlayer>> teams = new();
        public readonly Dictionary<uint, BaseEntity> entities = new();

        public GameWorld(GameServer server, uint worldId, uint mapId)
        {
            this.server = server;
            this.worldId = worldId;
            this.mapId = mapId;
            this.mapController = new MapController(this);
        }

        public uint getNextEntityId(EntityType type)
        {
            return (uint)(((int)type << ServerGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT) + ++nextEntityId);
        }

        public uint getNextControllerId()
        {
            return ++nextControllerId;
        }

        public WorldPlayer? getPlayerByControllerId(uint controllerId)
        {
            return players.TryGetValue(controllerId, out var player) ? player : null;
        }

        public WorldPlayer? getPlayerByPlayerId(uint playerId)
        {
            foreach (WorldPlayer player in this.players.Values)
            {
                if (player.GetPlayerId() == playerId) return player;
            }
            return null;
        }

        public BaseEntity? getEntityById(uint entityId)
        {
            return entities.TryGetValue(entityId, out var entity) ? entity : null;
        }

        public List<BaseEntity> getPlayerEntities(uint controllerId)
        {
            return entities.Values.Where(entity => entity.controllerID == controllerId).ToList();
        }

        public void SendAll<T>(T proto, bool includeLoadingPlayers) where T : IMessage
        {
            // True to send to everyone, false to send to fully loaded players
            foreach (WorldPlayer player in players.Values)
            {
                if (!player.isFinishedLoading && !includeLoadingPlayers) continue;
                player.SendPacket(proto);
            }
        }

        public void addEntity(BaseEntity entity)
        {
            entities[entity.entityID] = entity;
            SceneEntityAppearNotify proto = new SceneEntityAppearNotify();
            proto.EntityList.Add(entity.ToSceneEntityInfo());
            this.SendAll(proto, false);
        }

        public void removeEntity(BaseEntity entity)
        {
            if (entity == null || getEntityById(entity.entityID) == null) return;
            entities.Remove(entity.entityID);
            entity.onDestroy();
            SceneEntityDisappearNotify proto = new SceneEntityDisappearNotify();
            proto.EntityList.Add(entity.entityID);
            this.SendAll(proto, false);
        }

        public WorldPlayer AddPlayer(PlayerData playerData, uint teamId)
        {
            if (playerData.worldId != 0)
            {
                var oldWorld = server.GetWorldById(playerData.worldId);
                if (oldWorld != null)
                {
                    var oldPlayer = oldWorld.getPlayerByPlayerId(playerData.playerId);
                    if (oldPlayer != null) oldWorld.RemovePlayer(oldPlayer);
                }
            }

            // Assign PlayerData worldId
            playerData.worldId = this.worldId;

            // Create new WorldPlayer
            uint controllerId = getNextControllerId();
            Console.WriteLine($"[AddPlayer] Player ControllerID={controllerId} added!");
            WorldPlayer player = new WorldPlayer(this, playerData, controllerId, teamId);

            // Add the new WordPlayer to to players map in GameWorld and Teams
            players[controllerId] = player;
            if (!teams.TryGetValue(teamId, out var teamPlayers))
            {
                teamPlayers = new List<WorldPlayer>();
                teams[teamId] = teamPlayers;
            }

            teamPlayers.Add(player);

            // Link GameSession to WorldPlayer
            playerData.session.player = player;

            // Initialise all initial spawns given the new spawn of the player
            // Index -1 as list starts from index 0 but controller ID starts from index 1
            float camX = GameData.mapDataMap[mapId].playerSpawns[(int)controllerId - 1].camPosX;
            float camY = GameData.mapDataMap[mapId].playerSpawns[(int)controllerId - 1].camPosY;
            player.pos.set(camX, camY);

            foreach (InitialSpawnData data in GameData.mapDataMap[mapId].initialSpawns)
            {
                BaseEntity entity;
                float posX = camX - data.offsetX;
                float posY = camY + data.offsetY;
                switch (data.entityType)
                {
                    case EntityType.Area: entity = new Area(this, controllerId, player.teamId, new Position2D(posX, posY), data.resourceId); break;
                    case EntityType.Building: entity = new Building(this, controllerId, player.teamId, new Position2D(posX, posY), data.resourceId); break;
                    case EntityType.Projectile: entity = new Projectile(this, controllerId, player.teamId, new Position2D(posX, posY), data.resourceId); break;
                    case EntityType.Troop: entity = new Troop(this, controllerId, player.teamId, new Position2D(posX, posY), data.resourceId); break;
                    default: Console.WriteLine("[GameWorld Add Player] Unknown entity type!"); continue;
                }
                addEntity(entity);
            }

            SendAll(new EnterScenePeerNotify { Player = player.ToWorldPlayerInfo() }, true);
            Console.WriteLine("[EnterScenePeerNotify] Inform all existing players of new player");

            return player;
        }

        public WorldPlayer AddAIPlayer(uint aiId)
        {
            GameSession session = server.CreateLocalSession();
            session.playerData.playerId = ++GameServer.nextPlayerId;
            session.playerData.playerName = GameData.AIDataMap[aiId].name;

            WorldPlayer aiPlayer = AddPlayer(session.playerData, 999);
            aiPlayer.aiController = new AIController(this, aiPlayer, aiId);

            Console.WriteLine($"[AI] AIId={aiId} added to world={worldId}");

            return aiPlayer;
        }

        public void RemovePlayer(WorldPlayer player)
        {
            if (player == null) return;

            players.Remove(player.controllerId);

            if (teams.TryGetValue(player.teamId, out var teamPlayers))
            {
                teamPlayers.Remove(player);
                if (teamPlayers.Count == 0) teams.Remove(player.teamId);
            }

            // Iterate thru each AIPlayer and ressaign their host if its the same as removed player
            foreach (WorldPlayer worldPlayer in players.Values)
            {
                if (worldPlayer.aiController != null &&
                    worldPlayer.aiController.hostControllerId == player.controllerId)
                {
                    worldPlayer.aiController.Reassign();
                }
            }

            if (IsWorldEmpty()) DestroyWorld();
        }

        public bool IsWorldEmpty()
        {
            return !players.Values.Any(p => p.aiController == null);
        }

        public void DestroyWorld()
        {
            Console.WriteLine($"World ID {worldId} is empty, destorying world...");
            this.server.RemoveWorld(this.worldId);
        }

        public void OnTick()
        {
            foreach (var player in players.Values.ToList())
            {
                player.OnTick();
            }

            foreach (var entity in entities.Values.ToList())
            {
                entity.OnTick();
            }

            // Assign one of the player in the world to report for the AI
            foreach (WorldPlayer worldPlayer in players.Values)
            {
                if (worldPlayer.aiController != null && worldPlayer.aiController.hostControllerId == 0)
                {
                    Console.WriteLine($"AI Controller ID={worldPlayer.controllerId} need to be assigned to a host!");
                    worldPlayer.aiController.Reassign();
                }
            }
        }

        public SceneEntityMoveNotify? BuildValidatedMoveNotify(uint controllerId, SceneEntityMoveNotify req)
        {
            List<uint> validEntityIds = new();
            MapField<uint, Vector2> validEntityPositionMap = new();

            foreach (uint entityId in req.SelectedEntityList)
            {
                BaseEntity? entity = getEntityById(entityId);
                if (entity == null) continue;
                if (entity.controllerID != controllerId) continue;
                if (entity is not Troop) continue;

                validEntityIds.Add(entityId);

                if (req.EntityPositionMap.TryGetValue(entityId, out var pos))
                {
                    validEntityPositionMap[entityId] = pos;
                }
            }

            if (validEntityIds.Count == 0) return null;

            SceneEntityMoveNotify notify = new SceneEntityMoveNotify
            {
                LastMoveTime = req.LastMoveTime,
                AnchorPos = req.AnchorPos
            };

            notify.SelectedEntityList.Add(validEntityIds);
            notify.EntityPositionMap.Add(validEntityPositionMap);

            return notify;
        }

        public void UpdateTroopPositionsForController(uint controllerId, MapField<uint, Vector2> entityPositionMap)
        {
            foreach (var kv in entityPositionMap)
            {
                uint entityId = kv.Key;
                Vector2 protoPos = kv.Value;

                BaseEntity? entity = getEntityById(entityId);
                if (entity == null) continue;
                if (entity.controllerID != controllerId) continue;
                if (entity is not Troop) continue;

                entity.pos = Position2D.FromProtoVector(protoPos);
            }
            Console.WriteLine("AI pos updated");
        }

        public Retcode placeBuilding(WorldPlayer player, uint buildingId, Position2D pos)
        {
            Retcode retcode = IsBuildingValidPlacement(buildingId, pos);
            if (retcode != Retcode.Success) return retcode;

            // Actual placement logic, send to all other players
            Building entity = new Building(this, player.controllerId, player.teamId, pos, buildingId);
            this.addEntity(entity);

            return retcode;
        }

        public Retcode IsBuildingValidPlacement(uint buildingId, Position2D position)
        {
            BuildingData buildingData = GameData.buildingDataMap[buildingId];

            int width = buildingData.dimensions[0];
            int height = buildingData.dimensions[1];

            int anchorX = (int)Math.Round(position.x / ServerGameConstants.TILE_SIZE);
            int anchorY = (int)Math.Round(Math.Abs(position.y) / ServerGameConstants.TILE_SIZE);

            bool hasResourceTile = false;

            BuildingFootprintUtils.GetFootprintBounds(
                anchorX,
                anchorY,
                width,
                height,
                out int minX,
                out int maxX,
                out int minY,
                out int maxY
            );

            if (minX < 0 || minY < 0 || maxX >= mapController.mapWorldWidth || maxY >= mapController.mapWorldHeight) return Retcode.InvalidPlacementBounds;

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    TileData tileData = mapController.GetTileData(x, y);
                    if (tileData == null) return Retcode.InvalidPlacementOverlap;
                    if (tileData.blockedByBuilding) return Retcode.InvalidPlacementOverlap;
                    if (!buildingData.terrainType.isValidPosition(tileData)) return Retcode.InvalidPlacementTerrain;
                    if (tileData.symbol == 'C') hasResourceTile = true;
                }
            }
            // Extra rule for resource buildings
            if (buildingData.buildingType == BuildingType.RESOURCE && !hasResourceTile) return Retcode.InvalidPlacementTerrain;
            return Retcode.Success;
        }

        // public void UpdateEntityPos(MapField<uint, Vector2> entityPos)
        // {
        //     foreach (var (id, pos) in entityPos)
        //     {
        //         if (!entities.TryGetValue(id, out var entity)) continue;
        //         entity.pos = Position2D.FromProtoVector(pos);
        //     }
        // }


        // public Retcode IsBuildingValidPlacement(uint buildingId, Position2D position)
        // {
        //     BuildingData buildingData = GameData.buildingDataMap[buildingId];
        //     int radiusX = buildingData.dimensions[0] / 2;
        //     int radiusY = buildingData.dimensions[1] / 2;
        //     int minX = (int)Math.Floor(position.x) - radiusX;
        //     int maxX = (int)Math.Floor(position.x) + radiusX;
        //     int minY = -((int)Math.Floor(position.y) + radiusY);
        //     int maxY = -((int)Math.Floor(position.y) - radiusY);

        //     if (minX < 0 || minY < 0 || maxX > mapController.mapWorldWidth || maxY > mapController.mapWorldHeight) return Retcode.InvalidPlacementBounds;

        //     for (int i = minX; i <= maxX; i++)
        //     {
        //         for (int j = minY; j <= maxY; j++)
        //         {
        //             TileData tileData = mapController.GetTileData(i, j);
        //             if (tileData == null || tileData.blockedByBuilding) return Retcode.InvalidPlacementOverlap;
        //             if (!buildingData.terrainType.isValidPosition(tileData)) return Retcode.InvalidPlacementTerrain;
        //         }
        //     }
        //     return Retcode.Success;
        // }

        public List<SceneEntityInfo> GetAllEntityProto()
        {
            List<SceneEntityInfo> entityList = new();
            foreach (BaseEntity entity in entities.Values)
            {
                entityList.Add(entity.ToSceneEntityInfo());
            }
            return entityList;
        }

        public List<WorldPlayerInfo> GetAllPlayerProto()
        {
            List<WorldPlayerInfo> playerList = new();
            foreach (WorldPlayer player in players.Values)
            {
                playerList.Add(player.ToWorldPlayerInfo());
            }
            return playerList;
        }
    }
}