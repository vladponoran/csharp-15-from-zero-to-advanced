#!/usr/bin/env dotnet
#:include LocalServer.cs
// Exercise 45.5: repair work, the correct version
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

var orders = new List<string>();
var keys = new HashSet<string>();
int busy = 0, now = 0, most = 0;
var gate = new Lock();
await using var server = new LocalServer(async context =>
{
    if (busy > 0)
    {
        busy--;
        await context.SendAsync("busy", 503);
        return;
    }
    switch (context.Method, context.Path)
    {
        case ("GET", "/api/v1/books") when context.Request.QueryString["title"] == "Q&A":
            await context.SendJsonAsync("""{"title":"Q&A","year":2005}""");
            break;
        case ("GET", "/api/v1/profile"):
            await context.SendAsync(context.Request.Headers["Authorization"] ?? "nobody");
            break;
        case ("POST", "/api/v1/orders"):
            string order = await context.ReadAsync();
            if (keys.Add(context.Request.Headers["Idempotency-Key"] ?? $"{keys.Count}"))
            {
                orders.Add(order);
            }
            if (orders.Count == keys.Count && keys.Count == 1 && context.Request.Headers["X-Attempt"] == "1")
            {
                context.Response.Abort();                          // the order is stored, and the answer gets lost
            }
            break;
        case ("GET", var path) when path.StartsWith("/api/v1/covers/"):
            lock (gate) { most = Math.Max(most, ++now); }
            await Task.Delay(30);
            lock (gate) { now--; }
            await context.SendAsync($"cover {path.Split('/')[^1]}");
            break;
        default:
            await context.SendAsync("", 404);
            break;
    }
});

using var http = new HttpClient { BaseAddress = new Uri(server.Address, "api/v1/"), Timeout = TimeSpan.FromSeconds(10) };      // one, for the whole program
var shop = new Shop(http);

Console.WriteLine($"found:   {await shop.FindAsync("Q&A")}, {(await shop.FindAsync("Dune"))?.ToString() ?? "no such book"}");
busy = 1;
try
{
    await shop.FindAsync("Q&A");
}
catch (HttpRequestException e)
{
    Console.WriteLine($"busy:    {(int)e.StatusCode!}, which does not mean that there is no such book");
}
string[] profiles = await Task.WhenAll(shop.ProfileAsync("token-of-ana"), shop.ProfileAsync("token-of-ion"));
Console.WriteLine($"profile: {string.Join(", ", profiles)}");
await shop.OrderAsync(new Book("Dune", 1965));
Console.WriteLine($"orders:  {string.Join(", ", orders)}");

string folder = Directory.CreateDirectory("files-ex-45-5").FullName;
await shop.SaveCoversAsync([.. Enumerable.Range(1, 12).Select(n => $"{n:00}")], folder);
Console.WriteLine($"covers:  {Directory.GetFiles(folder, "*.png").Length} files, at most {most} requests at once, '{File.ReadAllText(Path.Combine(folder, "07.png"))}'");
Directory.Delete(folder, recursive: true);

public record Book(string Title, int Year);

public sealed class Shop(HttpClient http)
{
    // Null: there is no such book. Everything else that goes wrong is an exception
    public async Task<Book?> FindAsync(string title, CancellationToken token = default)
    {
        using HttpResponseMessage response = await http.GetAsync($"books?title={Uri.EscapeDataString(title)}", token);
        return response.StatusCode == HttpStatusCode.NotFound
            ? null
            : await response.EnsureSuccessStatusCode().Content.ReadFromJsonAsync(Json.Default.Book, token);
    }

    // The token belongs to the request, because several readers use the same client
    public async Task<string> ProfileAsync(string accessToken, CancellationToken token = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "profile");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using HttpResponseMessage response = await http.SendAsync(request, token);
        return await response.EnsureSuccessStatusCode().Content.ReadAsStringAsync(token);
    }

    // One key for all the attempts, so that the shop recognizes the order
    public async Task OrderAsync(Book book, CancellationToken token = default)
    {
        string key = Guid.NewGuid().ToString();
        for (int attempt = 1; ; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "orders") { Content = JsonContent.Create(book, Json.Default.Book) };
            request.Headers.Add("Idempotency-Key", key);
            request.Headers.Add("X-Attempt", $"{attempt}");
            try
            {
                using HttpResponseMessage response = await http.SendAsync(request, token);
                response.EnsureSuccessStatusCode();
                return;
            }
            catch (HttpRequestException e) when (attempt < 4 && e.StatusCode is null or >= HttpStatusCode.InternalServerError)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt) * (0.5 + Random.Shared.NextDouble() / 2)), token);
            }
        }
    }

    // A few at a time, never completely in memory, and no half files under the real name
    public Task SaveCoversAsync(string[] numbers, string folder, CancellationToken token = default) =>
        Parallel.ForEachAsync(numbers, new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = token }, async (number, t) =>
        {
            string file = Path.Combine(folder, $"{number}.png");
            await using (Stream source = await http.GetStreamAsync($"covers/{Uri.EscapeDataString(number)}", t))
            await using (FileStream target = File.Create(file + ".part"))
            {
                await source.CopyToAsync(target, t);
            }
            File.Move(file + ".part", file, overwrite: true);
        });
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Book))]
partial class Json : JsonSerializerContext;
