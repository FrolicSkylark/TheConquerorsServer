using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Game.Entity
{
    public class Area : BaseEntity
    {
        public uint areaID { get; } = 0;
        public AreaData areaData { get; }

        public Area(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint areaID) : base(world, controllerID, teamID, pos)
        {
            this.entityType = EntityType.Area;
            this.entityID = world.getNextEntityId(this.entityType);
            this.areaID = areaID;
            this.areaData = GameData.areaDataMap[areaID];
            this.terrainType = areaData.terrainType;
            this.FillFightProps();
        }

        public override void FillFightProps()
        {
            if (areaData == null) return;
            SetFightProp(FightPropType.MaxHp, float.MaxValue);
            SetFightProp(FightPropType.CurHp, float.MaxValue);
            SetFightProp(FightPropType.Attack, areaData.damage);
            SetFightProp(FightPropType.Defense, 0);
            SetFightProp(FightPropType.Range, areaData.range);
            SetFightProp(FightPropType.MoveSpeed, 0);
            SetFightProp(FightPropType.Cost, 0);
        }

        public bool IsInRegion(Position2D pos)
        {
            // TODO: Switch case for each area type
            return true;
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
                Area = new SceneAreaInfo { AreaId = this.areaID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }
    }
}