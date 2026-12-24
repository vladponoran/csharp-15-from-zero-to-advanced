// Listing 40.18: one stage fails, and the others wait forever
using System.Threading.Channels;

Channel<int> scanned = Channel.CreateBounded<int>(2);
Channel<int> read = Channel.CreateBounded<int>(2);
int stored = 0;
Task scanning = Task.Run(async () =>
{
    for (int n = 1; n <= 100; n++)
    {
        await scanned.Writer.WriteAsync(n);
    }
    scanned.Writer.Complete();
});
Task reading = Task.Run(async () =>
{
    await foreach (int n in scanned.Reader.ReadAllAsync())
    {
        await read.Writer.WriteAsync(n == 5 ? throw new FormatException("page 5 cannot be read") : n);
    }
    read.Writer.Complete();
});
Task storing = Task.Run(async () =>
{
    await foreach (int n in read.Reader.ReadAllAsync())
    {
        stored++;
    }
});

try
{
    await Task.WhenAll(scanning, reading, storing).WaitAsync(TimeSpan.FromSeconds(1));
}
catch (Exception e)
{
    Console.WriteLine($"after one second: {e.GetType().Name}");
}
Console.WriteLine($"scanning: {Describe(scanning)}, {scanned.Reader.Count} elements wait in its channel");
Console.WriteLine($"reading:  {Describe(reading)}");
Console.WriteLine($"storing:  {Describe(storing)}, stored {stored}");

static string Describe(Task task) => task.IsCompleted ? $"{task.Status} ({task.Exception?.InnerException?.Message})" : "still waiting";
