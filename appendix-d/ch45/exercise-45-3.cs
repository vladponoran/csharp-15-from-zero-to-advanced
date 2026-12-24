#!/usr/bin/env dotnet
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
// Exercise 45.3: a handler that remembers answers
using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Time.Testing;

var clock = new FakeTimeProvider();
var service = new Service { Text = "Dune, 1 copy" };
var cache = new CacheHandler(clock, capacity: 2) { InnerHandler = service };
using var client = new HttpClient(cache) { BaseAddress = new Uri("https://books.example/") };

await AskAsync("the first time", "dune");
await AskAsync("at once again", "dune");
clock.Advance(TimeSpan.FromSeconds(61));
await AskAsync("a minute later", "dune");
await AskAsync("and again", "dune");
service.Text = "Dune, 2 copies";
clock.Advance(TimeSpan.FromSeconds(61));
await AskAsync("after a change", "dune");
await AskAsync("a private page", "private/ana");
await AskAsync("the same again", "private/ana");
await AskAsync("two others", "emma");
await AskAsync("", "kim");
await AskAsync("the oldest is gone", "dune");
(await client.PutAsync("kim", new StringContent("Kim, 5 copies"))).Dispose();
service.Log.Clear();
await AskAsync("after a PUT", "kim");
service.Log.Clear();
string[] many = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => client.GetStringAsync("emma")));
Console.WriteLine($"20 at the same time: {many.Distinct().Count()} different answer(s)");

async Task AskAsync(string when, string path)
{
    service.Log.Clear();
    string text = await client.GetStringAsync(path);
    Console.WriteLine($"{when,-19} {path,-12} {text,-28} {(service.Log is [] ? "no request" : string.Join(", ", service.Log))}");
}

// Remembers answers to GET that have an ETag. While they are fresh (max-age), there is no request; afterwards the server is asked whether they are still right
sealed class CacheHandler(TimeProvider clock, int capacity) : DelegatingHandler
{
    private sealed record Entry(byte[] Content, MediaTypeHeaderValue? Type, EntityTagHeaderValue Tag, long Checked, TimeSpan MaxAge);

    private readonly Lock gate = new();
    private readonly OrderedDictionary<Uri, Entry> entries = [];       // the one that was used last is at the end

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        Uri address = request.RequestUri!;
        if (request.Method != HttpMethod.Get || request.Headers.Authorization is not null)
        {
            HttpResponseMessage other = await base.SendAsync(request, token);
            if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Head)
            {
                lock (gate) { entries.Remove(address); }               // what we know is probably no longer true
            }
            return other;
        }

        Entry? known = Find(address);
        if (known is not null && clock.GetElapsedTime(known.Checked) < known.MaxAge)
        {
            return ToResponse(known, request);
        }
        if (known is not null)
        {
            request.Headers.IfNoneMatch.Clear();
            request.Headers.IfNoneMatch.Add(known.Tag);
        }
        HttpResponseMessage response = await base.SendAsync(request, token);
        TimeSpan maxAge = response.Headers.CacheControl?.MaxAge ?? TimeSpan.Zero;
        if (known is not null && response.StatusCode == HttpStatusCode.NotModified)
        {
            response.Dispose();
            Store(address, known with { Checked = clock.GetTimestamp(), MaxAge = maxAge });
            return ToResponse(known, request);
        }
        if (response.StatusCode == HttpStatusCode.OK && response.Headers.ETag is EntityTagHeaderValue tag && response.Headers.CacheControl?.NoStore != true)
        {
            byte[] content = await response.Content.ReadAsByteArrayAsync(token);         // can be read again by the caller
            Store(address, new Entry(content, response.Content.Headers.ContentType, tag, clock.GetTimestamp(), maxAge));
        }
        return response;
    }

    // A new object for each caller, because each one disposes of its own
    private static HttpResponseMessage ToResponse(Entry entry, HttpRequestMessage request)
    {
        var content = new ByteArrayContent(entry.Content);
        content.Headers.ContentType = entry.Type;
        var response = new HttpResponseMessage { Content = content, RequestMessage = request };
        response.Headers.ETag = entry.Tag;
        return response;
    }

    private Entry? Find(Uri address)
    {
        lock (gate)
        {
            if (entries.Remove(address, out Entry? entry))
            {
                entries.Add(address, entry);
            }
            return entry;
        }
    }

    private void Store(Uri address, Entry entry)
    {
        lock (gate)
        {
            entries.Remove(address);
            entries.Add(address, entry);
            if (entries.Count > capacity)
            {
                entries.RemoveAt(0);
            }
        }
    }
}

// The service, without a network
sealed class Service : HttpMessageHandler
{
    public string Text { get; set; } = "";

    public List<string> Log { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        await Task.Yield();
        string path = request.RequestUri!.AbsolutePath, text = path == "/dune" ? Text : $"about {path}";
        var tag = new EntityTagHeaderValue($"\"{text.Length}-{path.Length}\"");
        bool same = request.Headers.IfNoneMatch.Contains(tag);
        var response = new HttpResponseMessage(same ? HttpStatusCode.NotModified : HttpStatusCode.OK) { Content = new StringContent(same ? "" : text) };
        response.Headers.ETag = tag;
        response.Headers.CacheControl = path.StartsWith("/private") ? new() { NoStore = true } : new() { MaxAge = TimeSpan.FromMinutes(1) };
        lock (Log) { Log.Add($"{request.Method} {(int)response.StatusCode}"); }
        return response;
    }
}
