// Listing 40.6: the ways of reading from a channel
using System.Threading.Channels;

Channel<int> channel = Channel.CreateUnbounded<int>();
Console.WriteLine($"empty:     TryRead {channel.Reader.TryRead(out _)}, Count {channel.Reader.Count}");

// ReadAsync: one element, however long it takes
ValueTask<int> next = channel.Reader.ReadAsync();
Console.WriteLine($"ReadAsync: already there? {next.IsCompleted}");
channel.Writer.TryWrite(1);
Console.WriteLine($"ReadAsync: {await next}");

for (int n = 2; n <= 7; n++)
{
    channel.Writer.TryWrite(n);
}
Console.WriteLine($"TryPeek:   {(channel.Reader.TryPeek(out int first) ? first : -1)}, Count is still {channel.Reader.Count}");
Console.WriteLine($"TryRead:   {(channel.Reader.TryRead(out int second) ? second : -1)}, Count {channel.Reader.Count}");
channel.Writer.Complete();

// WaitToReadAsync and TryRead: wait once, then take everything that is there
int rounds = 0;
var together = new List<int>();
while (await channel.Reader.WaitToReadAsync())                 // false: nothing will ever come again
{
    rounds++;
    while (channel.Reader.TryRead(out int item))
    {
        together.Add(item);
    }
}
Console.WriteLine($"the loop:  {string.Join(" ", together)} in {rounds} round");

// The end has been reached
Console.WriteLine($"the end:   TryRead {channel.Reader.TryRead(out _)}, WaitToReadAsync {await channel.Reader.WaitToReadAsync()}");
await foreach (int item in channel.Reader.ReadAllAsync())
{
    Console.WriteLine($"never printed: {item}");
}
try
{
    await channel.Reader.ReadAsync();
}
catch (ChannelClosedException e)
{
    Console.WriteLine($"ReadAsync: {e.GetType().Name}");
}
