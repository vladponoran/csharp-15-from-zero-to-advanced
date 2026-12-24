// Exercise 36.1: a relay of threads
string[] runners = ["Ana", "Ion", "Maria"];

// (a) All at once: each thread writes its report in its own slot
var reports = new string[runners.Length];
var threads = new Thread[runners.Length];
for (int i = 0; i < runners.Length; i++)
{
    int lane = i;
    threads[i] = new Thread(() => reports[lane] = Run(runners[lane], laps: 3 - lane)) { Name = runners[i] };
    threads[i].Start();
}
foreach (Thread thread in threads)
{
    thread.Join();
}
Console.WriteLine("race:");
Console.WriteLine($"  {string.Join("\n  ", reports)}");

// (b) One after another: each thread first waits for the previous one
Console.WriteLine("relay:");
Thread? previous = null;
foreach (string name in runners)
{
    Thread? before = previous;                         // a copy: previous changes in the loop
    previous = new Thread(() =>
    {
        before?.Join();
        Console.WriteLine($"  {Run(name, laps: 1)}");
    });
    previous.Start();
}
previous!.Join();

// (c) A limit on the wait, and a background thread that does not keep the program alive
var spectator = new Thread(() => Thread.Sleep(Timeout.Infinite)) { IsBackground = true };
spectator.Start();
Console.WriteLine($"spectator left within 100 ms: {spectator.Join(100)}");
Console.WriteLine("the stadium closes");

static string Run(string name, int laps)
{
    Thread.Sleep(laps * 50);
    return $"{name} ran {laps} lap(s)";
}
