// Listing 39.23: failures, a request to stop, and a limit
int ended = 0;
try
{
    Parallel.For(0, 1_000, i =>
    {
        if (i % 100 == 50)
        {
            throw new FormatException($"round {i}");
        }
        Interlocked.Increment(ref ended);
    });
}
catch (AggregateException e)
{
    Console.WriteLine($"{e.GetType().Name} with FormatException only: {e.InnerExceptions.All(x => x is FormatException)}; all rounds: {ended == 990}");
}

using var source = new CancellationTokenSource(100);
var options = new ParallelOptions { MaxDegreeOfParallelism = 2, CancellationToken = source.Token };
int running = 0, highest = 0;
var gate = new Lock();
try
{
    Parallel.For(0, 1_000, options, i =>
    {
        lock (gate)
        {
            highest = Math.Max(highest, ++running);
        }
        Thread.Sleep(10);
        lock (gate)
        {
            running--;
        }
    });
}
catch (OperationCanceledException e)                           // not wrapped in an AggregateException
{
    Console.WriteLine($"{e.GetType().Name}, at most {highest} rounds at the same time, still running: {running}");
}
