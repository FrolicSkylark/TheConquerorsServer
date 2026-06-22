using TheConquerors.Server.Game.Player;
using TheConquerors.Server.Game.World;

public class EnemyAIController
{
    private readonly PlayerData player;
    private readonly GameWorld world;

    public EnemyAIController(GameWorld world, PlayerData player)
    {
        this.world = world;
        this.player = player;
    }

    public void OnTick()
    {
        // EvaluateEconomy();
        // EvaluateProduction();
        // EvaluateCombat();
    }
}
