#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.22: a chain of handlers around every request
await using var server = new LocalServer(context => context.SendAsync($"{context.Path} for {context.Request.Headers["X-Reader"]}"));

var chain = new LogHandler("outer")
{
    InnerHandler = new MemoryHandler
    {
        InnerHandler = new ReaderHandler("Ana")
        {
            InnerHandler = new LogHandler("inner") { InnerHandler = new SocketsHttpHandler() },
        },
    },
};
using var client = new HttpClient(chain) { BaseAddress = server.Address };
Console.WriteLine($"= {await client.GetStringAsync("dune")}\n");
Console.WriteLine($"= {await client.GetStringAsync("dune")}\n");
using HttpResponseMessage posted = await client.PostAsync("dune", null);
Console.WriteLine($"= {await posted.Content.ReadAsStringAsync()}");

// Looks at everything, and changes nothing
sealed class LogHandler(string name) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        Console.WriteLine($"{name}: -> {request.Method} {request.RequestUri!.AbsolutePath} {request.Headers.ToString().Trim()}");
        HttpResponseMessage response = await base.SendAsync(request, token);
        Console.WriteLine($"{name}: <- {(int)response.StatusCode}");
        return response;
    }
}

// Adds something to each request
sealed class ReaderHandler(string reader) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        request.Headers.Add("X-Reader", reader);
        return base.SendAsync(request, token);
    }
}

// Sometimes answers by itself. For one request at a time, and without an end for what it remembers
sealed class MemoryHandler : DelegatingHandler
{
    private readonly Dictionary<Uri, string> known = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        if (request.Method != HttpMethod.Get)
        {
            return await base.SendAsync(request, token);
        }
        if (known.TryGetValue(request.RequestUri!, out string? text))
        {
            return new HttpResponseMessage { RequestMessage = request, Content = new StringContent(text) };
        }
        HttpResponseMessage response = await base.SendAsync(request, token);
        if (response.IsSuccessStatusCode)
        {
            known[request.RequestUri!] = await response.Content.ReadAsStringAsync(token);
        }
        return response;
    }
}
