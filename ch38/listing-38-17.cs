// Listing 38.17: await foreach, written by hand, and what it does when something goes wrong
await foreach (int n in new Countdown(2))
{
    Console.WriteLine($"await foreach: {n}");
}

// The same loop in the form that the compiler generates
IAsyncEnumerator<int> e = new Countdown(2).GetAsyncEnumerator();
try
{
    while (await e.MoveNextAsync())
    {
        int n = e.Current;
        Console.WriteLine($"by hand: {n}");
    }
}
finally
{
    await e.DisposeAsync();
}

try
{
    await foreach (int n in new Countdown(-1))                 // the source fails
    {
        Console.WriteLine(n);
    }
}
catch (IOException x)
{
    Console.WriteLine($"caught {x.Message}");
}

await foreach (int minutes in TimeSpan.FromMinutes(2))         // the pattern, found through an extension
{
    Console.WriteLine($"{minutes} minutes left");
}

// A sequence written without yield
class Countdown(int from) : IAsyncEnumerable<int>
{
    public IAsyncEnumerator<int> GetAsyncEnumerator(CancellationToken token = default) => new Enumerator(from);

    private class Enumerator(int from) : IAsyncEnumerator<int>
    {
        public int Current { get; private set; }

        public async ValueTask<bool> MoveNextAsync()
        {
            await Task.Delay(10);
            if (from < 0)
            {
                throw new IOException("the connection is lost");
            }
            Current = from--;
            return Current > 0;
        }

        public ValueTask DisposeAsync()
        {
            Console.WriteLine("  DisposeAsync");
            return ValueTask.CompletedTask;
        }
    }
}

static class TimeSpanExtensions
{
    extension(TimeSpan time)
    {
        public IAsyncEnumerator<int> GetAsyncEnumerator() => new Countdown((int)time.TotalMinutes).GetAsyncEnumerator();
    }
}
