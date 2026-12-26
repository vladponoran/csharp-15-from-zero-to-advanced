// Listing 37.16: results in the order of the list, and in the order of completion
using System.Diagnostics;

int[] delays = [300, 100, 200];

Console.WriteLine("awaited in the order of the list:");
var watch = Stopwatch.StartNew();
Task<int>[] tasks = [.. delays.Select(WorkAsync)];
foreach (Task<int> task in tasks)
{
    Show(await task);
}

Console.WriteLine("Task.WhenEach:");
watch.Restart();
await foreach (Task<int> task in Task.WhenEach(delays.Select(WorkAsync)))
{
    Show(await task);                                          // the task has completed: no pause here
}

Console.WriteLine("each with its own next step, and WhenAll:");
watch.Restart();
await Task.WhenAll(delays.Select(async delay => Show(await WorkAsync(delay))));

void Show(int value) => Console.WriteLine($"  {value} at about {(watch.ElapsedMilliseconds + 50) / 100 * 100} ms");
static async Task<int> WorkAsync(int milliseconds) { await Task.Delay(milliseconds); return milliseconds; }
