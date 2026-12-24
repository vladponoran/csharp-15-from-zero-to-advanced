// Listing 40.15: an object whose data belongs to a single flow, so that it needs no lock
using System.Threading.Channels;

await using var till = new Till();
await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => till.PayInAsync(5)));
Console.WriteLine($"after 20 payments of 5: {await till.PayInAsync(0)}");

Task<int>[] withdrawals = [.. Enumerable.Range(0, 3).Select(_ => till.PayInAsync(-40))];
foreach (Task<int> withdrawal in withdrawals)
{
    try
    {
        Console.WriteLine($"withdrawn, balance {await withdrawal}");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"refused: {e.Message}");
    }
}

sealed class Till : IAsyncDisposable
{
    private readonly record struct Request(int Amount, TaskCompletionSource<int> Answer);

    private readonly Channel<Request> requests = Channel.CreateUnbounded<Request>(new UnboundedChannelOptions { SingleReader = true });
    private readonly Task working;

    public Till() => working = WorkAsync();

    // May be called from any thread: it only puts the request into the channel and returns the task of the answer.
    public Task<int> PayInAsync(int amount)
    {
        var answer = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        ObjectDisposedException.ThrowIf(!requests.Writer.TryWrite(new Request(amount, answer)), this);
        return answer.Task;
    }

    private async Task WorkAsync()
    {
        int balance = 0;                                       // a local variable: nobody else can reach it
        await foreach (var (amount, answer) in requests.Reader.ReadAllAsync())
        {
            await Task.Delay(1);                               // asks the server of the bank
            if (balance + amount < 0)
            {
                answer.SetException(new InvalidOperationException($"only {balance} left"));
                continue;                                      // one refused request must not end the loop
            }
            balance += amount;
            answer.SetResult(balance);
        }
    }

    public async ValueTask DisposeAsync()
    {
        requests.Writer.TryComplete();                         // no new requests; the old ones are still answered
        await working;
    }
}
