// Listing 39.7: one lock for all the code that uses the same data
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Tasks = 4, Each = 1_000_000;
var gate = new Lock();
int shared = 0;
await RunAsync(() =>
{
    for (int i = 0; i < Each; i++)
    {
        lock (gate)                                            // one thread at a time
        {
            shared++;
        }
    }
});
Console.WriteLine($"four tasks: {shared:N0}, lost: {Tasks * Each - shared}");

var account = new Account(1_000);
int paid = 0;
await RunAsync(() =>
{
    for (int i = 0; i < 1_000; i++)
    {
        if (account.TryWithdraw(30))
        {
            Interlocked.Increment(ref paid);                   // a counter that loses nothing (section 39.3)
        }
    }
});
Console.WriteLine($"withdrawals of 30: {paid}, balance: {account.Balance}");

static Task RunAsync(Action work) => Task.WhenAll(Enumerable.Range(0, Tasks).Select(_ => Task.Run(work)));

class Account(int balance)
{
    private readonly Lock gate = new();                        // every object has a lock of its own
    private int balance = balance;

    public int Balance
    {
        get
        {
            lock (gate)
            {
                return balance;
            }
        }
    }

    public bool TryWithdraw(int amount)
    {
        lock (gate)                                            // the check and the action together
        {
            if (balance < amount)
            {
                return false;                                  // leaves the lock, too
            }
            balance -= amount;
            return true;
        }
    }
}
