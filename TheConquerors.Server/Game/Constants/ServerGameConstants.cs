using TheConquerors.Shared.Network;

public class ServerGameConstants
{
    public static readonly uint mapId = 101;

    public static readonly int TILE_SIZE = 1;

    public static readonly float SPAWN_RADIUS = TILE_SIZE * 2f;

    public static readonly int ENTITY_BITWISE_SHIFT_CONSTANT = 21;

    public static readonly uint INITIAL_COIN = 500000;

    public static readonly HashSet<PacketOpCodes> LOOP_PACKET_SET = new()
    {
        PacketOpCodes.PingReq,
        PacketOpCodes.SceneEntityMoveNotify,
        PacketOpCodes.AIEntityStateReportNotify,
        PacketOpCodes.CombatInvocationNotify
    };
}