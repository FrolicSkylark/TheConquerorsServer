using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Game.Entity
{
    public class Troop : BaseEntity
    {
        public uint troopID { get; } = 0;
        public TroopData troopData { get; }

        public Troop(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint troopID)
            : base(world, controllerID, teamID, pos)
        {
            this.entityType = EntityType.Troop;
            this.entityID = world.getNextEntityId(this.entityType);
            this.troopID = troopID;
            this.troopData = GameData.troopDataMap[troopID];
            this.terrainType = troopData.terrainType;
            this.FillFightProps();
        }

        public override void FillFightProps()
        {
            if (troopData == null) return;

            SetFightProp(FightPropType.MaxHp, troopData.hp);
            SetFightProp(FightPropType.CurHp, troopData.hp);
            SetFightProp(FightPropType.Attack, GameData.projectileDataMap[troopData.projectileId].damage);
            SetFightProp(FightPropType.Defense, 0);
            SetFightProp(FightPropType.Range, troopData.range);
            SetFightProp(FightPropType.MoveSpeed, troopData.speed);
            SetFightProp(FightPropType.Cost, troopData.cost);
        }

        public override void onCreate()
        {
            base.onCreate();
        }

        public override void onDestroy()
        {
            base.onDestroy();
        }

        public override void OnTick()
        {
            base.OnTick();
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
    }
}