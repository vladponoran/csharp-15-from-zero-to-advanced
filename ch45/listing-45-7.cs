#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.7: a method says what is meant
var shelf = new Dictionary<string, string>();
await using var server = new LocalServer(async context =>
{
    string name = context.Path[1..], body = await context.ReadAsync();
    switch (context.Method)
    {
        case "GET" or "HEAD" when shelf.TryGetValue(name, out string? text):
            context.Response.ContentLength64 = text.Length;
            await (context.Method == "GET" ? context.SendAsync(text) : Task.CompletedTask);
            break;
        case "PUT":
            bool isNew = !shelf.ContainsKey(name);
            shelf[name] = body;
            context.Response.StatusCode = isNew ? 201 : 204;
            break;
        case "PATCH" when shelf.ContainsKey(name):
            shelf[name] += body;
            context.Response.StatusCode = 204;
            break;
        case "DELETE":
            context.Response.StatusCode = shelf.Remove(name) ? 204 : 404;
            break;
        case "GET" or "HEAD" or "PATCH":
            context.Response.StatusCode = 404;
            break;
        default:
            context.Response.StatusCode = 405;
            context.Response.Headers["Allow"] = "GET, HEAD, PUT, PATCH, DELETE";
            break;
    }
});
using var client = new HttpClient { BaseAddress = server.Address };

await SendAsync(HttpMethod.Get, "dune");
await SendAsync(HttpMethod.Put, "dune", "Dune");
await SendAsync(HttpMethod.Put, "dune", "Dune");                   // twice the same
await SendAsync(HttpMethod.Patch, "dune", ", 1965");
await SendAsync(HttpMethod.Patch, "dune", ", 1965");               // and here twice is not once
await SendAsync(HttpMethod.Get, "dune");
await SendAsync(HttpMethod.Head, "dune");
await SendAsync(HttpMethod.Delete, "dune");
await SendAsync(HttpMethod.Delete, "dune");
await SendAsync(new HttpMethod("LEND"), "dune");

async Task SendAsync(HttpMethod method, string path, string? text = null)
{
    using var request = new HttpRequestMessage(method, path) { Content = text is null ? null : new StringContent(text) };
    using HttpResponseMessage response = await client.SendAsync(request);
    string body = await response.Content.ReadAsStringAsync();
    Console.WriteLine($"{method,-6} {text,-8} -> {(int)response.StatusCode} {response.StatusCode,-16} length {response.Content.Headers.ContentLength ?? 0,2} '{body}' "
        + string.Join(", ", response.Content.Headers.Allow));
}
