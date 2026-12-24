// Listing 38.14: Progress<T> brings the reports to the thread on which it was created
using System.Collections.Concurrent;

var loop = new EventLoop();
loop.Post(async _ =>
{
    int loopThread = Environment.CurrentManagedThreadId;
    using var source = new CancellationTokenSource();
    var progress = new Progress<int>(percent =>                // created here: remembers the context of the loop
    {
        Console.WriteLine($"  {percent,3} %  on the thread of the loop: {Environment.CurrentManagedThreadId == loopThread}");
        if (percent == 60)
        {
            source.Cancel();                                   // the Cancel button of the window
        }
    });
    try
    {
        await Task.Run(() => Compute(progress, loopThread, source.Token));
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("  canceled");
    }
    loop.Stop();
}, null);
loop.Run();

static void Compute(IProgress<int> progress, int loopThread, CancellationToken token)
{
    Console.WriteLine($"  computing on the thread of the loop: {Environment.CurrentManagedThreadId == loopThread}");
    for (int percent = 20; percent <= 100; percent += 20)
    {
        Thread.Sleep(50);                                      // stands for a computation
        token.ThrowIfCancellationRequested();
        progress.Report(percent);
    }
}

class EventLoop : SynchronizationContext                       // the class of listing 37.24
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
