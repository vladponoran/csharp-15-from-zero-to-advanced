// Listing 37.21: a small event loop, and where the rest of an async method runs
using System.Collections.Concurrent;

await Task.Delay(10);
Console.WriteLine($"console: context {SynchronizationContext.Current?.GetType().Name ?? "none"}");

var loop = new EventLoop();
loop.Post(_ => ClickAsync("search", 100), null);               // two clicks, already in the queue
loop.Post(_ => ClickAsync("save", 40), null);
loop.Post(async _ =>
{
    await Task.Delay(200);
    Console.WriteLine($"  before ConfigureAwait: loop thread {loop.IsCurrent}");
    await Task.Delay(10).ConfigureAwait(false);                // the rest need not return to the loop
    Console.WriteLine($"  after ConfigureAwait:  loop thread {loop.IsCurrent}");
    loop.Stop();
}, null);
loop.Run();
Console.WriteLine("the loop has ended");

async void ClickAsync(string button, int milliseconds)         // an event handler
{
    Console.WriteLine($"  {button + ":",-8}clicked,      loop thread {loop.IsCurrent}");
    await Task.Delay(milliseconds);
    Console.WriteLine($"  {button + ":",-8}answer shown, loop thread {loop.IsCurrent}");
}

// One thread that takes delegates from a queue and runs them, like the main thread of a program with a window
class EventLoop : SynchronizationContext
{
    private readonly BlockingCollection<(SendOrPostCallback Work, object? State)> queue = [];
    private int threadId;

    public bool IsCurrent => Environment.CurrentManagedThreadId == threadId;

    public override void Post(SendOrPostCallback work, object? state) => queue.Add((work, state));     // any thread may call it

    public void Stop() => queue.CompleteAdding();

    public void Run()
    {
        threadId = Environment.CurrentManagedThreadId;
        SynchronizationContext? previous = Current;
        SetSynchronizationContext(this);
        foreach (var (work, state) in queue.GetConsumingEnumerable())      // waits when the queue is empty
        {
            work(state);
        }
        SetSynchronizationContext(previous);
    }
}
