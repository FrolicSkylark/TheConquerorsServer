using LiteNetLib;

namespace TheConquerors.Server.Networking;

public class ClientSession {
    public NetPeer Peer { get; }
    public uint PlayerId { get; set; }
    public string PlayerName { get; set; } = "";
    public uint WorldId { get; set; }
    public bool IsLoggedIn { get; set; }

    public ClientSession(NetPeer peer) {
        Peer = peer;
    }
}