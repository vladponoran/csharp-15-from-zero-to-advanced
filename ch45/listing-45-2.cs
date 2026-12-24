#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.2: a server for experiments, and the first requests
await using var server = new LocalServer(context => context.Path switch
{
    "/" => context.SendAsync("Welcome to the library"),
    "/time" => context.SendAsync("09:00"),
    "/echo" => context.SendAsync($"{context.Method} {context.Request.Url!.PathAndQuery}"),
    _ => context.SendAsync($"there is nothing at {context.Path}", 404),
});

using var client = new HttpClient();
Console.WriteLine(await client.GetStringAsync(server.Address));
Console.WriteLine(await client.GetStringAsync(new Uri(server.Address, "time")));
Console.WriteLine(await client.GetStringAsync(new Uri(server.Address, "echo?title=Dune&year=1965")));

byte[] bytes = await client.GetByteArrayAsync(new Uri(server.Address, "time"));
Console.WriteLine($"as bytes: {string.Join(" ", bytes)}");
