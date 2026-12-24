// Exercise 33.5: finding and removing the hidden costs of a report
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int reads = 0;
IEnumerable<(string Member, string Title, int DaysLate)> Returns()
{
    string[] members = ["Ana", "Ion", "Maria", "Dan", "Elena"];
    for (int i = 0; i < 200; i++)
    {
        reads++;
        yield return (members[i % 5], $"Book {i}", i % 9 - 3);
    }
}

// The original report: correct, but it reads its source again and again
reads = 0;
string slow = SlowReport(Returns());
Console.WriteLine($"slow: {slow}");
Console.WriteLine($"slow: {reads:N0} reads");

// The rewritten report: one pass to materialize, one lookup for the groups
reads = 0;
string fast = FastReport(Returns());
Console.WriteLine($"fast: {fast}");
Console.WriteLine($"fast: {reads:N0} reads; same text: {slow == fast}");

static string SlowReport(IEnumerable<(string Member, string Title, int DaysLate)> returns)
{
    var late = returns.Where(r => r.DaysLate > 0);
    if (!late.Any())                                               // 1 enumeration (partial)
    {
        return "nothing late";
    }
    int worst = 0;
    for (int i = 0; i < late.Count(); i++)                         // Count() on every iteration...
    {
        worst = Math.Max(worst, late.ElementAt(i).DaysLate);       // ...and ElementAt walks from the start
    }
    var byMember = late.GroupBy(r => r.Member);
    string most = byMember.MaxBy(g => g.Count())!.Key;             // GroupBy runs here...
    int members = byMember.Count();                                // ...and again here
    return $"{late.Count()} late, worst {worst} days, {members} members, most often {most}";
}

static string FastReport(IEnumerable<(string Member, string Title, int DaysLate)> returns)
{
    List<(string Member, string Title, int DaysLate)> late = [.. returns.Where(r => r.DaysLate > 0)];
    if (late.Count == 0)
    {
        return "nothing late";
    }
    int worst = late.Max(r => r.DaysLate);
    ILookup<string, (string Member, string Title, int DaysLate)> byMember = late.ToLookup(r => r.Member);
    string most = byMember.MaxBy(g => g.Count())!.Key;
    return $"{late.Count} late, worst {worst} days, {byMember.Count} members, most often {most}";
}
