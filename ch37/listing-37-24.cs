// Listing 37.24: a deadlock: the thread waits for a task that waits for the thread
using System.Collections.Concurrent;

Console.WriteLine($"console:                  {Outcome(LoadAsync())}");

var loop = new EventLoop();
loop.Post(_ => Console.WriteLine($"loop, Wait:               {Outcome(LoadAsync())}"), null);
loop.Post(_ => Console.WriteLine($"loop, ConfigureAwait:     {Outcome(LoadWithoutContextAsync())}"), null);
loop.Post(_ => Console.WriteLine($"loop, Task.Run and Wait:  {Outcome(Task.Run(LoadAsync))}"), null);
loop.Post(async _ =>
{
    Console.WriteLine($"loop, await:              {await LoadAsync()}");
    loop.Stop();
}, null);
loop.Run();

// A limit on the wait, so that the demonstration ends; Result has none
static string Outcome(Task<string> task) => task.Wait(1_000) ? task.Result : $"still {task.Status} after a second";

static async Task<string> LoadAsync()
{
    await Task.Delay(50);                                      // the rest of the method is posted to the loop
    return "loaded";
}

static async Task<string> LoadWithoutContextAsync()
{
    await Task.Delay(50).ConfigureAwait(false);                // the rest runs on a pool thread
    return "loaded";
}

class EventLoop : SynchronizationContext                       // the class of listing 37.21, shortened
{
    private readonly BlockingCollection<(SendOrPostCallback Work, object? State)> queue = [];

    public override void Post(SendOrPostCallback work, object? state) => queue.Add((work, state));
    public void Stop() => queue.CompleteAdding();

    public void Run()
    {
        SetSynchronizationContext(this);
        foreach (var (work, state) in queue.GetConsumingEnumerable())
        {
            work(state);
        }
        SetSynchronizationContext(null);
    }
}
