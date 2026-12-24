// Listing 39.28: GetOrAdd stores one value, but may create several
using System.Collections.Concurrent;

int created = 0;
var plain = new ConcurrentDictionary<string, Report>();
Report[] seen = AskTogether(() => plain.GetOrAdd("2027", year => new Report(year, ref created)));
Console.WriteLine($"GetOrAdd:            created {created}, objects in use: {seen.Distinct().Count()}");

created = 0;
var lazy = new ConcurrentDictionary<string, Lazy<Report>>();
seen = AskTogether(() => lazy.GetOrAdd("2027", year => new Lazy<Report>(() => new Report(year, ref created))).Value);
Console.WriteLine($"GetOrAdd with Lazy:  created {created}, objects in use: {seen.Distinct().Count()}");

// An argument for the factory: a static lambda captures nothing
var prices = new ConcurrentDictionary<string, decimal>();
decimal rate = 1.09m;
decimal gross = prices.GetOrAdd("Dune", static (title, factor) => title.Length * 2.5m * factor, rate);
Console.WriteLine(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"factory argument:    {gross}"));

static Report[] AskTogether(Func<Report> ask)
{
    var seen = new Report[8];
    using var start = new Barrier(seen.Length);
    Thread[] threads = [.. Enumerable.Range(0, seen.Length).Select(i => new Thread(() =>
    {
        start.SignalAndWait();
        seen[i] = ask();
    }))];
    Array.ForEach(threads, t => t.Start());
    Array.ForEach(threads, t => t.Join());
    return seen;
}

class Report
{
    public Report(string year, ref int created)
    {
        Interlocked.Increment(ref created);
        Thread.Sleep(50);                                      // expensive
        Year = year;
    }

    public string Year { get; }
}
