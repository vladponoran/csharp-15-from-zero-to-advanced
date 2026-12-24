// Exercise 40.3: how many workers does each stage need?
using System.Diagnostics;
using System.Globalization;
using System.Threading.Channels;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Pages = 40;
int[] times = [50, 200, 100];                                  // milliseconds for each page, in each stage
foreach (int[] workers in new int[][] { [1, 1, 1], [1, 4, 1], [1, 4, 2], [2, 8, 4], [1, 16, 2] })
{
    double slowest = times.Zip(workers, (time, count) => (double)time / count).Max();
    double predicted = Pages * slowest + times.Sum();
    double measured = await MeasureAsync(workers);
    Console.WriteLine($"workers {string.Join(", ", workers),-8} the slowest stage needs {slowest,3} ms per page, predicted {predicted / 1000:0.0} s, measured {measured:0.0} s");
}

async Task<double> MeasureAsync(int[] workers)
{
    var watch = Stopwatch.StartNew();
    Channel<int> source = Channel.CreateUnbounded<int>();
    for (int n = 1; n <= Pages; n++)
    {
        source.Writer.TryWrite(n);
    }
    source.Writer.Complete();
    ChannelReader<int> current = source.Reader;
    for (int stage = 0; stage < times.Length; stage++)
    {
        current = Stage(current, workers[stage], times[stage]);
    }
    await current.ReadAllAsync().CountAsync();
    return watch.Elapsed.TotalSeconds;
}

static ChannelReader<int> Stage(ChannelReader<int> input, int workers, int milliseconds)
{
    Channel<int> output = Channel.CreateBounded<int>(workers);
    _ = RunAsync();
    return output.Reader;

    async Task RunAsync()
    {
        await Task.WhenAll(Enumerable.Range(0, workers).Select(async _ =>
        {
            await foreach (int page in input.ReadAllAsync())
            {
                await Task.Delay(milliseconds);
                await output.Writer.WriteAsync(page);
            }
        }));
        output.Writer.Complete();
    }
}
