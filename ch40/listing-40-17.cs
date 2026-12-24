// Listing 40.17: three stages, one book after another and as a pipeline
using System.Diagnostics;
using System.Threading.Channels;

const int Books = 8;
var watch = Stopwatch.StartNew();
for (int n = 1; n <= Books; n++)
{
    await StepAsync(50);
    await StepAsync(100);
    await StepAsync(50);
    if (n == 1)
    {
        Console.WriteLine($"one after another: first book after about {Rounded(watch),4} ms");
    }
}
Console.WriteLine($"one after another: last book after about  {Rounded(watch),4} ms");

watch.Restart();
Channel<int> scanned = Channel.CreateBounded<int>(2);
Channel<int> read = Channel.CreateBounded<int>(2);
Task scanning = Task.Run(async () =>                           // stage 1: writes only
{
    for (int n = 1; n <= Books; n++)
    {
        await StepAsync(50);
        await scanned.Writer.WriteAsync(n);
    }
    scanned.Writer.Complete();
});
Task reading = Task.Run(async () =>                            // stage 2: reads from one channel, writes to the next
{
    await foreach (int n in scanned.Reader.ReadAllAsync())
    {
        await StepAsync(100);
        await read.Writer.WriteAsync(n);
    }
    read.Writer.Complete();                                    // the end is passed on
});
Task storing = Task.Run(async () =>                            // stage 3: reads only
{
    await foreach (int n in read.Reader.ReadAllAsync())
    {
        await StepAsync(50);
        if (n == 1)
        {
            Console.WriteLine($"pipeline:          first book after about {Rounded(watch),4} ms");
        }
    }
});
await Task.WhenAll(scanning, reading, storing);
Console.WriteLine($"pipeline:          last book after about  {Rounded(watch),4} ms");

static Task StepAsync(int milliseconds) => Task.Delay(milliseconds);

static long Rounded(Stopwatch watch) => (watch.ElapsedMilliseconds + 25) / 100 * 100;
