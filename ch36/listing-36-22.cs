// Listing 36.22: exceptions that nobody looks at
using System.Runtime.CompilerServices;

TaskScheduler.UnobservedTaskException += (_, e) =>
    Console.WriteLine($"  unobserved: {e.Exception.InnerException!.Message}");

Console.WriteLine("forgotten:");
StartAndForget("the backup failed", look: false);
CollectGarbage();
Console.WriteLine("looked at:");
StartAndForget("the copy failed", look: true);
CollectGarbage();
Console.WriteLine("logged by a continuation:");
StartAndLog("the export failed");
CollectGarbage();
Console.WriteLine("the program ends normally");

[MethodImpl(MethodImplOptions.NoInlining)]
static void StartAndForget(string message, bool look)
{
    Task task = Task.Run(() => { throw new IOException(message); });
    while (!task.IsCompleted)                                  // waits without observing the exception
    {
        Thread.Sleep(10);
    }
    if (look)
    {
        Console.WriteLine($"  Exception read: {task.Exception!.InnerException!.Message}");
    }
}

[MethodImpl(MethodImplOptions.NoInlining)]
static void StartAndLog(string message)
{
    Task.Run(() => { throw new IOException(message); })
        .ContinueWith(t => Console.WriteLine($"  log: {t.Exception!.InnerException!.Message}"), TaskContinuationOptions.OnlyOnFaulted);
    Thread.Sleep(100);
}

// Only for the demonstration: the event is raised when a forgotten task is collected
static void CollectGarbage()
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
    Thread.Sleep(50);
}
