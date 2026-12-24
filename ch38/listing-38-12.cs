// Listing 38.12: the same work every 200 milliseconds, until somebody asks it to stop
using System.Diagnostics;

using var source = new CancellationTokenSource(1_100);
var watch = Stopwatch.StartNew();
using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(200));
int round = 0;
try
{
    while (await timer.WaitForNextTickAsync(source.Token))
    {
        round++;
        Console.WriteLine($"round {round} begins at about {About(watch)} ms");
        await Task.Delay(round == 2 ? 500 : 50);               // the second round takes longer than two periods
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine($"stopped at about {About(watch)} ms");
}

ValueTask<bool> last = timer.WaitForNextTickAsync();
timer.Dispose();
Console.WriteLine($"after Dispose, the wait returns {await last}");

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;     // rounded
