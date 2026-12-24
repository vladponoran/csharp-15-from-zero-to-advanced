// Listing 31.12: OrderBy is stable and computes each key once; List<T>.Sort is neither
// Twenty loans, numbered in the order in which they were made, for four readers
string[] readers = ["Ion", "Ana", "Maria", "Dan"];
List<(int Number, string Reader)> loans = [];
for (int i = 1; i <= 20; i++)
{
    loans.Add((i, readers[i * 7 % 4]));
}

// List<T>.Sort uses an unstable algorithm: equal keys may lose their original order
List<(int Number, string Reader)> sorted = [.. loans];
sorted.Sort((x, y) => string.CompareOrdinal(x.Reader, y.Reader));
Console.WriteLine("List.Sort: " + Numbers(sorted, "Ana"));

// OrderBy is stable: loans of the same reader stay in the order of the source
Console.WriteLine("OrderBy:   " + Numbers(loans.OrderBy(l => l.Reader, StringComparer.Ordinal), "Ana"));

// How many times is the key computed? Once per item for OrderBy, twice per comparison for Sort.
int keyCalls = 0;
string Key((int Number, string Reader) loan)
{
    keyCalls++;
    return loan.Reader;
}

List<(int Number, string Reader)> copy = [.. loans];
copy.Sort((x, y) => string.CompareOrdinal(Key(x), Key(y)));
Console.WriteLine($"Sort with a key in the comparison: {keyCalls} key computations for {loans.Count} items");

keyCalls = 0;
var ordered = loans.OrderBy(Key, StringComparer.Ordinal);
Console.WriteLine($"OrderBy before the query runs:     {keyCalls} key computations");
foreach (var loan in ordered) { }
Console.WriteLine($"OrderBy after one enumeration:     {keyCalls} key computations");
foreach (var loan in ordered) { }
Console.WriteLine($"OrderBy after two enumerations:    {keyCalls} key computations");

static string Numbers(IEnumerable<(int Number, string Reader)> loans, string reader) =>
    $"{reader}'s loans in the result: " + string.Join(" ", loans.Where(l => l.Reader == reader).Select(l => l.Number));
