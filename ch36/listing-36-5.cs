// Listing 36.5: a thousand work items on the thread pool, and the threads that ran them
const int Items = 1_000;

ThreadPool.GetMinThreads(out int minimum, out _);
ThreadPool.GetMaxThreads(out int maximum, out _);
Console.WriteLine($"pool: minimum {minimum}, maximum {maximum}, threads now {ThreadPool.ThreadCount}");

int[] ranOn = new int[Items];                               // slot n belongs to item n alone
bool[] onPool = new bool[Items];
bool[] inBackground = new bool[Items];
using var remaining = new CountdownEvent(Items);            // opens when it has been signaled Items times
for (int i = 0; i < Items; i++)
{
    int item = i;
    ThreadPool.QueueUserWorkItem(_ =>
    {
        ranOn[item] = Environment.CurrentManagedThreadId;
        onPool[item] = Thread.CurrentThread.IsThreadPoolThread;
        inBackground[item] = Thread.CurrentThread.IsBackground;
        Thread.SpinWait(20_000);                            // a little work for the processor
        remaining.Signal();
    });
}
remaining.Wait();

Console.WriteLine($"items run: {ranOn.Count(id => id != 0)}");
Console.WriteLine($"different threads used: {ranOn.Distinct().Count()}");
Console.WriteLine($"all on pool threads: {onPool.All(p => p)}, all in the background: {inBackground.All(b => b)}");
Console.WriteLine($"main ran an item: {ranOn.Contains(Environment.CurrentManagedThreadId)}");
var busiest = ranOn.CountBy(id => id).MaxBy(pair => pair.Value);
Console.WriteLine($"the busiest thread ran {busiest.Value} items");
