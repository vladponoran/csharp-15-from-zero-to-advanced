// Listing 40.5: several producers, several consumers, and one place that ends the channel
using System.Collections.Concurrent;
using System.Threading.Channels;

var taken = new ConcurrentBag<(int Consumer, int Ticket)>();
ChannelReader<int> tickets = SellTickets(offices: 3, each: 1_000);
await Task.WhenAll(Enumerable.Range(1, 4).Select(c => ConsumeAsync(c, tickets)));
int different = taken.Select(t => t.Ticket).Distinct().Count(), atWork = taken.Select(t => t.Consumer).Distinct().Count();
Console.WriteLine($"tickets: {taken.Count}, different: {different}, consumers at work: {atWork}");

// A producer that ends the channel although the others are still writing
Channel<int> shared = Channel.CreateUnbounded<int>();
shared.Writer.TryWrite(1);
shared.Writer.Complete();
try
{
    await shared.Writer.WriteAsync(2);
}
catch (ChannelClosedException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

async Task ConsumeAsync(int number, ChannelReader<int> source)
{
    await foreach (int ticket in source.ReadAllAsync())
    {
        await Task.Yield();                                    // some work
        taken.Add((number, ticket));
    }
}

// Starts the producers and hands out only the end that the caller needs
static ChannelReader<int> SellTickets(int offices, int each)
{
    Channel<int> channel = Channel.CreateUnbounded<int>();
    _ = SellAllAsync();
    return channel.Reader;

    async Task SellAllAsync()
    {
        try
        {
            await Task.WhenAll(Enumerable.Range(0, offices).Select(SellAsync));
            channel.Writer.Complete();                         // after the last producer, exactly once
        }
        catch (Exception e)
        {
            channel.Writer.Complete(e);                        // the readers learn about the failure
        }
    }

    async Task SellAsync(int office)
    {
        for (int i = 0; i < each; i++)
        {
            await channel.Writer.WriteAsync(office * each + i);
            if (i % 100 == 0)
            {
                await Task.Yield();
            }
        }
    }
}
