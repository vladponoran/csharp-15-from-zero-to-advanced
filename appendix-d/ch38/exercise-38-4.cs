// Exercise 38.4: fetch the next element while the consumer works on the current one
using System.Diagnostics;
using System.Runtime.CompilerServices;

await MeasureAsync("one after another", PagesAsync());
await MeasureAsync("one page ahead   ", PagesAsync().Ahead());

await foreach (int page in PagesAsync().Ahead())
{
    break;                                                     // a request is still in progress here
}
Console.WriteLine("left early, without an exception");

static async Task MeasureAsync(string label, IAsyncEnumerable<int> pages)
{
    var watch = Stopwatch.StartNew();
    int sum = 0;
    await foreach (int page in pages)
    {
        await Task.Delay(100);                                 // printing the page
        sum += page;
    }
    Console.WriteLine($"{label}: sum {sum}, about {(watch.ElapsedMilliseconds + 20) / 100 * 100} ms");
}

static async IAsyncEnumerable<int> PagesAsync([EnumeratorCancellation] CancellationToken token = default)
{
    for (int page = 1; page <= 5; page++)
    {
        await Task.Delay(100, token);                          // requesting the page
        yield return page;
    }
}

static class StreamExtensions
{
    extension<T>(IAsyncEnumerable<T> source)
    {
        public async IAsyncEnumerable<T> Ahead([EnumeratorCancellation] CancellationToken token = default)
        {
            using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
            await using IAsyncEnumerator<T> e = source.GetAsyncEnumerator(stop.Token);
            Task<bool> next = e.MoveNextAsync().AsTask();
            try
            {
                while (await next)
                {
                    T current = e.Current;                     // read before the next request changes it
                    next = e.MoveNextAsync().AsTask();
                    yield return current;
                }
            }
            finally
            {
                stop.Cancel();
                await ((Task)next).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);     // only then may e be disposed
            }
        }
    }
}
