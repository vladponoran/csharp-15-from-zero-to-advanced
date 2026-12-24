#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.10: real requests, one after another and at the same time
using System.Diagnostics;

var gate = new Lock();
int now = 0, most = 0;                                             // requests that the server is working on
await using var server = new LocalServer(async context =>
{
    lock (gate) { most = Math.Max(most, ++now); }
    await Task.Delay(100);                                         // a service that has to think
    lock (gate) { now--; }
    await context.SendAsync($"answer {context.Request.QueryString["n"]}");
});
string[] addresses = [.. Enumerable.Range(1, 20).Select(n => $"{server.Address}?n={n}")];

using var client = new HttpClient();
await client.GetStringAsync(server.Address);

await MeasureAsync("one after another", async () =>
{
    var answers = new List<string>();
    foreach (string address in addresses)
    {
        answers.Add(await client.GetStringAsync(address));
    }
    return answers;
});
await MeasureAsync("all at the same time", async () => await Task.WhenAll(addresses.Select(a => client.GetStringAsync(a))));

using var polite = new HttpClient(new SocketsHttpHandler { MaxConnectionsPerServer = 4 });
await MeasureAsync("at most 4 connections", async () => await Task.WhenAll(addresses.Select(a => polite.GetStringAsync(a))));

await MeasureAsync("at most 4 requests", async () =>
{
    var answers = new string[addresses.Length];
    await Parallel.ForAsync(0, addresses.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, async (i, token) =>
        answers[i] = await client.GetStringAsync(addresses[i], token));
    return answers;
});

async Task MeasureAsync(string name, Func<Task<IReadOnlyList<string>>> work)
{
    most = 0;
    long start = Stopwatch.GetTimestamp();
    IReadOnlyList<string> answers = await work();
    double time = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    Console.WriteLine($"{name,-22} {answers.Count} answers from '{answers[0]}' to '{answers[^1]}', at most {most,2} at once, {time,5:0} ms");
}
