// Listing 39.16: four ways of creating an object on first use, asked by eight threads at once
Catalog? simple = null, published = null, locked = null;
var gate = new Lock();
var lazy = new Lazy<Catalog>(() => new Catalog());

Show("??=            ", () => simple ??= new Catalog());
Show("CompareExchange", () =>
{
    if (Volatile.Read(ref published) is null)
    {
        Interlocked.CompareExchange(ref published, new Catalog(), null);           // only the first one is stored
    }
    return published!;
});
Show("lock           ", () =>
{
    lock (gate)
    {
        return locked ??= new Catalog();
    }
});
Show("Lazy<T>        ", () => lazy.Value);

// What happens when the creation fails
foreach (var mode in new[] { LazyThreadSafetyMode.ExecutionAndPublication, LazyThreadSafetyMode.PublicationOnly })
{
    int attempts = 0;
    var file = new Lazy<string>(() => ++attempts == 1 ? throw new IOException("busy") : "the contents", mode);
    Console.WriteLine($"{mode}: {Try(file)}, then {Try(file)}, attempts: {attempts}");
}

static void Show(string label, Func<Catalog> get)
{
    Catalog.Created = 0;
    var seen = new Catalog[8];
    using var start = new Barrier(seen.Length);
    Thread[] threads = [.. Enumerable.Range(0, seen.Length).Select(i => new Thread(() =>
    {
        start.SignalAndWait();                                 // all at the same time
        seen[i] = get();
    }))];
    Array.ForEach(threads, t => t.Start());
    Array.ForEach(threads, t => t.Join());
    Console.WriteLine($"{label}: created {Catalog.Created}, objects in use: {seen.Distinct().Count()}");
}

static string Try(Lazy<string> lazy)
{
    try
    {
        return lazy.Value;
    }
    catch (IOException e)
    {
        return e.Message;
    }
}

class Catalog
{
    public static int Created;

    public Catalog()
    {
        Interlocked.Increment(ref Created);
        Thread.Sleep(50);                                      // creating it takes a while
    }
}
