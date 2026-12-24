// Listing 40.13: what an element costs on its way through a queue
#:property Optimize=true
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Channels;

const int Count = 1_000_000;
var options = new UnboundedChannelOptions { SingleReader = true, SingleWriter = true };
(string Name, Func<Task<long>> Run)[] ways =
[
    ("unbounded", () => ThroughChannelAsync(Channel.CreateUnbounded<int>())),
    ("unbounded, one reader and writer", () => ThroughChannelAsync(Channel.CreateUnbounded<int>(options))),
    ("bounded, 1000 places", () => ThroughChannelAsync(Channel.CreateBounded<int>(1_000))),
    ("bounded, 1 place", () => ThroughChannelAsync(Channel.CreateBounded<int>(1))),
    ("BlockingCollection, 1000 places", ThroughBlockingCollectionAsync),
];
foreach (var (name, run) in ways)
{
    double best = double.MaxValue;
    long sum = 0;
    for (int round = 0; round < 7; round++)
    {
        var watch = Stopwatch.StartNew();
        sum = await run();
        best = Math.Min(best, watch.Elapsed.TotalNanoseconds / Count);
    }
    Console.WriteLine($"{name,-33} about {best,4:0} ns for each element, sum {sum}");
}

static async Task<long> ThroughChannelAsync(Channel<int> channel)
{
    Task writing = Task.Run(async () =>
    {
        for (int n = 0; n < Count; n++)
        {
            await channel.Writer.WriteAsync(n);
        }
        channel.Writer.Complete();
    });
    long sum = await Task.Run(async () =>
    {
        long sum = 0;
        await foreach (int n in channel.Reader.ReadAllAsync())
        {
            sum += n;
        }
        return sum;
    });
    await writing;
    return sum;
}

static async Task<long> ThroughBlockingCollectionAsync()
{
    using var belt = new BlockingCollection<int>(1_000);
    Task writing = Task.Factory.StartNew(() =>
    {
        for (int n = 0; n < Count; n++)
        {
            belt.Add(n);
        }
        belt.CompleteAdding();
    }, TaskCreationOptions.LongRunning);
    long sum = await Task.Factory.StartNew(() => belt.GetConsumingEnumerable().Sum(n => (long)n), TaskCreationOptions.LongRunning);
    await writing;
    return sum;
}
