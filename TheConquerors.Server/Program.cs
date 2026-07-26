using TheConquerors.Server.Network;
using TheConquerors.Server.Data;

// Load static game data first
var resourceLoader = new ResourceLoader();

// Start GameServer with port 9060
var server = new GameServer(ServerDebugConstants.PORT_NO);
Console.WriteLine($"TheConquerors server started on port {ServerDebugConstants.PORT_NO}. Press Ctrl+C to stop.");

bool running = true;
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    running = false;
};

var worldTickInterval = TimeSpan.FromMilliseconds(100);
var nextWorldTick = DateTime.UtcNow + worldTickInterval;

while (running)
{
    server.Poll();

    if (DateTime.UtcNow >= nextWorldTick)
    {
        server.OnTick();
        nextWorldTick += worldTickInterval;
    }

    Thread.Sleep(15); // Network poll tick
}

server.Stop();
Console.WriteLine("Server stopped.");