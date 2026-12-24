// Listing 39.32: readers without a lock: an immutable snapshot, replaced as a whole
using System.Collections.Frozen;

var prices = new PriceTable(new Dictionary<string, decimal> { ["Dune"] = 100, ["Emma"] = 100, ["Kim"] = 100 });
bool stop = false;
Task updating = Task.Run(() =>
{
    for (int round = 0; !Volatile.Read(ref stop); round++)
    {
        decimal price = round % 2 == 0 ? 200 : 100;
        prices.Replace(new Dictionary<string, decimal> { ["Dune"] = price, ["Emma"] = price, ["Kim"] = price });
    }
});

int mixed = 0, versions = 0;
FrozenDictionary<string, decimal>? last = null;
for (int i = 0; i < 200_000; i++)
{
    FrozenDictionary<string, decimal> now = prices.Current;    // read once, and then used for the whole calculation
    if (now["Dune"] != now["Emma"] || now["Emma"] != now["Kim"])
    {
        mixed++;
    }
    if (!ReferenceEquals(now, last))
    {
        versions++;
        last = now;
    }
}
Volatile.Write(ref stop, true);
await updating;
Console.WriteLine($"several versions seen: {versions > 1}, mixtures of two versions: {mixed}");

class PriceTable(IReadOnlyDictionary<string, decimal> initial)
{
    private volatile FrozenDictionary<string, decimal> current = initial.ToFrozenDictionary();

    public FrozenDictionary<string, decimal> Current => current;

    public void Replace(IReadOnlyDictionary<string, decimal> prices) => current = prices.ToFrozenDictionary();
}
