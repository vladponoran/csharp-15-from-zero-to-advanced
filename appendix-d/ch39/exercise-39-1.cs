// Exercise 39.1: measurements that always belong together
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var statistics = new Statistics();
Console.WriteLine($"empty:   {statistics.Read()}");
bool stop = false;
int impossible = 0;
Task watching = Task.Run(() =>
{
    while (!Volatile.Read(ref stop))
    {
        Summary s = statistics.Read();
        if (s.Count > 0 && s.Average != 50)                    // the values always come in pairs with this average
        {
            impossible++;
        }
    }
});
await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() =>
{
    for (int i = 0; i < 50_000; i++)
    {
        statistics.AddPair(i % 50, 100 - i % 50);
    }
})));
Volatile.Write(ref stop, true);
await watching;
Console.WriteLine($"at last: {statistics.Read()}, impossible summaries: {impossible}");

readonly record struct Summary(int Count, double Minimum, double Maximum, double Average);

class Statistics
{
    private readonly Lock gate = new();                        // protects the four fields below
    private int count;
    private double sum, minimum = double.PositiveInfinity, maximum = double.NegativeInfinity;

    public void Add(double value)
    {
        lock (gate)
        {
            count++;
            sum += value;
            minimum = Math.Min(minimum, value);
            maximum = Math.Max(maximum, value);
        }
    }

    public void AddPair(double first, double second)
    {
        lock (gate)                                            // both or none, for everybody who reads
        {
            Add(first);                                        // enters the same lock again
            Add(second);
        }
    }

    public Summary Read()
    {
        lock (gate)
        {
            return count == 0 ? default : new(count, minimum, maximum, sum / count);
        }
    }
}
