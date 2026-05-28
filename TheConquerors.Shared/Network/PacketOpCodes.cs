namespace TheConquerors.Shared.Network;

public enum PacketOpCodes : ushort {
    // Convention: Req [Client -> Server], Rsp [Server -> Client], Notify [Both Ways]
    // Login Sequence: PlayerLoginReq -> PlayerDataNotify -> PlayerLoginRsp
    // Creating New Game: EnterSceneReadyReq -> SceneDataNotify -> SceneEntityAppearNotify -> EnterSceneReadyRsp
    // Joining exisiting Game: JoinSceneReq -> PlayerEnterSceneNotify -> JoinSceneRsp -> EnterSceneReadyReq -> SceneDataNotify -> SceneEntityAppearNotify -> EnterSceneReadyRsp
    None = 0,
    PlayerLoginReq = 1001,
    PlayerLoginRsp = 1002,

    CreateSceneReq = 2001,
    CreateSceneRsp = 2002,
    JoinSceneReq = 2003,
    JoinSceneRsp = 2004,
    EnterSceneReadyReq = 2005,
    EnterSceneReadyRsp = 2006,
    
    PlayerEnterSceneNotify = 3001,
    PlayerDataNotify = 3002,
    SceneDataNotify = 3003,
    SceneEntityAppearNotify = 3004,
    SceneEntityDisappearNotify = 3005,
    SceneEntityMoveNotify = 3006,
    FightPropUpdateNotify = 3007,
    PlayerPropUpdateNotify = 3008,
    CombatInvocationNotify = 3009,

    CastAbilityReq = 4001,
    CastAbilityNotify = 4002,
    CastAbilityRsp = 4003,
    // Place building: PlaceBuildingReq -> PlayerPropNotify -> SceneEntityAppearNotify -> PlaceBuildingRsp
    PlaceBuildingReq = 4004,
    PlaceBuildingRsp = 4005,

    GameSettleNotify = 5001
}