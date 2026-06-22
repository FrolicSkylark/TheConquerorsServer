using System.Numerics;
using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Game.World
{
    public class Position2D
    {
        public float x { get; set; } = 0;
        public float y { get; set; } = 0;
        public static Position2D ZERO = new Position2D(0, 0);

        public Position2D(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public Shared.Network.Vector2 ToProtoVector()
        {
            return new Shared.Network.Vector2
            {
                X = x,
                Y = y
            };
        }

        public static Position2D FromProtoVector(Shared.Network.Vector2 pos)
        {
            return new Position2D(pos.X, pos.Y);
        }

        public static float Distance(Position2D a, Position2D b)
        {
            return (float)Math.Sqrt(Math.Pow(a.x - b.x, 2) + Math.Pow(a.y - b.y, 2));
        }

        public void set(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public Position2D Add(Position2D a)
        {
            return new Position2D(this.x + a.x, this.y + a.y);
        }
    }
}