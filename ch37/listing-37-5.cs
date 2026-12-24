// Listing 37.5: async does not move work to another thread
using System.Diagnostics;

Task<int> first = CountAsync();                                // runs to its end before it returns
Console.WriteLine($"CountAsync returned, completed: {first.IsCompleted}");
Task<int> second = Task.Run(Count);                            // runs on a pool thread
Console.WriteLine($"Task.Run returned,   completed: {second.IsCompleted}");
Console.WriteLine($"same answer: {await first == await second}");

static async Task<int> CountAsync() => Count();

static int Count()
{
    string kind = Thread.CurrentThread.IsThreadPoolThread ? "a pool thread" : "the main thread";
    Console.WriteLine($"  counting on {kind}");
    var watch = Stopwatch.StartNew();
    while (watch.ElapsedMilliseconds < 200)
    {
        // stands for a long computation
    }
    return 42;
}
