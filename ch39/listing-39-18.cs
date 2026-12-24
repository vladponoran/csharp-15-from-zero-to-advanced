// Listing 39.18: a critical section that contains an await
var careless = new Till(protect: false);
await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => careless.PayInAsync(5)));
Console.WriteLine($"without protection: {careless.Balance}");

var till = new Till(protect: true);
await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => till.PayInAsync(5)));
Console.WriteLine($"with SemaphoreSlim: {till.Balance}");

using var source = new CancellationTokenSource(50);
Task slow = till.PayInAsync(5, 300);                           // occupies the till for 300 ms
try
{
    await till.PayInAsync(5, 0, source.Token);                 // gives up waiting after 50
}
catch (OperationCanceledException)
{
    Console.WriteLine("one customer has left the queue");
}
await slow;
Console.WriteLine($"in the end:         {till.Balance}");

class Till(bool protect)
{
    private readonly SemaphoreSlim gate = new(initialCount: 1, maxCount: 1);
    private int balance;

    public int Balance => balance;                             // read here only when nobody is paying

    public async Task PayInAsync(int amount, int milliseconds = 5, CancellationToken token = default)
    {
        if (!protect)
        {
            await StoreAsync(amount, milliseconds);
            return;
        }
        await gate.WaitAsync(token);                           // before the try block: no entry, no Release
        try
        {
            await StoreAsync(amount, milliseconds);
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task StoreAsync(int amount, int milliseconds)
    {
        int read = balance;
        await Task.Delay(milliseconds);                        // asks the server of the bank
        balance = read + amount;
    }
}
