using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Game.Entity
{
    public class Projectile : BaseEntity
    {
        public uint projectileID { get; } = 0;
        public ProjectileData projectileData { get; }

        public Projectile(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint projectileID) : base(world, controllerID, teamID, pos)
        {
            this.entityType = EntityType.Projectile;
            this.entityID = world.getNextEntityId(this.entityType);
            this.projectileID = projectileID;
            this.projectileData = GameData.projectileDataMap[projectileID];
            this.terrainType = projectileData.terrainType;
            this.FillFightProps();
        }

        public override void FillFightProps()
        {
            if (projectileData == null) return;
            SetFightProp(FightPropType.MaxHp, float.MaxValue);
            SetFightProp(FightPropType.CurHp, float.MaxValue);
            SetFightProp(FightPropType.Attack, projectileData.damage);
            SetFightProp(FightPropType.Defense, 0);
            SetFightProp(FightPropType.Range, projectileData.range);
            SetFightProp(FightPropType.MoveSpeed, projectileData.speed);
            SetFightProp(FightPropType.Cost, 0);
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
                Projectile = new SceneProjectileInfo { ProjectileId = this.projectileID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }
    }
}