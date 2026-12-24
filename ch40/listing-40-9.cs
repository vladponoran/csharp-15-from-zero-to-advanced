// Listing 40.9: a channel without any place, for handing over from hand to hand
using System.Threading.Channels;

foreach (int capacity in new[] { 1, 0 })
{
    Channel<string> channel = Channel.CreateBounded<string>(capacity);
    Console.WriteLine($"capacity {capacity}:");
    Console.WriteLine($"  TryWrite with nobody waiting: {channel.Writer.TryWrite("first")}");
    channel.Reader.TryRead(out _);                             // makes room again

    Task writing = channel.Writer.WriteAsync("second").AsTask();
    await Task.Delay(100);
    Console.WriteLine($"  100 ms later: the writer has gone on: {writing.IsCompleted}, Count: {channel.Reader.Count}");
    Console.WriteLine($"  the reader gets: {await channel.Reader.ReadAsync()}");
    await writing;

    ValueTask<string> reading = channel.Reader.ReadAsync();    // now the reader is the one who waits
    Console.WriteLine($"  TryWrite with a reader waiting: {channel.Writer.TryWrite("third")}, received: {await reading}");
}
