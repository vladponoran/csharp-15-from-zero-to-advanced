#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.4: an answer is not always a success
using System.Net;

await using var server = new LocalServer(context => context.Path switch
{
    "/books/dune" => context.SendAsync("Dune, Frank Herbert"),
    "/books/secret" => context.SendAsync("only for librarians", 403),
    "/broken" => context.SendAsync("the database is gone", 500),
    _ => context.SendAsync($"there is nothing at {context.Path}", 404),
});
using var client = new HttpClient { BaseAddress = server.Address };

// GetAsync: every answer is an answer
foreach (string path in new[] { "books/dune", "books/dnue", "books/secret", "broken" })
{
    using HttpResponseMessage response = await client.GetAsync(path);
    Console.WriteLine($"{path,-13} {(int)response.StatusCode} {response.StatusCode,-20} {await response.Content.ReadAsStringAsync()}");
}

// GetStringAsync: only a success is an answer
try
{
    await client.GetStringAsync("books/dnue");
}
catch (HttpRequestException e)
{
    Console.WriteLine($"{e.StatusCode}: {e.Message}");
}

// The same with GetAsync, on demand
using HttpResponseMessage broken = await client.GetAsync("broken");
try
{
    broken.EnsureSuccessStatusCode();
}
catch (HttpRequestException e) when (e.StatusCode >= HttpStatusCode.InternalServerError)
{
    Console.WriteLine($"not our mistake: {(int)e.StatusCode!}, and the server says: {await broken.Content.ReadAsStringAsync()}");
}

// A question with a third answer: no such book is a result, everything else is not
Console.WriteLine($"dune: {await FindAsync("dune") ?? "unknown"}, dnue: {await FindAsync("dnue") ?? "unknown"}");

async Task<string?> FindAsync(string name)
{
    using HttpResponseMessage response = await client.GetAsync($"books/{name}");
    return response.StatusCode == HttpStatusCode.NotFound
        ? null
        : await response.EnsureSuccessStatusCode().Content.ReadAsStringAsync();
}
