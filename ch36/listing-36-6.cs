// Listing 36.6: work items that block their threads, and a pool that grows slowly
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int items = Environment.ProcessorCount + 6;                 // six more than the pool starts at once
Measure("default minimum");

ThreadPool.GetMinThreads(out _, out int ioMinimum);
ThreadPool.SetMinThreads(items, ioMinimum);
Measure($"minimum {items}");

void Measure(string label)
{
    var started = new long[items];
    using var remaining = new CountdownEvent(items);
    var watch = Stopwatch.StartNew();
    for (int i = 0; i < items; i++)
    {
        int item = i;
        ThreadPool.QueueUserWorkItem(_ =>
        {
            started[item] = watch.ElapsedMilliseconds;
            Thread.Sleep(3_500);                            // the thread waits and can run nothing else
            remaining.Signal();
        });
    }
    remaining.Wait();
    long total = watch.ElapsedMilliseconds;
    var late = started.Where(ms => ms >= 100).Order().Select(ms => $"{ms / 1000.0:F1}");
    Console.WriteLine($"{label}: {items} items in {total / 1000.0:F1} s");
    Console.WriteLine($"  started at once: {started.Count(ms => ms < 100)}; the others after (s): {string.Join(" ", late)}");
}
