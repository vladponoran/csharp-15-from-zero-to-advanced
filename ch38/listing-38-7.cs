// Listing 38.7: a linked source obeys several masters
using var closing = new CancellationTokenSource();             // the whole program
var searches = new List<(string Text, CancellationTokenSource Stop, Task<string> Task)>();
foreach (string text in new[] { "dune", "emma", "kim" })
{
    var stop = CancellationTokenSource.CreateLinkedTokenSource(closing.Token);     // this search, or the whole program
    searches.Add((text, stop, SearchAsync(text, stop.Token, closing.Token)));
}

searches[1].Stop.Cancel();                                     // the reader gives up one search
Console.WriteLine($"the program is closing: {closing.IsCancellationRequested}");
await Task.Delay(100);
closing.Cancel();                                              // now everything that is still going on
Console.WriteLine($"the search for kim is asked to stop: {searches[2].Stop.IsCancellationRequested}");

foreach (var (text, stop, task) in searches)
{
    Console.WriteLine($"{text}: {await task}");
    stop.Dispose();                                            // removes the link to the long-lived source
}

static async Task<string> SearchAsync(string text, CancellationToken token, CancellationToken closing)
{
    try
    {
        await Task.Delay(text == "dune" ? 50 : 5_000, token);
        return "3 results";
    }
    catch (OperationCanceledException) when (closing.IsCancellationRequested)
    {
        return "stopped, the program is closing";
    }
    catch (OperationCanceledException)
    {
        return "stopped by the reader";
    }
}
