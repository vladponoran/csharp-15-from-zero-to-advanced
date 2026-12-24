// Listing 38.25: when closing fails as well
try
{
    await using var writer = new Writer(fails: true);
    throw new InvalidDataException("line 7 is not a book");    // the real problem...
}
catch (Exception e)
{
    Console.WriteLine($"await using:   {e.GetType().Name}: {e.Message}");              // ...is lost
}

try
{
    await UseAsync(new Writer(fails: true), _ => throw new InvalidDataException("line 7 is not a book"));
}
catch (AggregateException e)
{
    Console.WriteLine($"both are kept: {string.Join("; ", e.InnerExceptions.Select(x => x.Message))}");
}

Writer? none = null;
await using (none)                                             // null is allowed: nothing to close
{
    Console.WriteLine("nothing to close");
}

// Runs the work, closes the object, and loses no exception
static async Task UseAsync<T>(T resource, Func<T, Task> work) where T : IAsyncDisposable
{
    Exception? first = null;
    try
    {
        await work(resource);
    }
    catch (Exception e)
    {
        first = e;
    }
    try
    {
        await resource.DisposeAsync();
    }
    catch (Exception second) when (first is not null)
    {
        throw new AggregateException(first, second);
    }
    if (first is not null)
    {
        System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(first);       // keeps its stack trace
    }
}

sealed class Writer(bool fails) : IAsyncDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Delay(10);
        if (fails)
        {
            throw new IOException("the last block could not be written");
        }
    }
}
