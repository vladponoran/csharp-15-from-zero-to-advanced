// Listing 32.11: GroupBy is deferred and buffering; ToLookup is immediate; CountBy and AggregateBy
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
List<Loan> loans =
[
    new("Ana", "Dune", 0.00m),
    new("Ion", "Emma", 1.50m),
    new("Ana", "Persuasion", 0.75m),
    new("Maria", "Kim", 0.00m),
    new("Ion", "Ulysses", 2.25m),
];

// GroupBy reads nothing when it is called, and everything before the first group
int reads = 0;
IEnumerable<Loan> Counted()
{
    foreach (Loan loan in loans)
    {
        reads++;
        yield return loan;
    }
}
var groups = Counted().GroupBy(l => l.Reader);
Console.WriteLine($"after GroupBy: read {reads}");
using (var e = groups.GetEnumerator())
{
    e.MoveNext();
    Console.WriteLine($"after the first group ({e.Current.Key}): read {reads}");
}

// A deferred GroupBy sees later changes; a lookup is a snapshot taken when ToLookup is called
var live = loans.GroupBy(l => l.Reader);
ILookup<string, Loan> lookup = loans.ToLookup(l => l.Reader);
loans.Add(new("Dan", "Beloved", 0.00m));
Console.WriteLine($"groups now: {live.Count()}, lookup: {lookup.Count}");

// A lookup is indexed by key; a missing key gives an empty sequence, not an exception
Console.WriteLine($"Ion's loans: {string.Join(", ", lookup["Ion"].Select(l => l.Title))}");
Console.WriteLine($"Dan in lookup: {lookup.Contains("Dan")}, Dan's loans: {lookup["Dan"].Count()}");
Dictionary<string, List<Loan>> dictionary = loans.GroupBy(l => l.Reader).ToDictionary(g => g.Key, g => g.ToList());
try
{
    Console.WriteLine(dictionary["Elena"].Count);
}
catch (KeyNotFoundException e)
{
    Console.WriteLine($"dictionary[Elena]: {e.GetType().Name}");
}

// CountBy and AggregateBy: one value per key, without building the groups
IEnumerable<KeyValuePair<string, int>> counts = loans.CountBy(l => l.Reader);
Console.WriteLine($"counts: {string.Join(" ", counts.Select(p => $"{p.Key}={p.Value}"))}");
var owed = loans.AggregateBy(l => l.Reader, 0m, (total, l) => total + l.Fine);
Console.WriteLine($"owed: {string.Join(", ", owed.Where(p => p.Value > 0).Select(p => $"{p.Key} {p.Value:0.00}"))}");

// IGrouping<out TKey, out TElement> is covariant: groups of strings are groups of objects
IEnumerable<IGrouping<object, object>> general = loans.GroupBy(l => l.Reader, l => l.Title);
Console.WriteLine($"as groups of objects: {general.First().Key}, {general.First().First()}");

record Loan(string Reader, string Title, decimal Fine);
