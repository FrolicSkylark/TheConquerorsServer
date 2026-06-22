using Google.Protobuf;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Client.Game.Entity;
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
        public PathFindingController pathFindingController;
        public readonly Dictionary<uint, WorldPlayer> players = new();
        public readonly Dictionary<uint, BaseEntity> entities = new();

        public GameWorld(GameServer server, uint worldId, uint mapId)
        {
            this.server = server;
            this.worldId = worldId;
            this.mapId = mapId;
            this.mapController = new MapController(this);
            this.pathFindingController = new PathFindingController(this);
        }

        public uint getNextEntityId(Server.Game.Enum.EntityType type)
        {
            return (uint)(((int)type << ServerGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT) + ++nextEntityId);
        }

        public uint getNextControllerId()
        {
            return ++nextControllerId;
        }

        public WorldPlayer getPlayerById(uint controllerId)
        {
            return players.TryGetValue(controllerId, out WorldPlayer player) ? player : null;
        }

        public WorldPlayer getPlayerByPlayerId(uint playerId)
        {
            foreach (WorldPlayer player in this.players.Values)
            {
                if (player.GetPlayerId() == playerId) return player;
            }
            return null;
        }

        public BaseEntity getEntityById(uint entityId)
        {
            return entities.TryGetValue(entityId, out BaseEntity entity) ? entity : null;
        }

        public void SendAll<T>(T proto, bool isIgnoreLoading) where T : IMessage
        {
            foreach (WorldPlayer player in players.Values)
            {
                if (!player.isFinishedLoading && !isIgnoreLoading) continue;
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

        public WorldPlayer AddPlayer(PlayerData playerData)
        {
            if (playerData.worldId != 0)
            {
                GameWorld oldWorld = this.server.GetWorldById(playerData.worldId);
                if (oldWorld != null) oldWorld.RemovePlayer(oldWorld.getPlayerByPlayerId(playerData.playerId));
            }

            // Assign PlayerData worldId
            playerData.worldId = this.worldId;

            // Create new WorldPlayer
            uint controllerId = getNextControllerId();
            WorldPlayer player = new WorldPlayer(this, playerData, controllerId);

            // Add the new WordPlayer to to players map in GameWorld
            players[controllerId] = player;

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
                    // TODO: Implement teamID
                    case Enum.EntityType.AREA: entity = new Area(this, controllerId, 1, new Position2D(posX, posY), data.resourceId); break;
                    case Enum.EntityType.BUILDING: entity = new Building(this, controllerId, 1, new Position2D(posX, posY), data.resourceId); break;
                    case Enum.EntityType.PROJECTILE: entity = new Projectile(this, controllerId, 1, new Position2D(posX, posY), data.resourceId); break;
                    case Enum.EntityType.TROOP: entity = new Troop(this, controllerId, 1, new Position2D(posX, posY), data.resourceId); break;
                    default: Console.WriteLine("[GameWorld Add Player] Unknown entity type!"); continue;
                }
                addEntity(entity);
            }

            SendAll(new EnterScenePeerNotify { Player = player.ToWorldPlayerInfo() }, true);
            Console.WriteLine("[EnterScenePeerNotify] Inform all existing players of new player");

            return player;
        }

        public void RemovePlayer(WorldPlayer player)
        {
            player.playerData.worldId = 0;
            players.Remove(player.controllerId);
        }

        public void OnTick()
        {
            foreach (var player in players.Values.ToList())
            {
                // player.OnTick(); // add later if PlayerData gets tick logic
            }

            foreach (var entity in entities.Values.ToList())
            {
                entity.OnTick();
            }
        }

        public Retcode placeBuilding(WorldPlayer player, uint buildingId, Position2D pos)
        {
            Retcode retcode = IsBuildingValidPlacement(buildingId, pos);
            if (retcode != Retcode.Success) return retcode;

            // Actual placement logic, send to all other players
            Building entity = new Building(this, player.GetPlayerId(), 1, pos, buildingId);
            this.addEntity(entity);

            // Send RSP
            return retcode;
        }

        public Retcode IsBuildingValidPlacement(uint buildingId, Position2D position)
        {
            BuildingData buildingData = GameData.buildingDataMap[buildingId];
            int radiusX = buildingData.dimensions[0] / 2;
            int radiusY = buildingData.dimensions[1] / 2;
            int minX = (int)Math.Floor(position.x) - radiusX;
            int maxX = (int)Math.Floor(position.x) + radiusX;
            int minY = -((int)Math.Floor(position.y) + radiusY);
            int maxY = -((int)Math.Floor(position.y) - radiusY);

            if (minX < 0 || minY < 0 || maxX > mapController.mapWorldWidth || maxY > mapController.mapWorldHeight) return Retcode.InvalidPlacementBounds;

            for (int i = minX; i <= maxX; i++)
            {
                for (int j = minY; j <= maxY; j++)
                {
                    TileData tileData = mapController.GetTileData(i, j);
                    if (tileData == null || tileData.blockedByBuilding) return Retcode.InvalidPlacementOverlap;
                    if (!buildingData.terrainType.isValidPosition(tileData)) return Retcode.InvalidPlacementTerrain;
                }
            }
            return Retcode.Success;
        }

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