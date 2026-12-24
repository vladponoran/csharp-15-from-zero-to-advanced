// Listing 40.25: looking for a race condition with many rounds, and with a hook at the dangerous place
Console.WriteLine($"one flow:                     {Failures(rounds: 20_000, threads: 1, new Hall(1, careful: false))}");
Console.WriteLine($"two threads:                  {Failures(rounds: 20_000, threads: 2, new Hall(1, careful: false))}");
Console.WriteLine($"two threads and a hook:       {Failures(rounds: 200, threads: 2, new Hall(1, careful: false) { Hook = () => Thread.Sleep(1) })}");
Console.WriteLine($"with a lock, the same tests:  {Failures(rounds: 20_000, threads: 2, new Hall(1, careful: true))}");
Console.WriteLine($"                              {Failures(rounds: 200, threads: 2, new Hall(1, careful: true) { Hook = () => Thread.Sleep(1) })}");

// Each round: everybody wants the last seat at the same moment. Afterwards the invariant is checked.
static string Failures(int rounds, int threads, Hall hall)
{
    int failures = 0, sold = 0;
    using var start = new Barrier(threads, _ =>                // nobody else is running while this delegate runs
    {
        if (sold > 1 || hall.Free < 0)
        {
            failures++;
        }
        sold = 0;
        hall.Free = 1;
    });
    Thread[] customers = [.. Enumerable.Range(0, threads).Select(_ => new Thread(() =>
    {
        start.SignalAndWait();
        for (int round = 0; round < rounds; round++)
        {
            if (hall.TryReserve())
            {
                Interlocked.Increment(ref sold);
            }
            start.SignalAndWait();                             // the end of this round, and the start of the next
        }
    }))];
    foreach (Thread customer in customers)
    {
        customer.Start();
    }
    foreach (Thread customer in customers)
    {
        customer.Join();
    }
    string share = failures == 0 ? "no failure in" : failures > rounds / 2 ? "failed in most of" : "failed in some of";
    return $"{share} {rounds} rounds";
}

sealed class Hall(int free, bool careful)
{
    private readonly Lock gate = new();

    public int Free { get; set; } = free;
    public Action? Hook { get; init; }                         // only for tests: called between the check and the action

    public bool TryReserve()
    {
        if (!careful)
        {
            return Reserve();
        }
        lock (gate)
        {
            return Reserve();
        }
    }

    private bool Reserve()
    {
        if (Free == 0)
        {
            return false;
        }
        Hook?.Invoke();
        Free--;
        return true;
    }
}
