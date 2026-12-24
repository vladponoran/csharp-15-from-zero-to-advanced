#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.12: what the handler does on its own: redirects, compression and cookies
using System.IO.Compression;
using System.Net;
using System.Text;

string longText = string.Concat(Enumerable.Repeat("Dune, Frank Herbert. ", 500));
await using var server = new LocalServer(async context =>
{
    HttpListenerResponse response = context.Response;
    switch (context.Path)
    {
        case "/old-moved" or "/old-temporary":
            response.StatusCode = context.Path == "/old-moved" ? 301 : 307;
            response.RedirectLocation = "/new";
            break;
        case "/new":
            await context.SendAsync($"{context.Method} with '{await context.ReadAsync()}'");
            break;
        case "/long" when context.Request.Headers["Accept-Encoding"]?.Contains("gzip") == true:
            response.Headers["Content-Encoding"] = "gzip";
            await using (var gzip = new GZipStream(response.OutputStream, CompressionLevel.Optimal, leaveOpen: true))
            {
                await gzip.WriteAsync(Encoding.UTF8.GetBytes(longText));
            }
            break;
        case "/long":
            await context.SendAsync(longText);
            break;
        case "/upload":
            using (var copy = new MemoryStream())
            {
                await context.Request.InputStream.CopyToAsync(copy);
                await context.SendAsync($"{copy.Length} bytes, encoding '{context.Request.Headers["Content-Encoding"]}'");
            }
            break;
        case "/login":
            response.Headers["Set-Cookie"] = "reader=2; Path=/";
            break;
        default:
            await context.SendAsync($"cookies: '{context.Request.Headers["Cookie"]}'");
            break;
    }
});

using var normal = new HttpClient { BaseAddress = server.Address };
using var strict = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false }) { BaseAddress = server.Address };
using var packed = new HttpClient(new SocketsHttpHandler { AutomaticDecompression = DecompressionMethods.All }) { BaseAddress = server.Address };

// Redirects
using HttpResponseMessage followed = await normal.GetAsync("old-moved"), told = await strict.GetAsync("old-moved");
Console.WriteLine($"followed: {(int)followed.StatusCode}, now at {followed.RequestMessage!.RequestUri!.AbsolutePath}; not followed: {(int)told.StatusCode} to {told.Headers.Location}");
foreach (string path in new[] { "old-moved", "old-temporary" })
{
    using HttpResponseMessage posted = await normal.PostAsync(path, new StringContent("data"));
    Console.WriteLine($"POST to {path}: arrives as {await posted.Content.ReadAsStringAsync()}");
}

// Compression
using HttpResponseMessage large = await normal.GetAsync("long"), small = await packed.GetAsync("long", HttpCompletionOption.ResponseHeadersRead);
Console.WriteLine($"without compression: {large.Content.Headers.ContentLength} bytes; with it the same text: {await small.Content.ReadAsStringAsync() == longText}");
using HttpResponseMessage sent = await normal.PostAsync("upload", new GZipCompressedContent(new StringContent(longText), CompressionLevel.Optimal));
Console.WriteLine($"sent with compression: {await sent.Content.ReadAsStringAsync()}");

// Cookies
foreach (var (name, client) in new[] { ("normal", normal), ("strict", strict) })
{
    (await client.GetAsync("login")).Dispose();
    Console.WriteLine($"{name}: {await client.GetStringAsync("whoami")}");
}
