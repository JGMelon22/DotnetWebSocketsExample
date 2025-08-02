using System.Net.WebSockets;
using System.Text;

ClientWebSocket ws = new();

Console.WriteLine("Connecting to server");

await ws.ConnectAsync(new Uri("ws://localhost:6969/ws"),
    CancellationToken.None);

Console.WriteLine("Connected!");

var receiveTask = Task.Run(async () =>
{
    byte[] buffer = new byte[1024];
    while (true)
    {
        WebSocketReceiveResult result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

        if (result.MessageType == WebSocketMessageType.Close)
        {
            break;
        }

        string message = Encoding.UTF8.GetString(buffer, 0, result.Count);
        Console.WriteLine("Received: " + message);
    }
});

await receiveTask;