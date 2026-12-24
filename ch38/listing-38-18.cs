// Listing 38.18: a list at the end, or a stream from the beginning
using System.Diagnostics;

var server = new Server();
var watch = Stopwatch.StartNew();
foreach (string title in await server.AllAsync())
{
    if (title.Contains('7'))
    {
        Console.WriteLine($"list:   {title} after about {About(watch)} ms, {server.Requests} requests");
        break;
    }
}

server = new Server();
watch.Restart();
await foreach (string title in server.StreamAsync())
{
    if (title.Contains('7'))
    {
        Console.WriteLine($"stream: {title} after about {About(watch)} ms, {server.Requests} requests");
        break;
    }
}

server = new Server();
string? found = await server.StreamAsync().Where(t => t.EndsWith("12")).FirstOrDefaultAsync();
Console.WriteLine($"LINQ:   {found}, {server.Requests} requests");

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;     // rounded

class Server
{
    private const int Pages = 6;
    public int Requests { get; private set; }

    public async Task<List<string>> AllAsync(CancellationToken token = default)
    {
        var titles = new List<string>();
        for (int page = 0; page < Pages; page++)
        {
            titles.AddRange(await RequestAsync(page, token));
        }
        return titles;
    }

    public async IAsyncEnumerable<string> StreamAsync()
    {
        for (int page = 0; page < Pages; page++)
        {
            foreach (string title in await RequestAsync(page, CancellationToken.None))
            {
                yield return title;                            // the next page is requested when this one is used up
            }
        }
    }

    private async Task<string[]> RequestAsync(int page, CancellationToken token)
    {
        Requests++;
        await Task.Delay(100, token);
        return [.. Enumerable.Range(page * 5 + 1, 5).Select(n => $"title {n}")];
    }
}
