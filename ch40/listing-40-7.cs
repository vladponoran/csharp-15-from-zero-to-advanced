// Listing 40.7: a bounded channel slows a fast producer down
using System.Diagnostics;
using System.Threading.Channels;

await RunAsync("unbounded", Channel.CreateUnbounded<int>());
await RunAsync("bounded, 3", Channel.CreateBounded<int>(3));

static async Task RunAsync(string name, Channel<int> channel)
{
    var watch = Stopwatch.StartNew();
    int pauses = 0, longest = 0;
    long produced = 0;

    Task producing = Task.Run(async () =>
    {
        for (int n = 1; n <= 20; n++)
        {
            ValueTask writing = channel.Writer.WriteAsync(n);
            if (!writing.IsCompleted)
            {
                pauses++;                                      // the channel is full
            }
            await writing;
        }
        channel.Writer.Complete();
        produced = Rounded(watch);
    });
    await foreach (int n in channel.Reader.ReadAllAsync())
    {
        longest = Math.Max(longest, channel.Reader.Count);
        await Task.Delay(50);                                  // the consumer needs time for each element
    }
    await producing;
    Console.WriteLine($"{name,-10}: longest queue {longest,2}, the producer paused {pauses,2} times "
        + $"and was free after about {produced,4} ms, everything done after {Rounded(watch)}");
}

static long Rounded(Stopwatch watch) => (watch.ElapsedMilliseconds + 50) / 100 * 100;
