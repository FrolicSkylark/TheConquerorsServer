using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Entity
{
    public class Troop : BaseEntity
    {
        public uint troopID { get; } = 0;
        public TroopData troopData { get; }

        public Troop(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint troopID) : base(world, controllerID, teamID, pos)
        {
            this.entityType = Server.Game.Enum.EntityType.TROOP;
            this.entityID = world.getNextEntityId(this.entityType);
            this.troopID = troopID;
            this.troopData = GameData.troopDataMap[troopID];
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
                Troop = new SceneTroopInfo { TroopId = this.troopID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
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