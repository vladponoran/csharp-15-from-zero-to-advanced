// Listing 12.6: exception safety: a failed operation must not leave half-done changes
int[] balances = [100, 50];
Run("unsafe, to account 5", 1, balances, 0, 5, 30);

balances = [100, 50];
Run("safe, to account 5", 2, balances, 0, 5, 30);
Run("safe, to account 1", 2, balances, 0, 1, 30);

balances = [100, int.MaxValue - 10];
Run("rollback, overflow", 3, balances, 0, 1, 30);

static void Run(string label, int mode, int[] accounts, int from, int to, int amount)
{
    Console.WriteLine($"{label,-21} before [{string.Join(", ", accounts)}]");
    try
    {
        switch (mode)
        {
            case 1: TransferUnsafe(accounts, from, to, amount); break;
            case 2: TransferSafe(accounts, from, to, amount); break;
            default: TransferWithRollback(accounts, from, to, amount); break;
        }
        Console.WriteLine($"{"",-21} done");
    }
    catch (Exception e)
    {
        Console.WriteLine($"{"",-21} failed: {e.GetType().Name}");
    }
    Console.WriteLine($"{"",-21} after  [{string.Join(", ", accounts)}]");
}

// Changes the first account, then fails on the second: the money disappears
static void TransferUnsafe(int[] accounts, int from, int to, int amount)
{
    accounts[from] -= amount;
    accounts[to] += amount;                         // IndexOutOfRangeException for to = 5
}

// Computes everything that can fail first, and changes the data only at the end
static void TransferSafe(int[] accounts, int from, int to, int amount)
{
    int newFrom = checked(accounts[from] - amount);
    int newTo = checked(accounts[to] + amount);     // may throw: nothing has changed yet
    accounts[from] = newFrom;                       // these two assignments cannot fail
    accounts[to] = newTo;
}

// Changes the data, and undoes the change if a later step fails
static void TransferWithRollback(int[] accounts, int from, int to, int amount)
{
    accounts[from] -= amount;
    try
    {
        accounts[to] = checked(accounts[to] + amount);
    }
    catch
    {
        accounts[from] += amount;                   // restore the first account
        throw;                                      // and let the caller know
    }
}
