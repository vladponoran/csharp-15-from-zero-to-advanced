// Exercise 39.4: a lock for asynchronous code that is used with using
var gate = new AsyncLock();
int balance = 0;
await Task.WhenAll(Enumerable.Range(0, 20).Select(async _ =>
{
    using (await gate.LockAsync())
    {
        int read = balance;
        await Task.Delay(5);
        balance = read + 5;
    }
}));
Console.WriteLine($"balance: {balance}");

IDisposable held = await gate.LockAsync();
using (var source = new CancellationTokenSource(50))
{
    try
    {
        using (await gate.LockAsync(source.Token))
        {
            Console.WriteLine("never printed");
        }
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("gave up waiting");
    }
}
held.Dispose();
held.Dispose();                                                // the second time without effect

IDisposable first = await gate.LockAsync();
Task<IDisposable> second = gate.LockAsync();
await Task.Delay(50);
Console.WriteLine($"two at the same time: {second.IsCompleted}");
first.Dispose();
(await second).Dispose();
Console.WriteLine("free again");

sealed class AsyncLock
{
    private readonly SemaphoreSlim semaphore = new(1, 1);

    public async Task<IDisposable> LockAsync(CancellationToken token = default)
    {
        await semaphore.WaitAsync(token);
        return new Releaser(semaphore);
    }

    private sealed class Releaser(SemaphoreSlim semaphore) : IDisposable
    {
        private bool released;

        public void Dispose()
        {
            if (!Interlocked.Exchange(ref released, true))     // true only for the first caller
            {
                semaphore.Release();
            }
        }
    }
}
