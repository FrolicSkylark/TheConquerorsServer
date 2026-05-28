using LiteNetLib;
using TheConquerors.Server.Network;
using TheConquerors.Server.Game.Entity;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Game.World;

public class World
{
    private uint worldId { get; set; }
    private string mapData { get; set; } = "";
    private readonly Dictionary<NetPeer, GameSession> players = new();
    private Dictionary<int, BaseEntity> entities = new();

    public BaseEntity getEntityById(int id)
    {
        return entities.TryGetValue(id, out BaseEntity entity) ? entity : null;
    }

    public RetCode placeBuilding(Position2D pos)
    {
        // TODO: Implement placement snap and checking the terrain
        return RetCode.SUCCESS;
    }

    public List<SceneEntityInfo> getInitialEntities()
    {
        return new();
        // var troop = new SceneEntityInfo {
        //     EntityId = 1,
        //     ControllerId = 0,
        //     TeamId = 1,
        //     EntityType = EntityType.Troop,
        //     Pos = new Vector2 { X = 2, Y = 2 },
        //     TerrainType = TerrainType.Land,
        //     Troop = new SceneTroopInfo {
        //         TroopId = 1001
        //     }
        // };

        // troop.FightPropMap.Add((int)FightPropType.MaxHp, 100);
        // troop.FightPropMap.Add((int)FightPropType.CurHp, 100);
        // troop.FightPropMap.Add((int)FightPropType.Attack, 10);

        // var building = new SceneEntityInfo
        // {
        //     EntityId = 2,
        //     ControllerId = 0,
        //     TeamId = 1,
        //     EntityType = EntityType.Building,
        //     Pos = new Vector2 { X = 5, Y = 3 },
        //     TerrainType = TerrainType.Land,
        //     Building = new SceneBuildingInfo
        //     {
        //         BuildingId = 2001
        //     }
        // };

        // building.FightPropMap.Add((int)FightPropType.MaxHp, 500);
        // building.FightPropMap.Add((int)FightPropType.CurHp, 500);

        //return new List<SceneEntityInfo> { troop, building };
    }
}