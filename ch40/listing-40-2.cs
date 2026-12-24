// Listing 40.2: a queue for asynchronous code, built from known parts
using System.Collections.Concurrent;

Console.WriteLine($"three end marks: {await ServeAsync(endMarks: 3)}");
Console.WriteLine($"one end mark:    {await ServeAsync(endMarks: 1)}");

static async Task<string> ServeAsync(int endMarks)
{
    var queue = new AsyncQueue<int?>();
    var served = new ConcurrentBag<int>();
    Task[] waiters = [.. Enumerable.Range(0, 3).Select(async _ =>
    {
        while (await queue.DequeueAsync() is int order)        // null is the mark for the end
        {
            await Task.Delay(1);
            served.Add(order);
        }
    })];

    for (int order = 1; order <= 30; order++)
    {
        queue.Enqueue(order);
    }
    for (int i = 0; i < endMarks; i++)
    {
        queue.Enqueue(null);
    }
    await Task.WhenAny(Task.WhenAll(waiters), Task.Delay(1_000));
    return $"served {served.Count}, different {served.Distinct().Count()}, waiters that went home: {waiters.Count(w => w.IsCompleted)}";
}

class AsyncQueue<T>
{
    private readonly ConcurrentQueue<T> items = new();
    private readonly SemaphoreSlim available = new(0);         // how many elements may still be taken

    public void Enqueue(T item)
    {
        items.Enqueue(item);                                   // first the element...
        available.Release();                                   // ...then the permission to take it
    }

    public async Task<T> DequeueAsync(CancellationToken token = default)
    {
        await available.WaitAsync(token);                      // waits without a thread
        return items.TryDequeue(out T? item) ? item : throw new InvalidOperationException("impossible: one permission per element");
    }
}
