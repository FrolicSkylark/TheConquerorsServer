namespace TheConquerors.Server.Game.World;

public class Position2D
{
    private float x { get; set; } = 0;
    private float y { get; set; } = 0;
    public static Position2D ZERO = new Position2D();

    static float distance(Position2D a, Position2D b)
    {
        return (float)Math.Sqrt(Math.Pow(a.x - b.x, 2) + Math.Pow(a.y - b.y, 2));
    }
}