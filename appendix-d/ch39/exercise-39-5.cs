// Exercise 39.5: the repaired price service
int requests = 0;
var service = new PriceService(async (title, token) =>
{
    Interlocked.Increment(ref requests);
    await Task.Delay(20, token);
    return title.Length;
});
service.Changed += (_, title) =>
{
    // a listener that needs the service on another thread
    if (!Task.Run(() => service.Count).Wait(1_000))
    {
        Console.WriteLine("deadlock");
    }
};
string[] titles = [.. Enumerable.Range(1, 40).Select(n => new string('x', n % 8 + 1))];
await service.LoadAsync(titles, CancellationToken.None);
Console.WriteLine($"prices: {service.Count}, requests: {requests}, total: {service.Total}");
Console.WriteLine($"snapshot: {string.Join(" ", service.Prices().OrderBy(p => p.Value).Select(p => p.Value))}");

sealed class PriceService(Func<string, CancellationToken, Task<int>> fetch)
{
    private readonly Lock gate = new();                        // protects prices and total, and nobody else can lock it
    private readonly Dictionary<string, int> prices = [];
    private int total;

    public event EventHandler<string>? Changed;

    public int Count
    {
        get
        {
            lock (gate)
            {
                return prices.Count;
            }
        }
    }

    public int Total
    {
        get
        {
            lock (gate)
            {
                return total;
            }
        }
    }

    public KeyValuePair<string, int>[] Prices()                // a copy
    {
        lock (gate)
        {
            return [.. prices];
        }
    }

    public Task LoadAsync(IEnumerable<string> titles, CancellationToken token) =>
        Parallel.ForEachAsync(titles.Distinct(), new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = token }, async (title, t) =>
        {
            int price = await fetch(title, t);                 // no lock during the request
            lock (gate)
            {
                total += price - prices.GetValueOrDefault(title);
                prices[title] = price;
            }
            Changed?.Invoke(this, title);                      // after the lock
        });
}
