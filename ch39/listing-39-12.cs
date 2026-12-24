// Listing 39.12: calling unknown code while holding a lock
foreach (bool insideLock in new[] { true, false })
{
    var shelf = new Shelf(insideLock);
    shelf.Added += (_, title) =>
    {
        // A listener that waits for another thread, which needs the shelf
        Task<int> counting = Task.Run(() => shelf.Count);
        Console.WriteLine($"  {title}: the count was known in time: {counting.Wait(500)}");
    };
    Console.WriteLine($"event raised {(insideLock ? "inside" : "after")} the lock");
    shelf.Add("Dune");
}

class Shelf(bool raiseInsideLock)
{
    private readonly Lock gate = new();
    private readonly List<string> titles = [];

    public event EventHandler<string>? Added;

    public int Count
    {
        get
        {
            lock (gate)
            {
                return titles.Count;
            }
        }
    }

    public void Add(string title)
    {
        lock (gate)
        {
            titles.Add(title);
            if (raiseInsideLock)
            {
                Added?.Invoke(this, title);                    // whatever the listeners do, they do it in here
            }
        }
        if (!raiseInsideLock)
        {
            Added?.Invoke(this, title);
        }
    }
}
