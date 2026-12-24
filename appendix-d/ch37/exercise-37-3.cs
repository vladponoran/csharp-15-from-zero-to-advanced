// Exercise 37.3: many requests, but only a few at the same time
using System.Diagnostics;

const int Count = 12;
var watch = Stopwatch.StartNew();
var started = new long[Count + 1];                             // slot n belongs to operation n alone
var ended = new long[Count + 1];

int[] results = await RunLimitedAsync(Enumerable.Range(1, Count).ToArray(), 4, SquareAsync);
Console.WriteLine($"results: {string.Join(" ", results)}");

// Read after everything has ended: how many were in progress when each one started?
int most = Enumerable.Range(1, Count).Max(n =>
    Enumerable.Range(1, Count).Count(other => started[other] <= started[n] && started[n] < ended[other]));
Console.WriteLine($"at most {most} at a time");

// Starts a new operation whenever one ends, so that at most limit are in progress
static async Task<TResult[]> RunLimitedAsync<T, TResult>(IReadOnlyList<T> items, int limit, Func<T, Task<TResult>> job)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
    var tasks = new List<Task<TResult>>();                     // all of them, in the order of the items
    var active = new List<Task>();
    foreach (T item in items)
    {
        if (active.Count == limit)
        {
            active.Remove(await Task.WhenAny(active));
        }
        Task<TResult> task = job(item);
        tasks.Add(task);
        active.Add(task);
    }
    return await Task.WhenAll(tasks);
}

async Task<int> SquareAsync(int n)
{
    started[n] = watch.ElapsedTicks;
    await Task.Delay(50 + n % 3 * 20);
    ended[n] = watch.ElapsedTicks;
    return n * n;
}
