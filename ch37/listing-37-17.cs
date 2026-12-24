// Listing 37.17: what Task<T> and ValueTask<T> allocate when the answer is usually known
#:property Optimize=true
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var prices = new PriceList();
await prices.GetAsync("Dune");                                 // the first call fetches the price
await prices.GetValueAsync("Dune");

const int Calls = 100_000;
long before = GC.GetAllocatedBytesForCurrentThread();
decimal total = 0;
for (int i = 0; i < Calls; i++)
{
    total += await prices.GetAsync("Dune");
}
Report("Task<decimal>");

before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Calls; i++)
{
    total += await prices.GetValueAsync("Dune");
}
Report("ValueTask<decimal>");
Console.WriteLine($"requests sent: {prices.Requests}, total: {total:N0}");

// Results that the runtime keeps ready as completed tasks
Console.WriteLine($"same task for true: {ReferenceEquals(YesAsync(), YesAsync())}, for 5: {ReferenceEquals(NumberAsync(5), NumberAsync(5))}, for 500: {ReferenceEquals(NumberAsync(500), NumberAsync(500))}");

void Report(string label) =>
    Console.WriteLine($"{label,-19} {(GC.GetAllocatedBytesForCurrentThread() - before) / (double)Calls,5:F1} bytes per call");

static async Task<bool> YesAsync() => true;
static async Task<int> NumberAsync(int n) => n;

class PriceList
{
    private readonly Dictionary<string, decimal> known = [];
    public int Requests { get; private set; }

    public async Task<decimal> GetAsync(string title) =>
        known.TryGetValue(title, out decimal price) ? price : known[title] = await FetchAsync(title);

    public async ValueTask<decimal> GetValueAsync(string title) =>
        known.TryGetValue(title, out decimal price) ? price : known[title] = await FetchAsync(title);

    private async Task<decimal> FetchAsync(string title)
    {
        Requests++;
        await Task.Delay(50);
        return title.Length * 2.5m;
    }
}
