// Listing 39.9: the readers need the lock as well
var bank = new Bank(1_000, 1_000);
bool stop = false;
Task[] clerks = [.. Enumerable.Range(1, 2).Select(seed => Task.Run(() =>
{
    var random = new Random(seed);                             // one for each task: Random is not thread-safe
    while (!Volatile.Read(ref stop))
    {
        bank.Move(random.Next(-100, 101));
    }
}))];

int wrong = 0, wrongLocked = 0;
for (int i = 0; i < 200_000; i++)
{
    if (bank.CarelessTotal != 2_000)
    {
        wrong++;
    }
    if (bank.Total != 2_000)
    {
        wrongLocked++;
    }
}
Volatile.Write(ref stop, true);
await Task.WhenAll(clerks);

Console.WriteLine($"without the lock, a wrong total was seen: {wrong > 0}");
Console.WriteLine($"with the lock:                            {wrongLocked > 0}");
var (cash, vault) = bank.Snapshot();
Console.WriteLine($"in the end the total is                   {cash + vault}");

class Bank(int cash, int vault)
{
    private readonly Lock gate = new();                        // protects both fields: their sum never changes
    private int cash = cash, vault = vault;

    public void Move(int amount)
    {
        lock (gate)
        {
            cash -= amount;                                    // between these two lines, the total is wrong
            vault += amount;
        }
    }

    public int CarelessTotal => cash + vault;                  // looks harmless

    public int Total
    {
        get
        {
            lock (gate)
            {
                return cash + vault;
            }
        }
    }

    public (int Cash, int Vault) Snapshot()                    // both values, from the same moment
    {
        lock (gate)
        {
            return (cash, vault);
        }
    }
}
