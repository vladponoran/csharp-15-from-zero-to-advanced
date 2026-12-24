// Challenge 37: a simulation in which hours pass in no time, on one thread
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var watch = Stopwatch.StartNew();
var world = new Simulation();
int servedOn = 0;
world.Run(async () =>
{
    Task bread = BakeAsync("bread", 45, 180);
    Task cake = BakeAsync("cake", 20, 60);
    await Task.WhenAny(bread, cake);
    Say("the first is ready, the shop opens");
    await Task.WhenAll(bread, cake);
    Say("everything is ready");
    servedOn = Environment.CurrentManagedThreadId;
});
Console.WriteLine($"simulated {world.Now.TotalHours:F2} hours in less than a second: {watch.ElapsedMilliseconds < 1000}");
Console.WriteLine($"on one thread: {servedOn == Environment.CurrentManagedThreadId}");

try
{
    new Simulation().Run(async () => await new TaskCompletionSource().Task);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"stuck: {e.Message}");
}
try
{
    var failing = new Simulation();
    failing.Run(async () => { await failing.Delay(TimeSpan.FromDays(1)); throw new IOException("the oven broke"); });
}
catch (IOException e)
{
    Console.WriteLine($"failed: {e.Message}");
}

async Task BakeAsync(string what, int mixMinutes, int ovenMinutes)
{
    Say($"mixing the {what}");
    await world.Delay(TimeSpan.FromMinutes(mixMinutes));
    Say($"the {what} goes into the oven");
    await world.Delay(TimeSpan.FromMinutes(ovenMinutes));
    Say($"the {what} is ready");
}

void Say(string text) => Console.WriteLine($"  {world.Now:hh\\:mm} {text}");

// Everything runs inside Run, on the thread that called it, so ordinary collections are enough
class Simulation : SynchronizationContext
{
    private readonly Queue<(SendOrPostCallback Work, object? State)> ready = new();
    private readonly PriorityQueue<TaskCompletionSource, (TimeSpan Due, int Number)> timers = new();
    private int number;

    public TimeSpan Now { get; private set; }

    public override void Post(SendOrPostCallback work, object? state) => ready.Enqueue((work, state));

    public Task Delay(TimeSpan time)
    {
        var timer = new TaskCompletionSource();
        timers.Enqueue(timer, (Now + time, number++));         // the number keeps equal times in order
        return timer.Task;
    }

    public void Run(Func<Task> main)
    {
        SynchronizationContext? previous = Current;
        SetSynchronizationContext(this);
        try
        {
            Task task = main();
            while (!task.IsCompleted)
            {
                if (ready.TryDequeue(out var item))
                {
                    item.Work(item.State);
                }
                else if (timers.TryDequeue(out TaskCompletionSource? timer, out var key))
                {
                    Now = key.Due;                             // nothing to do until then: jump
                    timer.SetResult();
                }
                else
                {
                    throw new InvalidOperationException("nothing is ready, no timer is set, and the work has not ended");
                }
            }
            task.GetAwaiter().GetResult();                     // completed: does not block, throws the original exception
        }
        finally
        {
            SetSynchronizationContext(previous);
        }
    }
}
