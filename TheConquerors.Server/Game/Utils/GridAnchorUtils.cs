using TheConquerors.Server.Game.World;

public static class GridAnchorUtils
{
    public static void GetAnchorFromWorldPosition(
        Position2D pos,
        int width,
        int height,
        float tileSize,
        out int anchorX,
        out int anchorY)
    {
        float gridX = pos.x / tileSize;
        float gridY = -pos.y / tileSize;

        bool evenX = width % 2 == 0;
        bool evenY = height % 2 == 0;

        anchorX = evenX
            ? (int)MathF.Floor(gridX)
            : (int)MathF.Round(gridX);

        anchorY = evenY
            ? (int)MathF.Floor(gridY)
            : (int)MathF.Round(gridY);
    }
}