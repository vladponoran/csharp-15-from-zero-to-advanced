// Listing 40.1: one after another, and two flows with a queue between them
using System.Collections.Concurrent;
using System.Diagnostics;

string[] orders = ["soup", "salad", "pasta", "fish", "cake", "tea"];

foreach (int serving in new[] { 50, 100 })
{
    var watch = Stopwatch.StartNew();
    foreach (string order in orders)
    {
        Serve(Cook(order), serving);
    }
    Console.WriteLine($"serving takes {serving,3} ms, one flow:  about {Rounded(watch)} ms");

    watch.Restart();
    using var counter = new BlockingCollection<string>();      // the place where finished dishes stand
    Task cook = Task.Factory.StartNew(() =>
    {
        foreach (string order in orders)
        {
            counter.Add(Cook(order));
        }
        counter.CompleteAdding();
    }, TaskCreationOptions.LongRunning);
    Task waiter = Task.Factory.StartNew(() =>
    {
        foreach (string dish in counter.GetConsumingEnumerable())
        {
            Serve(dish, serving);
        }
    }, TaskCreationOptions.LongRunning);
    await cook;
    long cooked = Rounded(watch);
    await waiter;
    Console.WriteLine($"serving takes {serving,3} ms, two flows: about {Rounded(watch)} ms, the cook was free after {cooked}");
}

static string Cook(string order)
{
    Thread.Sleep(50);
    return order;
}

static void Serve(string dish, int milliseconds) => Thread.Sleep(milliseconds);

static long Rounded(Stopwatch watch) => (watch.ElapsedMilliseconds + 10) / 50 * 50;
