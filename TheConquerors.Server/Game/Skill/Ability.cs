public class Ability {
    private int abilityID { get; } = 0 ;
    private AbilityType type { get; } = AbilityType.INVALID;
    private float cost { get; } = 0f;
    private float cooldown { get; set; } = 0f;
    private AbilityLimitType limitType { get; } = AbilityLimitType.INVALID;
    private TargetType targetRequirement = TargetType.INVALID;

    void startTimer() {
        
    }

    void doEffect() {
        // TODO: Read from resource list
    }
}