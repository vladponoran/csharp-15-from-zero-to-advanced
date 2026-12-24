// Listing 38.23: a class with both forms, and a derived class that has something to add
Console.WriteLine("using:");
using (new Connection())
{
}
Console.WriteLine("await using:");
await using (new Connection())
{
}
Console.WriteLine("await using, derived class:");
await using (new LoggedConnection())
{
}
Console.WriteLine("using, derived class:");
using (new LoggedConnection())
{
}

class Connection : IDisposable, IAsyncDisposable
{
    private bool disposed;

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore();                              // what can be done without blocking
        Dispose(disposing: false);                             // the bookkeeping, without closing a second time
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing && !disposed)
        {
            Thread.Sleep(20);
            Console.WriteLine("  connection closed, the thread was blocked");
        }
        disposed = true;
    }

    protected virtual async ValueTask DisposeAsyncCore()
    {
        if (!disposed)
        {
            await Task.Delay(20);
            Console.WriteLine("  connection closed, no thread was blocked");
        }
    }
}

class LoggedConnection : Connection
{
    private bool logClosed;

    protected override void Dispose(bool disposing)
    {
        if (disposing && !logClosed)
        {
            Console.WriteLine("  log closed");
        }
        logClosed = true;
        base.Dispose(disposing);
    }

    protected override async ValueTask DisposeAsyncCore()
    {
        if (!logClosed)
        {
            await Task.Delay(10);
            Console.WriteLine("  log closed, asynchronously");
        }
        await base.DisposeAsyncCore();
    }
}
