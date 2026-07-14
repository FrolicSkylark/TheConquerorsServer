// using TheConquerors.Server.Game.Enum;
// using TheConquerors.Server.Game.World;

// public class PathFindingController
// {
//     private readonly GameWorld world;

//     private readonly GridPoint[] NeighborOffsets =
//     {
//         new GridPoint(0, -1),
//         new GridPoint(0, 1),
//         new GridPoint(-1, 0),
//         new GridPoint(1, 0),
//         new GridPoint(-1, -1),
//         new GridPoint(1, -1),
//         new GridPoint(-1, 1),
//         new GridPoint(1, 1)
//     };

//     public PathFindingController(GameWorld world)
//     {
//         this.world = world;
//     }

//     public List<Position2D>? FindPath(Position2D startWorldPos, Position2D targetWorldPos, TerrainType terrainType)
//     {
//         int startX = RoundToInt(startWorldPos.x / ServerGameConstants.TILE_SIZE);
//         int startY = RoundToInt(Math.Abs(startWorldPos.y) / ServerGameConstants.TILE_SIZE);
//         int targetX = RoundToInt(targetWorldPos.x / ServerGameConstants.TILE_SIZE);
//         int targetY = RoundToInt(Math.Abs(targetWorldPos.y) / ServerGameConstants.TILE_SIZE);

//         List<GridPoint>? gridPath = null;

//         if (IsWalkable(targetX, targetY, terrainType))
//         {
//             gridPath = FindPathToGridTarget(startX, startY, targetX, targetY, terrainType);
//         }
//         else
//         {
//             GridPoint? bestTarget = FindNearestReachableTarget(startX, startY, targetX, targetY, terrainType);

//             if (bestTarget.HasValue)
//             {
//                 gridPath = FindPathToGridTarget(startX, startY, bestTarget.Value.X, bestTarget.Value.Y, terrainType);
//             }
//         }

//         if (gridPath == null)
//             return null;

//         List<GridPoint> smoothPath = SmoothPath(gridPath, terrainType);
//         return ConvertGridPathToWorldPath(smoothPath);
//     }

//     private List<GridPoint>? FindPathToGridTarget(int startX, int startY, int targetX, int targetY, TerrainType terrainType)
//     {
//         PathNode startNode = new PathNode(startX, startY);
//         PathNode targetNode = new PathNode(targetX, targetY);

//         startNode.gCost = 0;
//         startNode.hCost = GetDistance(startNode, targetNode);

//         List<PathNode> openList = new() { startNode };
//         HashSet<string> closedList = new();

//         while (openList.Count > 0)
//         {
//             PathNode currentNode = openList[0];

//             for (int i = 1; i < openList.Count; i++)
//             {
//                 if (openList[i].fCost < currentNode.fCost ||
//                     (openList[i].fCost == currentNode.fCost && openList[i].hCost < currentNode.hCost))
//                 {
//                     currentNode = openList[i];
//                 }
//             }

//             openList.Remove(currentNode);
//             closedList.Add(GetNodeKey(currentNode.x, currentNode.y));

//             if (currentNode.x == targetNode.x && currentNode.y == targetNode.y)
//             {
//                 return RetraceGridPath(startNode, currentNode);
//             }

//             foreach (PathNode neighbor in GetNeighbors(currentNode, terrainType))
//             {
//                 string neighborKey = GetNodeKey(neighbor.x, neighbor.y);

//                 if (closedList.Contains(neighborKey))
//                     continue;

//                 int tentativeGCost = currentNode.gCost + GetStepCost(currentNode, neighbor);
//                 PathNode? existingNeighbor = openList.Find(n => n.x == neighbor.x && n.y == neighbor.y);

//                 if (existingNeighbor == null || tentativeGCost < existingNeighbor.gCost)
//                 {
//                     if (existingNeighbor == null)
//                         existingNeighbor = neighbor;

//                     existingNeighbor.gCost = tentativeGCost;
//                     existingNeighbor.hCost = GetDistance(existingNeighbor, targetNode);
//                     existingNeighbor.cameFrom = currentNode;

//                     if (!openList.Contains(existingNeighbor))
//                         openList.Add(existingNeighbor);
//                 }
//             }
//         }

//         return null;
//     }

//     private GridPoint? FindNearestReachableTarget(int startX, int startY, int targetX, int targetY, TerrainType terrainType)
//     {
//         int maxRadius = Math.Max(world.mapController.mapWorldWidth, world.mapController.mapWorldHeight);

//         for (int radius = 1; radius <= maxRadius; radius++)
//         {
//             List<GridPoint> candidates = GetRingTiles(targetX, targetY, radius);

//             candidates.Sort((a, b) =>
//             {
//                 int distA = Math.Abs(a.X - targetX) + Math.Abs(a.Y - targetY);
//                 int distB = Math.Abs(b.X - targetX) + Math.Abs(b.Y - targetY);
//                 return distA.CompareTo(distB);
//             });

//             foreach (GridPoint candidate in candidates)
//             {
//                 if (!IsWalkable(candidate.X, candidate.Y, terrainType))
//                     continue;

//                 List<GridPoint>? testPath = FindPathToGridTarget(startX, startY, candidate.X, candidate.Y, terrainType);

//                 if (testPath != null)
//                     return candidate;
//             }
//         }

//         return null;
//     }

//     private List<GridPoint> GetRingTiles(int centerX, int centerY, int radius)
//     {
//         List<GridPoint> tiles = new();

//         for (int y = centerY - radius; y <= centerY + radius; y++)
//         {
//             for (int x = centerX - radius; x <= centerX + radius; x++)
//             {
//                 bool isOnRing =
//                     x == centerX - radius || x == centerX + radius ||
//                     y == centerY - radius || y == centerY + radius;

//                 if (!isOnRing)
//                     continue;

//                 if (x < 0 || x >= world.mapController.mapWorldWidth || y < 0 || y >= world.mapController.mapWorldHeight)
//                     continue;

//                 tiles.Add(new GridPoint(x, y));
//             }
//         }

//         return tiles;
//     }

//     private List<GridPoint> RetraceGridPath(PathNode startNode, PathNode endNode)
//     {
//         List<GridPoint> path = new();
//         PathNode? currentNode = endNode;

//         while (currentNode != null && currentNode != startNode)
//         {
//             path.Add(new GridPoint(currentNode.x, currentNode.y));
//             currentNode = currentNode.cameFrom;
//         }

//         path.Reverse();
//         return path;
//     }

//     private List<GridPoint> SmoothPath(List<GridPoint> rawPath, TerrainType terrainType)
//     {
//         if (rawPath == null || rawPath.Count <= 2)
//             return rawPath;

//         List<GridPoint> smoothPath = new();
//         int currentIndex = 0;

//         smoothPath.Add(rawPath[currentIndex]);

//         while (currentIndex < rawPath.Count - 1)
//         {
//             int farthestReachableIndex = currentIndex + 1;

//             for (int i = currentIndex + 1; i < rawPath.Count; i++)
//             {
//                 if (HasLineOfSight(rawPath[currentIndex], rawPath[i], terrainType))
//                 {
//                     farthestReachableIndex = i;
//                 }
//                 else
//                 {
//                     break;
//                 }
//             }

//             smoothPath.Add(rawPath[farthestReachableIndex]);
//             currentIndex = farthestReachableIndex;
//         }

//         return smoothPath;
//     }

//     private bool HasLineOfSight(GridPoint from, GridPoint to, TerrainType terrainType)
//     {
//         float startX = from.X + 0.5f;
//         float startY = from.Y + 0.5f;
//         float endX = to.X + 0.5f;
//         float endY = to.Y + 0.5f;

//         float distance = Distance(startX, startY, endX, endY);
//         int steps = CeilToInt(distance * 2f);

//         for (int i = 0; i <= steps; i++)
//         {
//             float t = steps == 0 ? 0f : (float)i / steps;

//             float sampleXf = Lerp(startX, endX, t);
//             float sampleYf = Lerp(startY, endY, t);

//             int sampleX = FloorToInt(sampleXf);
//             int sampleY = FloorToInt(sampleYf);

//             if (!IsWalkable(sampleX, sampleY, terrainType))
//                 return false;
//         }

//         return true;
//     }

//     private List<Position2D> ConvertGridPathToWorldPath(List<GridPoint> gridPath)
//     {
//         List<Position2D> worldPath = new();

//         foreach (GridPoint point in gridPath)
//         {
//             float worldX = point.X * ServerGameConstants.TILE_SIZE;
//             float worldY = -point.Y * ServerGameConstants.TILE_SIZE;
//             worldPath.Add(new Position2D(worldX, worldY));
//         }

//         return worldPath;
//     }

//     private List<PathNode> GetNeighbors(PathNode node, TerrainType terrainType)
//     {
//         List<PathNode> neighbors = new();

//         foreach (GridPoint offset in NeighborOffsets)
//         {
//             int neighborX = node.x + offset.X;
//             int neighborY = node.y + offset.Y;

//             if (!CanMoveToNeighbor(node.x, node.y, neighborX, neighborY, terrainType))
//                 continue;

//             neighbors.Add(new PathNode(neighborX, neighborY));
//         }

//         return neighbors;
//     }

//     private bool CanMoveToNeighbor(int fromX, int fromY, int toX, int toY, TerrainType terrainType)
//     {
//         if (!IsWalkable(toX, toY, terrainType))
//             return false;

//         int dx = toX - fromX;
//         int dy = toY - fromY;

//         bool isDiagonal = Math.Abs(dx) == 1 && Math.Abs(dy) == 1;

//         if (!isDiagonal)
//             return true;

//         bool sideA = IsWalkable(fromX + dx, fromY, terrainType);
//         bool sideB = IsWalkable(fromX, fromY + dy, terrainType);

//         return sideA && sideB;
//     }

//     private int GetStepCost(PathNode fromNode, PathNode toNode)
//     {
//         int dx = Math.Abs(fromNode.x - toNode.x);
//         int dy = Math.Abs(fromNode.y - toNode.y);

//         return (dx == 1 && dy == 1) ? 14 : 10;
//     }

//     private int GetDistance(PathNode nodeA, PathNode nodeB)
//     {
//         int dstX = Math.Abs(nodeA.x - nodeB.x);
//         int dstY = Math.Abs(nodeA.y - nodeB.y);

//         if (dstX > dstY)
//             return 14 * dstY + 10 * (dstX - dstY);

//         return 14 * dstX + 10 * (dstY - dstX);
//     }

//     private string GetNodeKey(int x, int y)
//     {
//         return $"{x},{y}";
//     }

//     private bool IsWalkable(int x, int y, TerrainType myTerrainType)
//     {
//         if (x < 0 || x >= world.mapController.mapWorldWidth || y < 0 || y >= world.mapController.mapWorldHeight)
//             return false;

//         TileData tile = world.mapController.mapGrid[x, y];

//         if (tile == null)
//             return false;

//         if (tile.blockedByBuilding)
//             return false;

//         return myTerrainType.isValidPosition(tile);
//     }

//     private int RoundToInt(float value) => (int)MathF.Round(value);
//     private int CeilToInt(float value) => (int)MathF.Ceiling(value);
//     private int FloorToInt(float value) => (int)MathF.Floor(value);

//     private float Lerp(float a, float b, float t) => a + (b - a) * t;

//     private float Distance(float x1, float y1, float x2, float y2)
//     {
//         float dx = x2 - x1;
//         float dy = y2 - y1;
//         return MathF.Sqrt(dx * dx + dy * dy);
//     }
// }

// public readonly struct GridPoint
// {
//     public int X { get; }
//     public int Y { get; }

//     public GridPoint(int x, int y)
//     {
//         X = x;
//         Y = y;
//     }
// }

// public class PathNode
// {
//     public int x;
//     public int y;


//     public int gCost;
//     public int hCost;
//     public int fCost => gCost + hCost;

//     public PathNode cameFrom;

//     public PathNode(int x, int y)
//     {
//         this.x = x;
//         this.y = y;
//     }
// }