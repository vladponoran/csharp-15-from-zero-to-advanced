#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.24: the order arrived, and the answer did not
using System.Collections.Concurrent;

var orders = new List<string>();
var done = new ConcurrentDictionary<string, string>();             // key of a request -> what it was answered
int requests = 0;
await using var server = new LocalServer(async context =>
{
    string title = await context.ReadAsync();
    string? key = context.Request.Headers["Idempotency-Key"];
    if (key is null || !done.TryGetValue(key, out string? answer))
    {
        orders.Add(title);
        answer = $"order {orders.Count}: {title}";
        if (key is not null)
        {
            done[key] = answer;
        }
    }
    if (++requests % 2 == 1)
    {
        context.Response.Abort();                                  // every other time, the connection breaks after the work is done
        return;
    }
    await context.SendAsync(answer, 201);
});
using var client = new HttpClient { BaseAddress = server.Address };

Console.WriteLine($"without a key: {await OrderAsync("Dune", null)}; the shop has {string.Join(", ", orders)}");
orders.Clear();
Console.WriteLine($"with a key:    {await OrderAsync("Emma", Guid.NewGuid().ToString())}; the shop has {string.Join(", ", orders)}");

// The key belongs to the order and not to the attempt, so it is the same for both
async Task<string> OrderAsync(string title, string? key)
{
    for (int attempt = 1; ; attempt++)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "orders") { Content = new StringContent(title) };
        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }
        try
        {
            using HttpResponseMessage response = await client.SendAsync(request);
            return $"{(int)response.StatusCode} '{await response.Content.ReadAsStringAsync()}' in attempt {attempt}";
        }
        catch (HttpRequestException) when (attempt < 3)
        {
            // Was the order carried out? From here, nobody can tell
        }
    }
}
