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

        private Position2D? moveTarget;
        private Queue<Position2D> path = new();
        private int stuckTicks = 0;

        private const float TroopRadius = 0.35f;
        private const float WaypointReachThreshold = 0.1f;
        private const int RepathAfterStuckTicks = 10;
        private const float TickSeconds = 0.1f;
        public bool positionDirty = false;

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
            // TODO: Revamp damage inference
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

            if (moveTarget == null) return;

            if (path.Count == 0)
            {
                RecalculatePath();
                if (path.Count == 0) return;
            }

            MoveAlongPath();
        }

        public void SetMoveTarget(Position2D target)
        {
            moveTarget = new Position2D(target.x, target.y);
            path.Clear();
            stuckTicks = 0;
            RecalculatePath();
        }

        private void RecalculatePath()
        {
            if (moveTarget == null) return;

            List<Position2D>? foundPath = world.pathFindingController.FindPath(
                this.pos,
                moveTarget,
                this.troopData.terrainType
            );

            path.Clear();

            if (foundPath == null || foundPath.Count == 0) return;

            foreach (Position2D point in foundPath)
            {
                path.Enqueue(point);
            }
        }

        private void MoveAlongPath()
        {
            if (path.Count == 0) return;

            Position2D nextWaypoint = path.Peek();

            float dx = nextWaypoint.x - pos.x;
            float dy = nextWaypoint.y - pos.y;
            float dist = MathF.Sqrt(dx * dx + dy * dy);

            if (dist <= WaypointReachThreshold)
            {
                path.Dequeue();

                if (path.Count == 0)
                {
                    if (moveTarget != null && Position2D.Distance(pos, moveTarget) <= WaypointReachThreshold)
                    {
                        moveTarget = null;
                    }
                }

                return;
            }

            float step = GetFightProp(FightPropType.MoveSpeed) * TickSeconds;
            float t = MathF.Min(step / MathF.Max(dist, 0.0001f), 1f);

            Position2D candidate = new Position2D(
                pos.x + dx * t,
                pos.y + dy * t
            );

            candidate = ApplySeparation(candidate);

            if (CanOccupyPosition(candidate))
            {
                pos = candidate;
                positionDirty = true;
                stuckTicks = 0;
            }
            else
            {
                stuckTicks++;

                if (stuckTicks >= RepathAfterStuckTicks)
                {
                    RecalculatePath();
                    stuckTicks = 0;
                }
            }
        }

        private bool CanOccupyPosition(Position2D candidate)
        {
            if (CollidesWithMap(candidate))
                return false;

            if (CollidesWithOtherTroops(candidate))
                return false;

            return true;
        }

        private bool CollidesWithMap(Position2D candidate)
        {
            int tileX = (int)MathF.Round(candidate.x / ServerGameConstants.TILE_SIZE);
            int tileY = (int)MathF.Round(MathF.Abs(candidate.y) / ServerGameConstants.TILE_SIZE);

            TileData tile = world.mapController.GetTileData(tileX, tileY);
            if (tile == null) return true;

            if (tile.blockedByBuilding) return true;

            return !troopData.terrainType.isValidPosition(tile);
        }

        private bool CollidesWithOtherTroops(Position2D candidate)
        {
            foreach (BaseEntity entity in world.entities.Values)
            {
                if (entity.entityID == this.entityID)
                    continue;

                if (entity is not Troop otherTroop)
                    continue;

                float minDist = TroopRadius + TroopRadius;
                if (Position2D.Distance(candidate, otherTroop.pos) < minDist)
                    return true;
            }

            return false;
        }

        private Position2D ApplySeparation(Position2D candidate)
        {
            float pushX = 0f;
            float pushY = 0f;

            foreach (BaseEntity entity in world.entities.Values)
            {
                if (entity.entityID == this.entityID)
                    continue;

                if (entity is not Troop otherTroop)
                    continue;

                float dx = candidate.x - otherTroop.pos.x;
                float dy = candidate.y - otherTroop.pos.y;
                float distSq = dx * dx + dy * dy;

                float minDist = TroopRadius + TroopRadius;
                float minDistSq = minDist * minDist;

                if (distSq <= 0.0001f || distSq > minDistSq)
                    continue;

                float dist = MathF.Sqrt(distSq);
                float overlap = minDist - dist;

                pushX += (dx / dist) * overlap;
                pushY += (dy / dist) * overlap;
            }

            return new Position2D(
                candidate.x + pushX * 0.5f,
                candidate.y + pushY * 0.5f
            );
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



// using TheConquerors.Server.Data;
// using TheConquerors.Server.Data.Excel;
// using TheConquerors.Server.Game.World;
// using TheConquerors.Shared.Network;

// namespace TheConquerors.Server.Game.Entity
// {
//     public class Troop : BaseEntity
//     {
//         public uint troopID { get; } = 0;
//         public TroopData troopData { get; }

//         public Troop(GameWorld world, uint controllerID, uint teamID, Position2D pos, uint troopID) : base(world, controllerID, teamID, pos)
//         {
//             this.entityType = EntityType.Troop;
//             this.entityID = world.getNextEntityId(this.entityType);
//             this.troopID = troopID;
//             this.troopData = GameData.troopDataMap[troopID];
//         }

//         public override SceneEntityInfo ToSceneEntityInfo()
//         {
//             SceneEntityInfo proto = new SceneEntityInfo
//             {
//                 EntityId = this.entityID,
//                 ControllerId = this.controllerID,
//                 TeamId = this.teamID,
//                 EntityType = (Shared.Network.EntityType)this.entityType,
//                 Pos = this.pos.ToProtoVector(),
//                 Troop = new SceneTroopInfo { TroopId = this.troopID }
//             };

//             foreach (var (k, v) in this.fightProps)
//             {
//                 proto.FightPropMap[(uint)k] = v;
//             }

//             return proto;
//         }

//         public override void onCreate()
//         {

//         }

//         public override void onDestroy()
//         {

//         }

//         public override void OnTick()
//         {

//         }
//     }
// }