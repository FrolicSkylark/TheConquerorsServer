using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Entity
{
    public class Area : BaseEntity
    {
        public uint areaID { get; } = 0;
        public AreaData areaData { get; }

        public Area(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint areaID) : base(world, controllerID, teamID, pos)
        {
            this.entityType = Server.Game.Enum.EntityType.AREA;
            this.entityID = world.getNextEntityId(this.entityType);
            this.areaID = areaID;
            this.areaData = GameData.areaDataMap[areaID];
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
                Area = new SceneAreaInfo { AreaId = this.areaID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }

        public bool IsInRegion(Position2D pos)
        {
            // TODO: Switch case for each area type

            return true;
        }

        public override void onCreate()
        {
            throw new System.NotImplementedException();
        }

        public override void onDestroy()
        {
            throw new System.NotImplementedException();
        }
    }
}