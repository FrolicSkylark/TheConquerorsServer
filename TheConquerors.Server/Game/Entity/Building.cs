using System.Runtime.ExceptionServices;
using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Game.Entity
{
    public class Building : BaseEntity
    {
        public uint buildingID { get; } = 0;
        public BuildingData buildingData;
        public Queue<uint> spawnQueue = new();
        public ulong nextSpawnTimestamp;

        public Building(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint buildingID) : base(world, controllerID, teamID, pos)
        {
            this.entityType = EntityType.Building;
            this.entityID = world.getNextEntityId(this.entityType);
            this.buildingID = buildingID;
            this.buildingData = GameData.buildingDataMap[buildingID];
            this.terrainType = buildingData.terrainType;
            this.FillFightProps();

            // Initialise abilities
            foreach (uint abilityId in buildingData.abilityList)
            {
                abilities.Add(new Skill.Ability(world.getPlayerByControllerId(controllerID), this, abilityId));
            }

            // Mark the tiles as occupied
            onCreate();
        }

        public override SceneEntityInfo ToSceneEntityInfo()
        {
            SceneEntityInfo proto = new SceneEntityInfo
            {
                EntityId = this.entityID,
                ControllerId = this.controllerID,
                TeamId = this.teamID,
                EntityType = (Shared.Network.EntityType)this.entityType,
                Pos = this.pos.ToProtoVector(),
                Building = new SceneBuildingInfo { BuildingId = this.buildingID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }

        public override void FillFightProps()
        {
            if (buildingData == null) return;
            SetFightProp(FightPropType.MaxHp, buildingData.hp);
            SetFightProp(FightPropType.CurHp, buildingData.hp);
            SetFightProp(FightPropType.Attack, buildingData.damagePerLevel);
            SetFightProp(FightPropType.Defense, 0);
            SetFightProp(FightPropType.Range, buildingData.range);
            SetFightProp(FightPropType.MoveSpeed, 0);
            SetFightProp(FightPropType.Cost, buildingData.cost);
        }

        public override void onCreate()
        {
            base.onCreate();
            world.mapController.ModifyObstacleToMap(this, true);
        }

        public override void onDestroy()
        {
            base.onDestroy();
            world.mapController.ModifyObstacleToMap(this, false);
        }

        public override void OnTick()
        {
            base.OnTick();
            if (spawnQueue.Count() == 0) return;
            if ((ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() >= nextSpawnTimestamp) SpawnTroop();
        }

        public Retcode TrainTroop(WorldPlayer player, uint troopId, uint troopCount)
        {
            if (!buildingData.spawnables.Contains(troopId)) return Retcode.TroopNotFound;
            GameData.troopDataMap.TryGetValue(troopId, out TroopData? troopData);
            if (troopData == null) return Retcode.TroopNotFound;

            if (player.resourceController.SpendResource(PlayerPropType.Coin, troopData.cost * troopCount))
            {
                for (int i = 0; i < troopCount; i++) spawnQueue.Enqueue(troopId);

                nextSpawnTimestamp = ServerDebugConstants.IS_INSTANT_TRAINING ?
                    (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() :
                    (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (ulong)troopData.trainingTime * 1000;

                return Retcode.Success;
            }
            else
            {
                return Retcode.InsufficientResource;
            }
        }

        public void SpawnTroop()
        {
            uint troopId = spawnQueue.Dequeue();

            if (!GameData.troopDataMap.TryGetValue(troopId, out TroopData? troopData) || troopData == null)
            {
                Console.WriteLine($"[SpawnTroop] Invalid troopId={troopId}");
                return;
            }

            GridPoint? spawnTile = FindSpawnTile(troopData);

            if (!spawnTile.HasValue)
            {
                Console.WriteLine($"[SpawnTroop] No valid spawn tile found for troopId={troopId} near building entityId={entityID}");
                return;
            }

            Position2D spawnPosition = GridToWorldPosition(spawnTile.Value.X, spawnTile.Value.Y);
            Troop entity = new Troop(this.world, this.controllerID, this.teamID, spawnPosition, troopId);
            this.world.addEntity(entity);

            Console.WriteLine($"[SpawnTroop] Spawned troopId={troopId} at tile=({spawnTile.Value.X},{spawnTile.Value.Y}) world=({spawnPosition.x},{spawnPosition.y})");

            // Start next in queue
            if (spawnQueue.Count != 0)
            {
                uint nextTroopId = spawnQueue.Peek();
                GameData.troopDataMap.TryGetValue(nextTroopId, out TroopData? nextTroopData);

                if (nextTroopData == null)
                {
                    spawnQueue.Dequeue();
                    return;
                }

                nextSpawnTimestamp = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (ulong)nextTroopData.trainingTime * 1000;
            }
        }

        private GridPoint? FindSpawnTile(TroopData troopData)
        {
            int width = buildingData.dimensions[0];
            int height = buildingData.dimensions[1];

            int anchorX = (int)Math.Round(this.pos.x / ServerGameConstants.TILE_SIZE);
            int anchorY = (int)Math.Round(Math.Abs(this.pos.y) / ServerGameConstants.TILE_SIZE);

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

            int maxRadius = ServerGameConstants.SPAWN_RADIUS;

            for (int radius = 1; radius <= maxRadius; radius++)
            {
                List<GridPoint> ringTiles = GetRingTiles(minX, maxX, minY, maxY, radius);

                foreach (GridPoint tile in ringTiles)
                {
                    if (IsValidSpawnTile(tile.X, tile.Y, troopData)) return tile;
                }
            }

            return null;
        }

        private List<GridPoint> GetRingTiles(int minX, int maxX, int minY, int maxY, int radius)
        {
            List<GridPoint> tiles = new();

            int ringMinX = minX - radius;
            int ringMaxX = maxX + radius;
            int ringMinY = minY - radius;
            int ringMaxY = maxY + radius;

            for (int y = ringMinY; y <= ringMaxY; y++)
            {
                for (int x = ringMinX; x <= ringMaxX; x++)
                {
                    bool isOnRing =
                        x == ringMinX || x == ringMaxX ||
                        y == ringMinY || y == ringMaxY;

                    if (!isOnRing)
                        continue;

                    tiles.Add(new GridPoint(x, y));
                }
            }

            return tiles;
        }

        private bool IsValidSpawnTile(int x, int y, TroopData troopData)
        {
            TileData tile = world.mapController.GetTileData(x, y);
            if (tile == null) return false;
            if (tile.blockedByBuilding) return false;
            if (!troopData.terrainType.isValidPosition(tile)) return false;

            return true;
        }

        private Position2D GridToWorldPosition(int x, int y)
        {
            float worldX = x * ServerGameConstants.TILE_SIZE;
            float worldY = -y * ServerGameConstants.TILE_SIZE;
            return new Position2D(worldX, worldY);
        }
    }
}