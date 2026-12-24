#!/usr/bin/env dotnet
// Listing 45.29: what can go wrong on the way
using System.Net;
using System.Net.Sockets;
using System.Text;

using var client = new HttpClient();
int closedPort;
using (var probe = new TcpListener(IPAddress.Loopback, 0))         // a port that was free a moment ago
{
    probe.Start();
    closedPort = ((IPEndPoint)probe.LocalEndpoint).Port;
}

await TryAsync("the name does not exist", "http://no-such-library.invalid/");
await TryAsync("nobody listens", $"http://127.0.0.1:{closedPort}/");

await WithServerAsync("closed without an answer", "");
await WithServerAsync("not HTTP", "220 mail.example.com ready\r\n");
await WithServerAsync("the content is cut off", "HTTP/1.1 200 OK\r\nContent-Length: 100\r\n\r\nDune, Frank Her");
await WithServerAsync("HTTPS, and the server knows only HTTP", "HTTP/1.1 400 Bad Request\r\n\r\n", "https");
await WithServerAsync("the server has a problem", "HTTP/1.1 500 Internal Server Error\r\nContent-Length: 0\r\n\r\n");

await TryAsync("no address", "books/dune");
await TryAsync("another protocol", "ftp://example.com/");

async Task TryAsync(string what, string address)
{
    Console.WriteLine($"{what}:");
    try
    {
        Console.WriteLine($"    {await client.GetStringAsync(address)}");
    }
    catch (HttpRequestException e)
    {
        Console.WriteLine($"    {e.HttpRequestError}, status {(e.StatusCode is null ? "none" : (int)e.StatusCode)}: {Shorten(e.Message)}");
        for (Exception? inner = e.InnerException; inner is not null; inner = inner.InnerException)
        {
            Console.WriteLine($"    <- {inner.GetType().Name}: {Shorten(inner.Message)}");
        }
    }
    catch (Exception e)
    {
        Console.WriteLine($"    {e.GetType().Name}: {e.Message}");
    }
}

// A server that reads each request, sends these characters, and hangs up
async Task WithServerAsync(string what, string answer, string scheme = "http")
{
    using var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    int connections = 0;
    _ = Task.Run(async () =>
    {
        while (true)
        {
            using TcpClient connection = await listener.AcceptTcpClientAsync();
            connections++;
            await connection.GetStream().ReadAtLeastAsync(new byte[10_000], 1);
            await connection.GetStream().WriteAsync(Encoding.ASCII.GetBytes(answer));
        }
    });
    await TryAsync(what, $"{scheme}://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/");
    if (connections > 1)
    {
        Console.WriteLine($"    ({connections} connections)");
    }
}

string Shorten(string message) => message.Replace($":{closedPort}", ":<port>");
