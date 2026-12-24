// Listing 38.24: an object that owns a job in the background, and ends it when it is closed
var saved = new List<string>();
await using (var autosave = new Autosave(TimeSpan.FromMilliseconds(100), () => saved.Add($"copy {saved.Count + 1}")))
{
    await Task.Delay(350);                                     // the program does something else
    Console.WriteLine("the block ends");
}
int count = saved.Count;
await Task.Delay(250);
Console.WriteLine($"saved at least twice: {count >= 2}, saved after closing: {saved.Count - count}");

try
{
    await using var broken = new Autosave(TimeSpan.FromMilliseconds(20), () => throw new IOException("the disk is full"));
    await Task.Delay(100);
    Console.WriteLine("nobody has noticed the failure yet");
}
catch (IOException e)
{
    Console.WriteLine($"closing reported: {e.Message}");
}

sealed class Autosave : IAsyncDisposable
{
    private readonly CancellationTokenSource stop = new();
    private readonly Task running;                             // the job is never forgotten
    private bool closed;

    public Autosave(TimeSpan period, Action save) => running = RunAsync(period, save, stop.Token);

    private static async Task RunAsync(TimeSpan period, Action save, CancellationToken token)
    {
        using var timer = new PeriodicTimer(period);
        while (await timer.WaitForNextTickAsync(token))
        {
            save();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (closed)
        {
            return;
        }
        closed = true;
        stop.Cancel();                                         // 1. ask
        try
        {
            await running;                                     // 2. wait until it has really ended
        }
        catch (OperationCanceledException)
        {
            // the normal end of the job
        }
        finally
        {
            stop.Dispose();                                    // 3. only now nobody uses the token any more
        }
    }
}
