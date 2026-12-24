// Listing 40.20: several workers for the slowest stage
using System.Diagnostics;
using System.Threading.Channels;

foreach (int workers in new[] { 1, 2, 4, 8 })
{
    var watch = Stopwatch.StartNew();
    Channel<int> scanned = Channel.CreateBounded<int>(8);
    Channel<int> read = Channel.CreateBounded<int>(8);
    Task scanning = ScanAsync(scanned.Writer);
    Task reading = ReadPagesAsync(scanned.Reader, read.Writer, workers);
    List<int> pages = await read.Reader.ReadAllAsync().ToListAsync();
    await Task.WhenAll(scanning, reading);
    bool ordered = pages.SequenceEqual(pages.Order());
    Console.WriteLine($"{workers} reading: about {(watch.ElapsedMilliseconds + 50) / 100 * 100,4} ms, pages {pages.Count}, still in order: {ordered}");
}

static async Task ScanAsync(ChannelWriter<int> output)
{
    for (int n = 1; n <= 16; n++)
    {
        await Task.Delay(50);
        await output.WriteAsync(n);
    }
    output.Complete();
}

static async Task ReadPagesAsync(ChannelReader<int> input, ChannelWriter<int> output, int workers)
{
    await Task.WhenAll(Enumerable.Range(0, workers).Select(async _ =>
    {
        await foreach (int n in input.ReadAllAsync())          // the workers share the input
        {
            await Task.Delay(n % 4 == 1 ? 350 : 150);          // every fourth page is hard to read
            await output.WriteAsync(n);
        }
    }));
    output.Complete();                                         // after the last worker
}
