#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.13: a version for every answer: asking again, and changing without overwriting others
using System.Net;
using System.Net.Http.Headers;

string text = "Dune, 1 copy";
int version = 1;
await using var server = new LocalServer(async context =>
{
    string tag = $"\"v{version}\"";
    if (context.Request.Headers["If-Match"] is string expected && expected != tag)
    {
        await context.SendAsync("somebody was faster", 412);
        return;
    }
    if (context.Method == "PUT")
    {
        text = await context.ReadAsync();
        tag = $"\"v{++version}\"";
    }
    context.Response.Headers["ETag"] = tag;
    if (context.Request.Headers["If-None-Match"] == tag)
    {
        context.Response.StatusCode = 304;
        return;
    }
    await context.SendAsync(text);
});
using var client = new HttpClient { BaseAddress = server.Address };

// Reading: the server sends the content only if it is a new one
string? known = null;
EntityTagHeaderValue? knownTag = null;
await ReadAsync();
await ReadAsync();
text = "Dune, 2 copies";
version++;
await ReadAsync();

// Writing: only if nobody has changed it since
Console.WriteLine($"with the current tag: {(int)await WriteAsync("Dune, 3 copies", knownTag!)}");
Console.WriteLine($"with the same again:  {(int)await WriteAsync("Dune, 4 copies", knownTag!)}");
await ReadAsync();

async Task ReadAsync()
{
    using var request = new HttpRequestMessage(HttpMethod.Get, "books/dune");
    if (knownTag is not null)
    {
        request.Headers.IfNoneMatch.Add(knownTag);
    }
    using HttpResponseMessage response = await client.SendAsync(request);
    string body = await response.Content.ReadAsStringAsync();
    if (response.StatusCode != HttpStatusCode.NotModified)
    {
        (known, knownTag) = (body, response.EnsureSuccessStatusCode().Headers.ETag);
    }
    Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode,-11} {body.Length,2} characters received; known: '{known}' {knownTag}");
}

async Task<HttpStatusCode> WriteAsync(string newText, EntityTagHeaderValue tag)
{
    using var request = new HttpRequestMessage(HttpMethod.Put, "books/dune") { Content = new StringContent(newText) };
    request.Headers.IfMatch.Add(tag);
    using HttpResponseMessage response = await client.SendAsync(request);
    return response.StatusCode;
}
