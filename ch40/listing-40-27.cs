// Listing 40.27: a trace that tells where a program stands still
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Channels;

var trace = new Trace();
Channel<int> pages = Channel.CreateBounded<int>(1);
Task everything = Task.WhenAll(
    trace.RunAsync("scanner", async () =>
    {
        for (int n = 1; n <= 3; n++)
        {
            trace.Add($"writes page {n}");
            await pages.Writer.WriteAsync(n);
        }
        trace.Add("has finished");                             // but has forgotten to call Complete
    }),
    trace.RunAsync("printer", async () =>
    {
        while (true)
        {
            trace.Add("waits for a page");
            if (!await pages.Reader.WaitToReadAsync() || !pages.Reader.TryRead(out int n))
            {
                break;
            }
            await Task.Delay(20);
            trace.Add($"has printed page {n}");
        }
    }));

try
{
    await everything.WaitAsync(TimeSpan.FromSeconds(1));
}
catch (TimeoutException)
{
    Console.WriteLine("The program stands still. The last entry of each flow:");
    foreach (Entry last in trace.Entries.GroupBy(e => e.Flow).Select(flow => flow.Last()))
    {
        Console.WriteLine($"  {last.Flow} {last.Text}");
    }
    Console.WriteLine("The printer in detail:");
    foreach (Entry e in trace.Entries.Where(e => e.Flow == "printer"))
    {
        Console.WriteLine($"  {e.Text}");
    }
}

record Entry(string Flow, string Text, TimeSpan Time, int Thread);

// Collects entries in memory, which disturbs the program less than writing them out at once.
sealed class Trace
{
    private static readonly AsyncLocal<string?> current = new();                   // follows a flow from thread to thread
    private readonly ConcurrentQueue<Entry> entries = new();
    private readonly long start = Stopwatch.GetTimestamp();

    public Entry[] Entries => entries.ToArray();

    public async Task RunAsync(string flow, Func<Task> work)
    {
        current.Value = flow;                                  // valid until the end of this async method
        await work();
    }

    public void Add(string text) =>
        entries.Enqueue(new(current.Value ?? "?", text, Stopwatch.GetElapsedTime(start), Environment.CurrentManagedThreadId));
}
