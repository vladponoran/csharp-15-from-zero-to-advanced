#!/usr/bin/env dotnet
#:include LocalServer.cs
// Exercise 45.1: checking links
using System.Net;

var gate = new Lock();
int now = 0, most = 0;                                             // requests that the server is working on
await using var server = new LocalServer(async context =>
{
    lock (gate) { most = Math.Max(most, ++now); }
    await Task.Delay(50);
    lock (gate) { now--; }
    switch (context.Path)
    {
        case "/dune" or "/emma":
            break;
        case "/old-list":
            context.Response.StatusCode = 301;
            context.Response.RedirectLocation = "/lists/new";
            break;
        case "/report" when context.Method == "HEAD":
            context.Response.StatusCode = 405;                     // exists, but does not know HEAD
            break;
        case "/report":
            await context.SendAsync("a long report");
            break;
        case "/statistics":
            context.Response.StatusCode = 500;
            break;
        case "/crash":
            context.Response.Abort();
            break;
        default:
            context.Response.StatusCode = 404;
            break;
    }
});
string[] links = ["dune", "emma", "dnue", "old-list", "report", "statistics", "crash", "dune", "http://no-such-library.invalid/", "mailto:ana@example.com"];

using var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false }) { BaseAddress = server.Address, Timeout = TimeSpan.FromSeconds(10) };
foreach (var (link, result) in await CheckAsync(client, links, atOnce: 3))
{
    Console.WriteLine($"{link,-32} {result}");
}
Console.WriteLine($"at most {most} at the same time");

// The results have the order of the links. A link that appears several times is asked once
static async Task<List<(string Link, string Result)>> CheckAsync(HttpClient client, string[] links, int atOnce, CancellationToken token = default)
{
    string[] different = [.. links.Distinct()];
    var results = new string[different.Length];
    var options = new ParallelOptions { MaxDegreeOfParallelism = atOnce, CancellationToken = token };
    await Parallel.ForAsync(0, different.Length, options, async (i, t) => results[i] = await CheckOneAsync(client, different[i], t));
    return [.. links.Select(link => (link, results[Array.IndexOf(different, link)]))];
}

static async Task<string> CheckOneAsync(HttpClient client, string link, CancellationToken token)
{
    if (!Uri.TryCreate(client.BaseAddress, link, out Uri? address) || address.Scheme is not ("http" or "https"))
    {
        return "not a web address";
    }
    try
    {
        HttpResponseMessage response = await client.SendAsync(new HttpRequestMessage(HttpMethod.Head, address), token);
        if (response.StatusCode is HttpStatusCode.MethodNotAllowed or HttpStatusCode.NotImplemented)
        {
            response.Dispose();
            response = await client.GetAsync(address, HttpCompletionOption.ResponseHeadersRead, token);        // without the content
        }
        using (response)
        {
            return (int)response.StatusCode switch
            {
                >= 200 and < 300 => "works",
                >= 300 and < 400 => $"moved to {response.Headers.Location}",
                404 or 410 => "missing",
                >= 500 => $"the server has a problem ({(int)response.StatusCode})",
                var other => $"refused ({other})",
            };
        }
    }
    catch (HttpRequestException e)
    {
        return $"no answer ({e.HttpRequestError})";
    }
    catch (OperationCanceledException) when (!token.IsCancellationRequested)
    {
        return "no answer (too slow)";
    }
}
