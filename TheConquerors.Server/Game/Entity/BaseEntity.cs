using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Game.Skill;
using TheConquerors.Server.Game.World;

namespace TheConquerors.Server.Game.Entity;

public abstract class BaseEntity {
    public int entityID { get; } = 0;
    public int controllerID { get; } = 0;
    public int teamID { get; } = 0;
    public EntityType entityType = EntityType.INVALID; // Assigned in the subclass
    public Position2D pos = Position2D.ZERO; // Position assigned in the World.cs

    public TerrainType terrainType = TerrainType.INVALID; // Load from resources, done in subclasses
    public Dictionary<FightPropType, float> fightProps = new Dictionary<FightPropType, float>(); // Fill in World.cs
    public List<Ability> abilities = new List<Ability>(); // Fill in World.cs

    public BaseEntity(int controllerID, int teamID) {
        // entityID = World.getNextEntityId();
        this.controllerID = controllerID;
        this.teamID = teamID;
    }

    public float GetFightProp(FightPropType type) {
        return fightProps.TryGetValue(type, out float value) ? value : 0f;
    }

    public void SetFightProp(FightPropType type, float value) {
        fightProps[type] = value;
    }

    public void Move(Position2D pos) {
        // TODO: Checks bounds and move the unit there
    }

    public void Damage(int damage) {
        // [S]
        float curHealthPoints = GetFightProp(FightPropType.CUR_HP);
        curHealthPoints = Math.Max(curHealthPoints - damage, 0);
        SetFightProp(FightPropType.CUR_HP, curHealthPoints);

        if (curHealthPoints <= 0) {
            //TODO: Destroy itself
        }
        // TODO: [C] Fire deal damage event
    }

    public void Heal(int heal) {
        // [S]
        float curHealthPoints = GetFightProp(FightPropType.CUR_HP);
        curHealthPoints = Math.Min(curHealthPoints + heal, GetFightProp(FightPropType.MAX_HP));
        SetFightProp(FightPropType.CUR_HP, curHealthPoints);
        // TODO: [C] Fire heal event
    }

    RetCode CastAbility(int abiliyID) {
        // [S]
        // TODO: Implement resource checking if ability cost is 0
        // TODO: Start ability timer
        return RetCode.SUCCESS;
    }
}
