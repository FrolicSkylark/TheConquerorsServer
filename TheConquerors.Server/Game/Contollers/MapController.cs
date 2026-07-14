using System.ComponentModel;
using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Entity;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Game.World
{
    public class MapController
    {
        public GameWorld world;
        public MapData mapData;
        public int mapWorldWidth;
        public int mapWorldHeight;
        public TileData[,] mapGrid = new TileData[0, 0];

        public MapController(GameWorld world)
        {
            this.world = world;
            mapData = GameData.mapDataMap[world.mapId];
            GenerateMap();
        }

        public TileData? GetTileData(int x, int y)
        {
            if (x < 0 || x >= mapWorldWidth || y < 0 || y >= mapWorldHeight) return null;

            return mapGrid[x, y];
        }

        public void GenerateMap()
        {
            string path = Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "..",
                "TheConquerors.Data",
                $"{mapData.fileName}.txt")
            );

            if (!File.Exists(path))
            {
                Console.WriteLine($"Map file not found: {path}");
                return;
            }

            string mapText = File.ReadAllText(path);
            string[] lines = mapText.Replace("\r", "").TrimEnd('\n').Split('\n');

            mapWorldHeight = lines.Length;
            mapWorldWidth = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length > mapWorldWidth)
                    mapWorldWidth = lines[i].Length;
            }

            mapGrid = new TileData[mapWorldWidth, mapWorldHeight];

            for (int y = 0; y < lines.Length; y++)
            {
                string line = lines[y];

                for (int x = 0; x < mapWorldWidth; x++)
                {
                    char tileChar = x < line.Length ? line[x] : ' ';
                    mapGrid[x, y] = new TileData(tileChar);
                }
            }

            Console.WriteLine($"Map loaded: {mapData.fileName}, size={mapWorldWidth}x{mapWorldHeight}");
        }

        public void ModifyObstacleToMap(Building entity, bool isAdd)
        {
            int width = entity.buildingData.dimensions[0];
            int height = entity.buildingData.dimensions[1];

            GridAnchorUtils.GetAnchorFromWorldPosition(
                entity.pos,
                width,
                height,
                ServerGameConstants.TILE_SIZE,
                out int anchorX,
                out int anchorY
            );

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

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    TileData? tileData = GetTileData(x, y);
                    if (tileData == null) continue;
                    tileData.blockedByBuilding = isAdd;
                    Console.WriteLine($"Changed coords:{x}, {y}");
                }
            }

            SyncWithClient();
        }

        public List<Vector2> GetOccupiedTiles()
        {
            // Iterates through mapGrid and returns a list of all occupied tiles for sync
            List<Vector2> occupiedTiles = new List<Vector2>();

            for (int x = 0; x < mapWorldWidth; x++)
            {
                for (int y = 0; y < mapWorldHeight; y++)
                {
                    TileData tile = mapGrid[x, y];
                    if (tile != null && tile.blockedByBuilding) occupiedTiles.Add(new Vector2 { X = x, Y = y });
                }
            }

            return occupiedTiles;
        }

        public void SyncWithClient(bool isIgnoreLoading = false)
        {
            SceneDataNotify proto = new SceneDataNotify();
            proto.MapId = mapData.id;
            proto.OccupiedTiles.Add(GetOccupiedTiles());

            // Update all players of the occupied tiles
            Console.WriteLine($"[SceneDataNotify] Synced occupied tiles with client");
            world.SendAll(proto, isIgnoreLoading);
        }
    }
}
