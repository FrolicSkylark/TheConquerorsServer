using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Game.Entity
{
    public abstract class BaseEntity
    {
        public GameWorld world;
        public uint entityID = 0;
        public uint controllerID = 0;
        public uint teamID = 0;
        public EntityType entityType = EntityType.Invalid; // Assigned in the subclass
        public Position2D pos = Position2D.ZERO; // Position assigned in the World.cs

        public Enum.TerrainType terrainType = Enum.TerrainType.INVALID;
        public Dictionary<FightPropType, float> fightProps = new Dictionary<FightPropType, float>();
        public List<Skill.Ability> abilities = new List<Skill.Ability>();

        public BaseEntity(GameWorld world, uint controllerID, uint teamID, Position2D pos)
        {
            this.world = world;
            this.controllerID = controllerID;
            this.teamID = teamID;
            this.pos = pos;
        }

        public EntityType getEntityTypeById(uint entityId)
        {
            return (EntityType)(entityId >> ServerGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT);
        }

        public float GetFightProp(FightPropType type)
        {
            return fightProps.TryGetValue(type, out float value) ? value : 0f;
        }

        public void SetFightProp(FightPropType type, float value)
        {
            fightProps[type] = value;
        }

        public void Move(Position2D pos)
        {
            // TODO: Checks bounds and move the unit there
        }

        public void Damage(float damage)
        {
            float curHealthPoints = GetFightProp(FightPropType.CurHp);
            curHealthPoints = Math.Max(curHealthPoints - damage, 0);
            SetFightProp(FightPropType.CurHp, curHealthPoints);

            if (curHealthPoints <= 0)
            {
                this.world.removeEntity(this);
            }

            // Update client of new FightPropType
            FightPropUpdateNotify notify = new FightPropUpdateNotify { EntityId = entityID };
            notify.FightPropMap[(uint)FightPropType.CurHp] = curHealthPoints;

            world.SendAll(notify, false);
        }

        public void Heal(int heal)
        {
            float curHealthPoints = GetFightProp(FightPropType.CurHp);
            curHealthPoints = Math.Min(curHealthPoints + heal, GetFightProp(FightPropType.MaxHp));
            SetFightProp(FightPropType.CurHp, curHealthPoints);
            // TODO: [C] Fire heal event
        }

        Retcode CastAbility(int abiliyID)
        {
            // [S]
            // TODO: Implement resource checking if ability cost is 0
            // TODO: Start ability timer
            return Retcode.Success;
        }

        public virtual void FillFightProps()
        {
        }

        public virtual void onCreate()
        {
        }

        public virtual void onDestroy()
        {
            foreach (Skill.Ability ability in abilities)
            {
                ability.OnDeath();
            }
        }

        public virtual void OnTick()
        {
            foreach (Skill.Ability ability in abilities)
            {
                ability.OnTick();
            }
        }

        public abstract SceneEntityInfo ToSceneEntityInfo();
    }
}