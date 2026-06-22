using System.Collections.Generic;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Client.Game.Skill;
using TheConquerors.Server.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Entity
{
    public abstract class BaseEntity
    {
        public GameWorld world;
        public uint entityID = 0;
        public uint controllerID = 0;
        public uint teamID = 0;
        public Server.Game.Enum.EntityType entityType = Server.Game.Enum.EntityType.INVALID; // Assigned in the subclass
        public Position2D pos = Position2D.ZERO; // Position assigned in the World.cs

        public Server.Game.Enum.TerrainType terrainType = Server.Game.Enum.TerrainType.INVALID; // Load from resources, done in subclasses
        public Dictionary<Server.Game.Enum.FightPropType, float> fightProps = new Dictionary<Server.Game.Enum.FightPropType, float>(); // Fill in World.cs
        public List<Skill.Ability> abilities = new List<Skill.Ability>(); // Fill in World.cs

        public BaseEntity(GameWorld world, uint controllerID, uint teamID, Position2D pos)
        {
            this.world = world;
            this.controllerID = controllerID;
            this.teamID = teamID;
            this.pos = pos;
        }

        public Server.Game.Enum.EntityType getEntityTypeById(uint entityId)
        {
            return (Server.Game.Enum.EntityType)(entityId >> ServerGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT);
        }

        public float GetFightProp(Server.Game.Enum.FightPropType type)
        {
            return fightProps.TryGetValue(type, out float value) ? value : 0f;
        }

        public void SetFightProp(Server.Game.Enum.FightPropType type, float value)
        {
            fightProps[type] = value;
        }

        public void Move(Position2D pos)
        {
            // TODO: Checks bounds and move the unit there
        }

        public void Damage(int damage)
        {
            // [S]
            float curHealthPoints = GetFightProp(Server.Game.Enum.FightPropType.CUR_HP);
            curHealthPoints = Math.Max(curHealthPoints - damage, 0);
            SetFightProp(Server.Game.Enum.FightPropType.CUR_HP, curHealthPoints);

            if (curHealthPoints <= 0)
            {
                //TODO: Destroy itself
            }
            // TODO: [C] Fire deal damage event
        }

        public void Heal(int heal)
        {
            // [S]
            float curHealthPoints = GetFightProp(Server.Game.Enum.FightPropType.CUR_HP);
            curHealthPoints = Math.Min(curHealthPoints + heal, GetFightProp(Server.Game.Enum.FightPropType.MAX_HP));
            SetFightProp(Server.Game.Enum.FightPropType.CUR_HP, curHealthPoints);
            // TODO: [C] Fire heal event
        }

        RetCode CastAbility(int abiliyID)
        {
            // [S]
            // TODO: Implement resource checking if ability cost is 0
            // TODO: Start ability timer
            return RetCode.SUCCESS;
        }

        public abstract SceneEntityInfo ToSceneEntityInfo();

        public abstract void onCreate();

        public abstract void onDestroy();

        public abstract void OnTick();
    }
}