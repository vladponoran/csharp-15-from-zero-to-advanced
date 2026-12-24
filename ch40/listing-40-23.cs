// Listing 40.23: everybody receives everything: one channel for each listener
using System.Collections.Immutable;
using System.Threading.Channels;

var news = new Broadcast<string>();
Task<string> display = CollectAsync(news.Subscribe(capacity: 100), 0);
Task<string> archive = CollectAsync(news.Subscribe(capacity: 100), 0);
Task<string> slow = CollectAsync(news.Subscribe(capacity: 2), 50);
for (int n = 1; n <= 6; n++)
{
    news.Publish($"n{n}");
}
Task<string> late = CollectAsync(news.Subscribe(capacity: 100), 0);
news.Publish("n7");
news.Complete();
Console.WriteLine($"display: {await display}");
Console.WriteLine($"archive: {await archive}");
Console.WriteLine($"slow:    {await slow}");
Console.WriteLine($"late:    {await late}");

static async Task<string> CollectAsync(ChannelReader<string> source, int milliseconds)
{
    var seen = new List<string>();
    await foreach (string item in source.ReadAllAsync())
    {
        seen.Add(item);
        await Task.Delay(milliseconds);
    }
    return string.Join(" ", seen);
}

// Never waits for a listener: whoever is too slow loses the oldest news.
sealed class Broadcast<T>
{
    private ImmutableArray<ChannelWriter<T>> listeners = [];

    public ChannelReader<T> Subscribe(int capacity)
    {
        Channel<T> channel = Channel.CreateBounded<T>(new BoundedChannelOptions(capacity) { FullMode = BoundedChannelFullMode.DropOldest });
        ImmutableInterlocked.Update(ref listeners, static (all, added) => all.Add(added), channel.Writer);
        return channel.Reader;
    }

    public void Publish(T item)
    {
        foreach (ChannelWriter<T> listener in listeners)
        {
            listener.TryWrite(item);
        }
    }

    public void Complete()
    {
        foreach (ChannelWriter<T> listener in listeners)
        {
            listener.TryComplete();
        }
    }
}
