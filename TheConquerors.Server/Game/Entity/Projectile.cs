using TheConquerors.Server.Data;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Game.Entity;

public class Projectile : BaseEntity {
    public int projectileID { get; } = 0;
    public ProjectileData projectileData { get; }

    public Projectile(int controllerID, int teamID, int projectileID) : base(controllerID, teamID) {
        this.entityType = EntityType.PROJECTILE;
        this.projectileID = projectileID;
        this.projectileData = GameData.projectileDataMap[projectileID];
    }
}