// Listing 33.16: OrderBy followed by First or Take does not sort everything
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var random = new Random(42);                      // a fixed seed: the same numbers on every run
int[] prices = [.. Enumerable.Range(0, 10_000).Select(_ => random.Next(1_000_000))];
var counter = new CountingComparer();

Measure("OrderBy().ToList()", () => prices.OrderBy(p => p, counter).ToList()[0]);
Measure("OrderBy().First()", () => prices.OrderBy(p => p, counter).First());
Measure("OrderBy().Take(10)", () => prices.OrderBy(p => p, counter).Take(10).ToList()[0]);
Measure("OrderBy().Take(1000)", () => prices.OrderBy(p => p, counter).Take(1000).ToList()[0]);
Measure("OrderBy().ElementAt(5000)", () => prices.OrderBy(p => p, counter).ElementAt(5000));
Measure("MinBy()", () => prices.MinBy(p => p, counter));

void Measure(string label, Func<int> query)
{
    counter.Calls = 0;
    int result = query();
    Console.WriteLine($"{label,-26} {result,7}  {counter.Calls,8:N0} comparisons");
}

class CountingComparer : IComparer<int>
{
    public long Calls;
    public int Compare(int x, int y)
    {
        Calls++;
        return x.CompareTo(y);
    }
}
