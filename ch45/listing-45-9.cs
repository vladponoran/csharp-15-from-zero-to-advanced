#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.9: one client or many: counting the connections
using System.Collections.Concurrent;
using System.Diagnostics;

var ports = new ConcurrentDictionary<int, int>();                  // the port of the client -> requests that came from it
await using var server = new LocalServer(context =>
{
    ports.AddOrUpdate(context.Request.RemoteEndPoint.Port, 1, (_, count) => count + 1);
    return context.SendAsync("Dune");
});

using (var warm = new HttpClient())
{
    await warm.GetStringAsync(server.Address);
}

await MeasureAsync("one client", async () =>
{
    using var client = new HttpClient();
    for (int i = 0; i < 200; i++)
    {
        await client.GetStringAsync(server.Address);
    }
});
await MeasureAsync("a new client each time", async () =>
{
    for (int i = 0; i < 200; i++)
    {
        using var client = new HttpClient();
        await client.GetStringAsync(server.Address);
    }
});
await MeasureAsync("new clients, one handler", async () =>
{
    using var handler = new SocketsHttpHandler();
    for (int i = 0; i < 200; i++)
    {
        using var client = new HttpClient(handler, disposeHandler: false);
        await client.GetStringAsync(server.Address);
    }
});
await MeasureAsync("a handler with short-lived connections", async () =>
{
    using var client = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMilliseconds(200) });
    for (int i = 0; i < 10; i++)
    {
        await client.GetStringAsync(server.Address);
        await Task.Delay(100);
    }
});

async Task MeasureAsync(string name, Func<Task> work)
{
    ports.Clear();
    long start = Stopwatch.GetTimestamp();
    await work();
    Console.WriteLine($"{name,-38} {ports.Values.Sum()} requests over {ports.Count,3} connection(s), {Stopwatch.GetElapsedTime(start).TotalMilliseconds,5:0} ms");
}
