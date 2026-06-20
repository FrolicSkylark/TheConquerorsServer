using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Entity
{
    public class Projectile : BaseEntity
    {
        public uint projectileID { get; } = 0;
        public ProjectileData projectileData { get; }

        public Projectile(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint projectileID) : base(world, controllerID, teamID, pos)
        {
            this.entityType = Server.Game.Enum.EntityType.PROJECTILE;
            this.entityID = world.getNextEntityId(this.entityType);
            this.projectileID = projectileID;
            this.projectileData = GameData.projectileDataMap[projectileID];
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