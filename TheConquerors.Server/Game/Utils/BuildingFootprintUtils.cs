public static class BuildingFootprintUtils
{
    public static void GetFootprintBounds(int anchorX, int anchorY, int width, int height,
        out int minX, out int maxX, out int minY, out int maxY)
    {
        int minOffsetX = -((width - 1) / 2);
        int maxOffsetX = width / 2;

        int minOffsetY = -((height - 1) / 2);
        int maxOffsetY = height / 2;

        minX = anchorX + minOffsetX;
        maxX = anchorX + maxOffsetX;
        minY = anchorY + minOffsetY;
        maxY = anchorY + maxOffsetY;
    }
}