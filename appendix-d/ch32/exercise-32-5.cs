// Exercise 32.5: a year of monthly sales, analyzed with LINQ
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string[] months = CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedMonthNames[..12];
decimal[] sales = [1200, 1350, 1100, 1500, 1720, 1680, 1900, 2100, 2050, 1800, 2300, 2600];

// (a) The total, the best month and the months above the average
decimal total = sales.Sum();
decimal average = sales.Average();
var best = months.Zip(sales).MaxBy(m => m.Second);
Console.WriteLine($"total {total}, average {average:0.00}, best {best.First} ({best.Second})");
Console.WriteLine($"above average: {string.Join(", ", months.Zip(sales).Where(m => m.Second > average).Select(m => m.First))}");

// (b) The change from each month to the next: the sequence zipped with itself, shifted by one
var changes = sales.Zip(sales.Skip(1), (before, after) => after - before).ToArray();
Console.WriteLine($"changes: {string.Join(" ", changes.Select(c => c.ToString("+0;-0;0")))}");

// (c) The longest run of months that grew, with Aggregate carrying (current run, longest run)
var runs = changes.Aggregate((Current: 0, Longest: 0), (r, c) =>
    c > 0 ? (r.Current + 1, Math.Max(r.Longest, r.Current + 1)) : (0, r.Longest));
Console.WriteLine($"longest growth: {runs.Longest} months in a row");

// (d) Quarters with Chunk, and the best quarter with Index and MaxBy
var quarters = sales.Chunk(3).Select(q => q.Sum()).ToArray();
var bestQuarter = quarters.Index().MaxBy(q => q.Item);
Console.WriteLine($"quarters: {string.Join(", ", quarters)}; best: Q{bestQuarter.Index + 1}");

// (e) Running totals with Aggregate: the seed is a list, and each step appends to it
List<decimal> running = sales.Aggregate(new List<decimal>(), (list, s) =>
{
    list.Add((list.Count == 0 ? 0 : list[^1]) + s);
    return list;
});
Console.WriteLine($"running: {string.Join(" ", running)}");
Console.WriteLine($"last running total equals the total: {running[^1] == total}");
