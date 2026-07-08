namespace TheConquerors.Shared.Network;

public enum PacketOpCodes : ushort
{
    // Convention: Req [Client -> Server], Rsp [Server -> Client], Notify [Both Ways]
    // Login Sequence: PlayerLoginReq -> PlayerLoginRsp
    // Creating New Game: CreateSceneReq -> PlayerEnterSceneNotify(Client to clear all map vars) -> CreateSceneRsp -> EnterSceneReadyReq -> PlayerDataNotify -> SceneDataNotify -> SceneEntityAppearNotify -> WorldPlayerNotify -> AIClientStateNotify -> EnterSceneReadyRsp
    // Joining exisiting Game: JoinSceneReq -> PlayerEnterSceneNotify(Client to clear all map vars) -> JoinSceneRsp -> Same as Above

    // TODO: Add ClientStateNotify to login sequence

    None = 0,
    PlayerLoginReq = 1001,
    PlayerLoginRsp = 1002,
    PingReq = 1003,
    PingRsp = 1004,

    CreateSceneReq = 2001,
    CreateSceneRsp = 2002,
    JoinSceneReq = 2003,
    JoinSceneRsp = 2004,
    EnterSceneReadyReq = 2005,
    EnterSceneReadyRsp = 2006,
    AddAiReq = 2007,
    AddAiRsp = 2008,

    PlayerEnterSceneNotify = 3001,
    PlayerDataNotify = 3002,
    SceneDataNotify = 3003,
    SceneEntityAppearNotify = 3004,
    SceneEntityDisappearNotify = 3005,
    SceneEntityMoveNotify = 3006,
    FightPropUpdateNotify = 3007,
    //PlayerPropUpdateNotify = 3008,
    CombatInvocationNotify = 3009,
    BuildingDataNotify = 3010,
    EnterScenePeerNotify = 3011,
    WorldPlayerNotify = 3012,
    AIClientStateNotify = 3013,
    AIEntityStateReportNotify = 3014,
    ServerDisconnectClientNotify = 3015,

    CastAbilityReq = 4001,
    CastAbilityNotify = 4002,
    CastAbilityRsp = 4003,
    // Place building: PlaceBuildingReq -> PlayerPropNotify -> SceneEntityAppearNotify -> PlaceBuildingRsp
    PlaceBuildingReq = 4004,
    PlaceBuildingRsp = 4005,
    // Train troops: TrainTroopReq -> PlayerDataNotify -> BuildingDataNotify -> TrainTroopRsp
    TrainTroopReq = 4006,
    TrainTroopRsp = 4007,

    GameSettleNotify = 5001
}