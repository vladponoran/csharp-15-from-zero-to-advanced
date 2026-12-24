// Listing 36.10: what a thousand operations cost as threads, as tasks and as timers
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Count = 1_000;
Task.WaitAll(StartTasks());                                          // warm up the pool
using Process process = Process.GetCurrentProcess();
Console.WriteLine($"threads in the process at the start: {process.Threads.Count}");

Console.WriteLine($"{Count:N0} operations that do nothing:");
var watch = Stopwatch.StartNew();
JoinAll(StartThreads(0));
Console.WriteLine($"  as threads: {watch.Elapsed.TotalMilliseconds,6:F1} ms");
watch.Restart();
Task.WaitAll(StartTasks());
Console.WriteLine($"  as tasks:   {watch.Elapsed.TotalMilliseconds,6:F1} ms");

Console.WriteLine($"{Count:N0} operations that wait half a second:");
watch.Restart();
Thread[] sleepers = StartThreads(500);
Console.WriteLine($"  as threads: {ThreadCount()} threads in the process");
JoinAll(sleepers);
Console.WriteLine($"              {watch.Elapsed.TotalMilliseconds,6:F1} ms");
watch.Restart();
Task[] delays = Enumerable.Range(0, Count).Select(_ => Task.Delay(500)).ToArray();
Console.WriteLine($"  as delays:  {ThreadCount()} threads in the process");
Task.WaitAll(delays);
Console.WriteLine($"              {watch.Elapsed.TotalMilliseconds,6:F1} ms");

int ThreadCount()
{
    process.Refresh();                                               // the object keeps old values until then
    return process.Threads.Count;
}

static Thread[] StartThreads(int wait)
{
    var threads = new Thread[Count];
    for (int i = 0; i < Count; i++)
    {
        threads[i] = new Thread(() => Thread.Sleep(wait));
        threads[i].Start();
    }
    return threads;
}

static Task[] StartTasks() => Enumerable.Range(0, Count).Select(_ => Task.Run(() => { })).ToArray();
static void JoinAll(Thread[] threads) => Array.ForEach(threads, t => t.Join());
