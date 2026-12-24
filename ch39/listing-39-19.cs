// Listing 39.19: only so many at a time
using System.Diagnostics;

foreach (int limit in new[] { 12, 4, 2 })
{
    using var gate = new SemaphoreSlim(limit);
    var guard = new Lock();
    int running = 0, highest = 0;
    var watch = Stopwatch.StartNew();
    int[] sizes = await Task.WhenAll(Enumerable.Range(1, 12).Select(async page =>
    {
        await gate.WaitAsync();                                // the pages wait here, without a thread
        try
        {
            lock (guard)
            {
                highest = Math.Max(highest, ++running);
            }
            await Task.Delay(100);                             // the request
            return page * 10;
        }
        finally
        {
            lock (guard)
            {
                running--;
            }
            gate.Release();
        }
    }));
    Console.WriteLine($"limit {limit,2}: at most {highest,2} at the same time, about {(watch.ElapsedMilliseconds + 20) / 100 * 100,4} ms, sum {sizes.Sum()}");
}
