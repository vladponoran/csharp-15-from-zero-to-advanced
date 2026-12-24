// Exercise 39.2: five philosophers, five forks
foreach (bool ordered in new[] { false, true })
{
    var forks = new Lock[5];
    for (int i = 0; i < forks.Length; i++)
    {
        forks[i] = new Lock();
    }
    int meals = 0;
    Thread[] philosophers = [.. Enumerable.Range(0, 5).Select(i => new Thread(() => Dine(i, forks, ordered, ref meals)) { IsBackground = true })];
    Array.ForEach(philosophers, p => p.Start());
    DateTime end = DateTime.UtcNow.AddSeconds(3);
    bool all = philosophers.All(p => p.Join(end > DateTime.UtcNow ? end - DateTime.UtcNow : TimeSpan.Zero));
    Console.WriteLine($"{(ordered ? "smaller number first" : "left fork first"),-21}: all have finished: {all}, meals: {Volatile.Read(ref meals)}");
}

static void Dine(int seat, Lock[] forks, bool ordered, ref int meals)
{
    int left = seat, right = (seat + 1) % forks.Length;
    var (first, second) = ordered && left > right ? (right, left) : (left, right);
    for (int meal = 0; meal < 3; meal++)
    {
        lock (forks[first])
        {
            Thread.Sleep(20);                                  // reaching for the other fork
            lock (forks[second])
            {
                Interlocked.Increment(ref meals);
            }
        }
    }
}
