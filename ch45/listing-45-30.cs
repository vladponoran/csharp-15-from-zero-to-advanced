#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.30: three limits, and who has given up
using System.Diagnostics;

await using var server = new LocalServer(async context =>
{
    if (context.Path == "/slow")
    {
        await Task.Delay(1000);
        await context.SendAsync("at last");
        return;
    }
    context.Response.ContentLength64 = 10;                         // the headers at once, and then one character at a time
    for (int i = 0; i < 10; i++)
    {
        await context.Response.OutputStream.WriteAsync(new byte[] { 46 });
        await context.Response.OutputStream.FlushAsync();
        await Task.Delay(100);
    }
});
using var client = new HttpClient { BaseAddress = server.Address, Timeout = TimeSpan.FromMilliseconds(400) };
Console.WriteLine($"limit without a setting: {new HttpClient().Timeout.TotalSeconds} s");

await TryAsync("Timeout of the client", token => client.GetStringAsync("slow", token), CancellationToken.None);

using var impatient = new CancellationTokenSource(200);
await TryAsync("token of the caller", token => client.GetStringAsync("slow", token), impatient.Token);

await TryAsync("slow content", token => client.GetStringAsync("drops", token), CancellationToken.None);

// With ResponseHeadersRead, the limit of the client ends with the headers
await TryAsync("slow content, headers first", async token =>
{
    using HttpResponseMessage response = await client.GetAsync("drops", HttpCompletionOption.ResponseHeadersRead, token);
    return await response.Content.ReadAsStringAsync(token);
}, CancellationToken.None);

using var limit = new CancellationTokenSource(500);
await TryAsync("the same with a token", async token =>
{
    using HttpResponseMessage response = await client.GetAsync("drops", HttpCompletionOption.ResponseHeadersRead, token);
    return await response.Content.ReadAsStringAsync(token);
}, limit.Token);

static async Task TryAsync(string what, Func<CancellationToken, Task<string>> ask, CancellationToken token)
{
    long start = Stopwatch.GetTimestamp();
    string result;
    try
    {
        result = $"'{await ask(token)}'";
    }
    catch (OperationCanceledException e) when (e.InnerException is TimeoutException)
    {
        result = $"too slow: {e.GetType().Name}: {e.Message}";
    }
    catch (OperationCanceledException e)
    {
        result = $"not wanted any more: {e.GetType().Name}, token asked to stop: {token.IsCancellationRequested}";
    }
    Console.WriteLine($"{what}, {Stopwatch.GetElapsedTime(start).TotalMilliseconds:0} ms: {result}");
}
