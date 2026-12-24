// Listing 39.10: two threads, two locks, opposite order
var ana = new Account(1, 500);
var ion = new Account(2, 500);

Console.WriteLine($"careless: both have finished: {Finish(Careless)}");
ana = new Account(1, 500);                                     // the old objects stay locked forever
ion = new Account(2, 500);
Console.WriteLine($"ordered:  both have finished: {Finish(Ordered)}, balances {ana.Balance} and {ion.Balance}");

bool Finish(Action<Account, Account, int> transfer)
{
    var (a, b) = (ana, ion);
    var there = new Thread(() => transfer(a, b, 100)) { IsBackground = true };
    var back = new Thread(() => transfer(b, a, 30)) { IsBackground = true };
    there.Start();
    back.Start();
    return there.Join(1_000) & back.Join(1_000);
}

static void Careless(Account from, Account to, int amount)
{
    lock (from.Gate)
    {
        Thread.Sleep(100);                                     // makes the unlucky moment certain
        lock (to.Gate)                                         // the other thread has it, and wants ours
        {
            from.Balance -= amount;
            to.Balance += amount;
        }
    }
}

static void Ordered(Account from, Account to, int amount)
{
    if (from == to)
    {
        return;
    }
    var (first, second) = from.Id < to.Id ? (from, to) : (to, from);
    lock (first.Gate)                                          // always the smaller number first
    {
        Thread.Sleep(100);
        lock (second.Gate)
        {
            from.Balance -= amount;
            to.Balance += amount;
        }
    }
}

class Account(int id, int balance)
{
    public int Id => id;
    public Lock Gate { get; } = new();
    public int Balance { get; set; } = balance;                // to be used only while holding Gate
}
