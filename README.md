# The Conquerors Server

The C# game server for [The Conquerors](https://github.com/FrolicSkylark/The-Conquerors), a 2D real-time strategy game built with Unity. It supports single-player battles against AI and multiplayer matches, managing players, game worlds, resources, spawning, and game-state updates.

The server communicates with Unity clients over **UDP using LiteNetLib**, with **Protocol Buffers** for messages. One server can manage multiple game worlds. The Unity client handles rendering and local simulation.

Created by **Lim Jing Run** (Project 6900).

## Run the server

Install the **.NET 10 SDK**, then run these commands from the repository root:

```sh
dotnet build
dotnet run --project TheConquerors.Server
```

On Windows, you can also use `build.bat` followed by `run.bat`.

The server listens on **UDP port 9050**. Leave the terminal open while playing and press **Ctrl+C** to stop it. Start the server before launching the game, including for single-player mode.

If you use the included `TheConquerors.Server.zip`, extract the entire archive and run `TheConquerors.Server.exe`. A framework-dependent build needs the .NET 10 runtime installed. Keep the accompanying `Data` and `Maps` folders with the server files.

## Multiplayer setup

Both players must connect to the **same server**. Creating a world in the game does not start the server program automatically.

### 1. Set the client connection

On each player's computer, edit the game's `ServerExcelConfigData.json`:

- **Unity project:** `Assets/StreamingAssets/ServerExcelConfigData.json`
- **Windows game build:** `<GameName>_Data/StreamingAssets/ServerExcelConfigData.json`

```json
{
  "serverIp": "127.0.0.1",
  "serverPort": 9050
}
```

Use `127.0.0.1` only when the game and server run on the same computer. Restart the game after changing this file.

### 2. Choose your network setup

**Same computer:** Start one server and two game clients, both using `127.0.0.1` and port `9050`. For example, use one standalone game build and one Unity Editor instance.

**Same Wi-Fi or LAN:**

1. Start the server on the host computer.
2. Run `ipconfig` on the host and find the IPv4 address of its active Wi-Fi or Ethernet adapter.
3. Set `serverIp` on the other computer to that address, for example `192.168.1.100`.
4. Allow inbound **UDP 9050** through the host's firewall. Both computers must be able to communicate on the local network.

**Different networks / internet:**

1. Start the server and allow inbound **UDP 9050** through its firewall.
2. In the host router, forward external **UDP 9050** to the server computer's local IPv4 address on **UDP 9050**. Keep that local address stable, for example with a DHCP reservation.
3. Give remote players the host's public IP address. They set it as `serverIp` and keep `serverPort` at `9050`.
4. A player on the server computer can continue to use `127.0.0.1`.

If the host is behind carrier-grade NAT (CGNAT), ordinary router port forwarding may not work. Use a shared VPN network that permits connections between players, or run the server on a machine with a reachable public IP.

### 3. Create and join a match

1. Both players launch the game and enter their player names.
2. One player selects **Create World** and chooses a map.
3. That player shares the **World ID** displayed in-game. The server console also logs the ID when the world is created.
4. The other player selects **Join World** and enters the same World ID.

For a solo game, select **Single Player** and choose a map instead. The server still needs to be running.

## Troubleshooting

- **Cannot connect:** Check that the server is running, the client IP is correct, and UDP port `9050` is allowed through the firewall. `127.0.0.1` always refers to the player's own computer.
- **Can connect locally but not over the internet:** Check the router's UDP forwarding rule, public IP, and whether the host is behind CGNAT.
- **Cannot join a world:** Confirm both players use the same server and that the World ID still exists. The current join screen accepts IDs from `1` to `999`.
- **Missing data or maps:** Keep the full server output together. Building from source copies the files from `TheConquerors.Data` into the output folders.

## Development notes

- `TheConquerors.Server` contains the server and game logic.
- `TheConquerors.Shared` contains shared network messages and protocol definitions.
- `TheConquerors.Data` contains game configuration and map files.
- The listening port is set in `TheConquerors.Server/Game/Constants/ServerDebugConstants.cs`. If you change it, rebuild the server and update the client configuration and network rules to match.

Generated Protocol Buffer C# files are already included. If you change the `.proto` definitions, install `protoc` and regenerate them from the repository root:

```sh
protoc --csharp_out=TheConquerors.Shared/Network --proto_path=TheConquerors.Shared/Network Define.proto Message.proto
```

Rebuild afterward and update the Unity client's `Assets/Plugins/TheConquerors.Shared.dll` with the rebuilt shared library so both sides use matching message definitions.

## Project links

- [Unity game repository](https://github.com/FrolicSkylark/The-Conquerors)
- [Project poster (Google Drive)](https://drive.google.com/file/d/1KrFQzXFww3sx7yOFvJwo7zzJj3z-ekHN/view?usp=sharing)
- [Full project README (Google Drive)](https://drive.google.com/file/d/1dxGkfK0SJTe0ENGnJqkOFE29sbGY20Yi/view?usp=sharing)
