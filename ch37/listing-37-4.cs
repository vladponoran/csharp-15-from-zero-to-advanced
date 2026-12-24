// Listing 37.4: two hundred requests that wait, with blocked threads and with await
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Requests = 200;
await MeasureAsync("await Task.Delay", async () => { await Task.Delay(500); });      // Func<Task>
await MeasureAsync("Thread.Sleep", () => { Thread.Sleep(500); return Task.CompletedTask; });

static async Task MeasureAsync(string label, Func<Task> request)
{
    var watch = Stopwatch.StartNew();
    Task[] requests = [.. Enumerable.Range(0, Requests).Select(_ => Task.Run(request))];
    int mostThreads = 0;
    Task all = Task.WhenAll(requests);
    while (!all.IsCompleted)
    {
        mostThreads = Math.Max(mostThreads, ThreadPool.ThreadCount);
        Thread.Sleep(20);                                      // the main thread only watches
    }
    await all;
    Console.WriteLine($"{label,-17} {Requests} requests of 0.5 s in {watch.Elapsed.TotalSeconds,4:F1} s, at most {mostThreads} pool threads");
}
