// Listing 40.12: two hundred consumers that wait, with and without threads
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Channels;

const int Consumers = 200;
int before = Threads();

BlockingCollection<int>[] belts = [.. Enumerable.Range(0, Consumers).Select(_ => new BlockingCollection<int>())];
Task<int>[] blocked = [.. belts.Select(belt => Task.Factory.StartNew(() => belt.GetConsumingEnumerable().Sum(), TaskCreationOptions.LongRunning))];
await Task.Delay(500);
Console.WriteLine($"BlockingCollection: about {(Threads() - before + 5) / 10 * 10,3} threads more");
foreach (BlockingCollection<int> belt in belts)
{
    belt.Add(1);
    belt.CompleteAdding();
}
Console.WriteLine($"  sum: {(await Task.WhenAll(blocked)).Sum()}");
await Task.Delay(500);                                         // the threads end

before = Threads();
Channel<int>[] channels = [.. Enumerable.Range(0, Consumers).Select(_ => Channel.CreateUnbounded<int>())];
Task<int>[] waiting = [.. channels.Select(async channel => await channel.Reader.ReadAllAsync().SumAsync())];
await Task.Delay(500);
Console.WriteLine($"Channel:            about {(Math.Max(Threads() - before, 0) + 5) / 10 * 10,3} threads more");
foreach (Channel<int> channel in channels)
{
    channel.Writer.TryWrite(1);
    channel.Writer.Complete();
}
Console.WriteLine($"  sum: {(await Task.WhenAll(waiting)).Sum()}");

static int Threads()
{
    using Process process = Process.GetCurrentProcess();
    return process.Threads.Count;
}
