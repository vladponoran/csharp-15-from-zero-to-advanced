// Listing 39.20: many readers together, a writer alone
using System.Diagnostics;

var prices = new PriceList();
var watch = Stopwatch.StartNew();
(int Price, int Readers)[] answers = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() => prices.Find("Dune"))));
Console.WriteLine($"four readers: about {About(watch)} ms, {answers.Max(a => a.Readers)} at the same time");

watch.Restart();
await Task.WhenAll(Task.Run(() => prices.Set("Emma", 9)), Task.Run(() => prices.Set("Kim", 7)));
Console.WriteLine($"two writers:  about {About(watch)} ms");

await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() => prices.GetOrAdd("Persuasion", 8))));
Console.WriteLine($"GetOrAdd from four tasks: added {prices.Added} time(s)");

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;            // rounded

class PriceList
{
    private readonly ReaderWriterLockSlim gate = new();
    private readonly Dictionary<string, int> prices = new() { ["Dune"] = 12 };

    public int Added { get; private set; }

    public (int Price, int Readers) Find(string title)
    {
        gate.EnterReadLock();                                  // shared with other readers
        try
        {
            Thread.Sleep(50);                                  // a long search
            int readers = gate.CurrentReadCount;
            Thread.Sleep(50);
            return (prices.GetValueOrDefault(title), readers);
        }
        finally
        {
            gate.ExitReadLock();
        }
    }

    public void Set(string title, int price)
    {
        gate.EnterWriteLock();                                 // no other writer, and no reader
        try
        {
            Thread.Sleep(100);
            prices[title] = price;
        }
        finally
        {
            gate.ExitWriteLock();
        }
    }

    public int GetOrAdd(string title, int price)
    {
        gate.EnterUpgradeableReadLock();                       // reads, and may turn into a writer
        try
        {
            if (prices.TryGetValue(title, out int known))
            {
                return known;
            }
            gate.EnterWriteLock();
            try
            {
                Added++;
                return prices[title] = price;
            }
            finally
            {
                gate.ExitWriteLock();
            }
        }
        finally
        {
            gate.ExitUpgradeableReadLock();
        }
    }
}
