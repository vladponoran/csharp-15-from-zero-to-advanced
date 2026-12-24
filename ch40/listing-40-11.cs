// Listing 40.11: cancellation, on both sides of a channel
using System.Threading.Channels;

Channel<int> channel = Channel.CreateBounded<int>(5);

// A reader that gives up takes nothing with it
using (var soon = new CancellationTokenSource(50))
{
    Console.WriteLine($"reading from an empty channel: {await NameAsync(async () => await channel.Reader.ReadAsync(soon.Token))}");
}

// A writer that gives up leaves nothing behind
for (int n = 1; n <= 5; n++)
{
    channel.Writer.TryWrite(n);
}
using (var soon = new CancellationTokenSource(50))
{
    Console.WriteLine($"writing to a full channel:     {await NameAsync(async () => await channel.Writer.WriteAsync(6, soon.Token))}, Count {channel.Reader.Count}");
}

// The loop delivers what is there before it looks at the token again
using (var source = new CancellationTokenSource())
{
    var seen = new List<int>();
    string end = await NameAsync(async () =>
    {
        await foreach (int n in channel.Reader.ReadAllAsync(source.Token))
        {
            seen.Add(n);
            source.Cancel();                                   // after the first element
        }
    });
    Console.WriteLine($"canceled after one element:    {end}, seen {string.Join(" ", seen)}");
}

// Who wants to stop at once asks in the loop
for (int n = 1; n <= 5; n++)
{
    channel.Writer.TryWrite(n);
}
using (var source = new CancellationTokenSource())
{
    var seen = new List<int>();
    string end = await NameAsync(async () =>
    {
        await foreach (int n in channel.Reader.ReadAllAsync(source.Token))
        {
            seen.Add(n);
            source.Cancel();
            source.Token.ThrowIfCancellationRequested();
        }
    });
    Console.WriteLine($"with a check in the loop:      {end}, seen {string.Join(" ", seen)}, Count {channel.Reader.Count}");
}

static async Task<string> NameAsync(Func<Task> action)
{
    try
    {
        await action();
        return "no exception";
    }
    catch (OperationCanceledException)
    {
        return "canceled";
    }
}
