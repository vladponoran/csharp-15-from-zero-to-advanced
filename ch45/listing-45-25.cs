#!/usr/bin/env dotnet
#:package Microsoft.Extensions.Http@11.0.1
#:include LocalServer.cs
// Listing 45.25: a factory for clients
using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;

var ports = new ConcurrentDictionary<int, bool>();
await using var server = new LocalServer(context =>
{
    ports[context.Request.RemoteEndPoint.Port] = true;
    return context.SendAsync($"{context.Request.UserAgent} asks for {context.Path}");
});

// 1. The recipes: what a client with this name looks like
var services = new ServiceCollection();
services.AddHttpClient("books", client =>
{
    client.BaseAddress = new Uri(server.Address, "books/");
    client.DefaultRequestHeaders.Add("User-Agent", "ReadingRoom/1.0");
    client.Timeout = TimeSpan.FromSeconds(5);
});
services.AddHttpClient("weather", client => client.BaseAddress = new Uri(server.Address, "weather/"))
    .SetHandlerLifetime(TimeSpan.FromSeconds(1));                  // the shortest that is allowed; the default is two minutes

// 2. The kitchen, which prepares objects according to the recipes
await using ServiceProvider provider = services.BuildServiceProvider();
IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

// 3. A new client each time, which may be thrown away
HttpClient first = factory.CreateClient("books"), second = factory.CreateClient("books");
Console.WriteLine($"{await first.GetStringAsync("dune")}; the same client: {ReferenceEquals(first, second)}");
for (int i = 0; i < 100; i++)
{
    using HttpClient client = factory.CreateClient("books");
    await client.GetStringAsync("dune");
}
Console.WriteLine($"101 requests with 101 clients over {ports.Count} connection(s)");

ports.Clear();
for (int i = 0; i < 3; i++)
{
    using HttpClient client = factory.CreateClient("weather");
    await client.GetStringAsync("today");
    await Task.Delay(1200);
}
Console.WriteLine($"three requests, each after the end of a handler's life: {ports.Count} connection(s)");

using HttpClient unknown = factory.CreateClient("boks");
Console.WriteLine($"a name with a mistake: base address '{unknown.BaseAddress}', limit {unknown.Timeout.TotalSeconds} s");
