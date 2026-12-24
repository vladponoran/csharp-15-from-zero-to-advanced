// Listing 39.3: a check is out of date as soon as it has been made
const int Rounds = 20_000;
int overdrawn = 0, twice = 0;
Account account = new(100);
Settings.Forget();

using var start = new Barrier(2, _ =>                          // runs when both have arrived, before they go on
{
    if (account.Balance < 0)
    {
        overdrawn++;
    }
    if (Settings.Created > 1)
    {
        twice++;
    }
    account = new Account(100);
    Settings.Forget();
});

Thread[] threads = [new(Play), new(Play)];
foreach (Thread thread in threads)
{
    thread.Start();
}
foreach (Thread thread in threads)
{
    thread.Join();
}
Console.WriteLine($"rounds: {Rounds}");
Console.WriteLine($"account overdrawn at least once:        {overdrawn > 0}");
Console.WriteLine($"two \"only\" objects at least once:       {twice > 0}");

void Play()
{
    for (int round = 0; round < Rounds; round++)
    {
        start.SignalAndWait();
        account.TryWithdraw(80);                               // 100 is enough for one of the two
        _ = Settings.Current;
    }
    start.SignalAndWait();                                     // the last round is examined, too
}

class Account(int balance)
{
    public int Balance { get; private set; } = balance;

    public bool TryWithdraw(int amount)
    {
        if (Balance < amount)                                  // the check...
        {
            return false;
        }
        Balance -= amount;                                     // ...and the action
        return true;
    }
}

class Settings
{
    private static Settings? current;
    private static int created;

    private Settings() => Interlocked.Increment(ref created);  // a counter that loses nothing (section 39.3)

    public static int Created => created;
    public static Settings Current => current ??= new Settings();                  // check, create, store

    public static void Forget()
    {
        current = null;
        created = 0;
    }
}
