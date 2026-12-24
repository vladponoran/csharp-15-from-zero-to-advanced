// Listing 31.15: a deferred query reads its source and its captured variables when it runs, every time it runs
List<string> titles = ["Dune", "Emma", "Hyperion"];
int maxLength = 4;
IEnumerable<string> shortTitles = titles.Where(t => t.Length <= maxLength);
List<string> snapshot = shortTitles.ToList();                      // runs the query now, once

titles.Add("Kim");                                                 // the source changes
maxLength = 8;                                                     // a captured variable changes
Console.WriteLine($"query:    {string.Join(", ", shortTitles)}");
Console.WriteLine($"snapshot: {string.Join(", ", snapshot)}");

// Every enumeration repeats all the work, including any side effects
int calls = 0;
IEnumerable<string> upper = titles.Select(t =>
{
    calls++;
    return t.ToUpperInvariant();
});
foreach (string t in upper) { }
foreach (string t in upper) { }
Console.WriteLine($"two enumerations of 4 titles: {calls} calls of the lambda");

// Queries built in a loop capture the loop's variable: each foreach iteration has its own
string[] prefixes = ["D", "E", "H"];
List<IEnumerable<string>> byPrefix = [];
foreach (string prefix in prefixes)
{
    byPrefix.Add(titles.Where(t => t.StartsWith(prefix)));
}
Console.WriteLine($"by prefix: {string.Join(" | ", byPrefix.Select(q => string.Join(",", q)))}");

// A variable declared outside a for loop is shared: every query sees its final value
List<IEnumerable<string>> byLength = [];
int length;
for (length = 3; length <= 4; length++)
{
    byLength.Add(titles.Where(t => t.Length == length));
}
Console.WriteLine($"by length: {string.Join(" | ", byLength.Select(q => "[" + string.Join(",", q) + "]"))}, length is now {length}");
