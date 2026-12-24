// Exercise 40.1: the newest value for a slow display
using System.Threading.Channels;

var latest = new Latest<int>();
Task measuring = Task.Run(async () =>
{
    for (int n = 1; n <= 1_000; n++)
    {
        latest.Set(n);                                         // never waits
        if (n % 10 == 0)
        {
            await Task.Delay(1);
        }
    }
    latest.Complete();
});
var shown = new List<int>();
await foreach (int value in latest.ReadAllAsync())
{
    shown.Add(value);
    await Task.Delay(100);                                     // the display is slow
}
await measuring;
Console.WriteLine($"shown fewer than 100: {shown.Count < 100}, always newer than before: {shown.SequenceEqual(shown.Distinct().Order())}, last: {shown[^1]}");
Console.WriteLine($"shown and skipped together: {shown.Count + latest.Skipped}");

sealed class Latest<T>
{
    private readonly Channel<T> channel;
    private int skipped;

    public Latest() => channel = Channel.CreateBounded<T>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropOldest },
        itemDropped: _ => Interlocked.Increment(ref skipped));

    public int Skipped => Volatile.Read(ref skipped);

    public void Set(T value) => channel.Writer.TryWrite(value);

    public void Complete() => channel.Writer.TryComplete();

    public IAsyncEnumerable<T> ReadAllAsync(CancellationToken token = default) => channel.Reader.ReadAllAsync(token);
}
