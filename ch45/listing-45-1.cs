// Listing 45.1: what really goes over the wire
using System.Net;
using System.Net.Sockets;
using System.Text;

// A server that understands nothing: it prints what arrives, and always sends the same answer
using var listener = new TcpListener(IPAddress.Loopback, 0);       // port 0 means: any port that is free
listener.Start();
int port = ((IPEndPoint)listener.LocalEndpoint).Port;
Task server = AnswerOnceAsync();

using var client = new HttpClient();
string text = await client.GetStringAsync($"http://127.0.0.1:{port}/books/dune?details=yes#reviews");
await server;
Console.WriteLine($"GetStringAsync returned '{text}'");

async Task AnswerOnceAsync()
{
    using TcpClient connection = await listener.AcceptTcpClientAsync();
    using var reader = new StreamReader(connection.GetStream(), Encoding.ASCII);
    while (await reader.ReadLineAsync() is string line)
    {
        Console.WriteLine($"client: [{line.Replace($"{port}", "<port>")}]");
        if (line == "")
        {
            break;                                                 // an empty line ends the headers
        }
    }

    string[] answer = ["HTTP/1.1 200 OK", "Content-Type: text/plain", "Content-Length: 19", "", "Dune, Frank Herbert"];
    Array.ForEach(answer, line => Console.WriteLine($"server: [{line}]"));
    await connection.GetStream().WriteAsync(Encoding.ASCII.GetBytes(string.Join("\r\n", answer)));
}
