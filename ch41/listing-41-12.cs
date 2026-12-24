// Listing 41.12: what the asynchronous methods cost, and which files are really asynchronous
#:property Optimize=true
using System.Diagnostics;

string folder = Directory.CreateDirectory("files-41-12").FullName;
string path = Path.Combine(folder, "log.txt");
File.WriteAllLines(path, Enumerable.Range(1, 1_000_000).Select(n => $"line number {n}"));

await ShowAsync("ReadAllText", () => { _ = File.ReadAllText(path); return Task.CompletedTask; });
await ShowAsync("ReadAllTextAsync", () => File.ReadAllTextAsync(path));
await ShowAsync("ReadLines", () => { foreach (string line in File.ReadLines(path)) { } return Task.CompletedTask; });
await ShowAsync("ReadLinesAsync", async () => { await foreach (string line in File.ReadLinesAsync(path)) { } });

using (var plain = new StreamReader(path))
using (var real = new StreamReader(path, new FileStreamOptions { Options = FileOptions.Asynchronous }))
{
    Console.WriteLine($"new StreamReader(path): {IsAsync(plain)}, with FileOptions.Asynchronous: {IsAsync(real)}");
}
Directory.Delete(folder, recursive: true);

static bool IsAsync(StreamReader reader) => ((FileStream)reader.BaseStream).IsAsync;

// The best of seven rounds, a million lines each
static async Task ShowAsync(string title, Func<Task> work)
{
    long best = long.MaxValue;
    for (int round = 0; round < 7; round++)
    {
        var watch = Stopwatch.StartNew();
        await work();
        best = Math.Min(best, watch.ElapsedMilliseconds);
    }
    Console.WriteLine($"{title,-17}{best,4} ms");
}
