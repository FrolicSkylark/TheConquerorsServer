namespace TheConquerors.Server.Game.Enum
{
    public enum RetCode
    {
        SUCCESS = 0,
        INTERNAL_SERVER_ERROR = 1,
        INSUFFICIENT_RESOURCE = 2,
        INVALID_PLACEMENT_OVERLAP = 3,
        INVALID_PLACEMENT_BOUNDS = 4,
        INVALID_PLACEMENT_TERRAIN = 5
    }
}