using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Entity
{
    public class Building : BaseEntity
    {
        public uint buildingID { get; } = 0;
        public BuildingData buildingData;

        public Building(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint buildingID) : base(world, controllerID, teamID, pos)
        {
            this.entityType = Server.Game.Enum.EntityType.BUILDING;
            this.entityID = world.getNextEntityId(this.entityType);
            this.buildingID = buildingID;
            this.buildingData = GameData.buildingDataMap[buildingID];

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

        public override void onCreate()
        {
            world.mapController.ModifyObstacleToMap(this, true);
        }

        public override void onDestroy()
        {
            world.mapController.ModifyObstacleToMap(this, false);
        }
    }
}