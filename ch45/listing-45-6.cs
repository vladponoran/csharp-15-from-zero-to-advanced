#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.6: sending something
using System.Net.Http.Headers;
using System.Text;

await using var server = new LocalServer(async context =>
{
    string body = await context.ReadAsync();
    Console.WriteLine($"{context.Method} {context.Path}, {context.Request.ContentType}, {context.Request.ContentLength64} bytes");
    Console.WriteLine($"    {body.ReplaceLineEndings("\n    ")}");
    await context.SendAsync("thank you", 201);
});
using var client = new HttpClient { BaseAddress = server.Address };

// A text, with its type
using var note = new StringContent("Dune is damaged", Encoding.UTF8, "text/plain");
using HttpResponseMessage response = await client.PostAsync("notes", note);
Console.WriteLine($"-> {(int)response.StatusCode} {response.StatusCode}");

// The fields of a form, as a browser sends them
var fields = new Dictionary<string, string> { ["title"] = "War & Peace", ["days"] = "21" };
(await client.PostAsync("loans", new FormUrlEncodedContent(fields))).Dispose();

// A form with a file: several parts, each with headers of its own
using var cover = new ByteArrayContent(Encoding.ASCII.GetBytes("(a picture)"));
cover.Headers.ContentType = new MediaTypeHeaderValue("image/png");
using var form = new MultipartFormDataContent("the-border") { { new StringContent("Dune"), "title" }, { cover, "cover", "dune.png" } };
(await client.PostAsync("covers", form)).Dispose();

// Nothing
(await client.PostAsync("open", null)).Dispose();
