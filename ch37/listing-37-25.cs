// Listing 37.25: blocking on async code uses up the thread pool
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Requests = 60;
await MeasureAsync("await", async () => await FetchAsync());
await MeasureAsync("Result", () => Task.FromResult(FetchAsync().Result));

static async Task MeasureAsync(string label, Func<Task<int>> request)
{
    var watch = Stopwatch.StartNew();
    int[] results = await Task.WhenAll(Enumerable.Range(0, Requests).Select(_ => Task.Run(request)));
    Console.WriteLine($"{label,-7} {results.Length} requests in {watch.Elapsed.TotalSeconds:F1} s, {ThreadPool.ThreadCount} pool threads at the end");
}

static async Task<int> FetchAsync()
{
    await Task.Delay(100);                                     // the rest needs a pool thread for a moment
    return 1;
}
