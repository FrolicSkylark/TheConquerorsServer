using TheConquerors.Server.Networking;

// Start GameServer with port 9050
var server = new GameServer(9050);
server.Start();
Console.WriteLine("TheConquerors server started on port 9050. Press Ctrl+C to stop.");

bool running = true;
Console.CancelKeyPress += (_, e) => {
    e.Cancel = true;
    running = false;
};

while (running) {
    server.Poll();
    Thread.Sleep(15); // Server tick is 15ms
}

server.Stop();
Console.WriteLine("Server stopped.");