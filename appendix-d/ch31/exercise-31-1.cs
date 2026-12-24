// Exercise 31.1: loops rewritten as queries, in both syntaxes
Result[] results =
[
    new("Ana", 'B', 9), new("Ion", 'A', 4), new("Maria", 'B', 7), new("Dan", 'B', 4),
    new("Elena", 'A', 10), new("Radu", 'B', 9), new("Ioana", 'A', 6),
];

// (a) The loop version: students of group B who passed, best grade first, then by name
List<Result> passedB = [];
foreach (Result r in results)
{
    if (r.Group == 'B' && r.Grade >= 5)
    {
        passedB.Add(r);
    }
}
passedB.Sort((x, y) => x.Grade != y.Grade ? y.Grade.CompareTo(x.Grade) : string.CompareOrdinal(x.Name, y.Name));
List<string> loopA = [];
foreach (Result r in passedB)
{
    loopA.Add($"{r.Name} {r.Grade}");
}

IEnumerable<string> methodA = results
    .Where(r => r.Group == 'B' && r.Grade >= 5)
    .OrderByDescending(r => r.Grade)
    .ThenBy(r => r.Name, StringComparer.Ordinal)
    .Select(r => $"{r.Name} {r.Grade}");
IEnumerable<string> queryA =
    from r in results
    where r.Group == 'B' && r.Grade >= 5
    orderby r.Grade descending, r.Name
    select $"{r.Name} {r.Grade}";
Console.WriteLine($"(a) loop:   {string.Join(", ", loopA)}");
Console.WriteLine($"    method: {string.Join(", ", methodA)}");
Console.WriteLine($"    query:  {string.Join(", ", queryA)}");

// (b) Every result, numbered in the order of the source, as "1. ANA (B): 9"
List<string> loopB = [];
for (int i = 0; i < results.Length; i++)
{
    loopB.Add($"{i + 1}. {results[i].Name.ToUpperInvariant()} ({results[i].Group}): {results[i].Grade}");
}
IEnumerable<string> methodB = results.Select((r, i) => $"{i + 1}. {r.Name.ToUpperInvariant()} ({r.Group}): {r.Grade}");
// Query syntax has no clause for the index: the indexed Select is called inside the query
IEnumerable<string> queryB =
    from x in results.Select((r, i) => (Result: r, Number: i + 1))
    select $"{x.Number}. {x.Result.Name.ToUpperInvariant()} ({x.Result.Group}): {x.Result.Grade}";
Console.WriteLine($"(b) same in all three: {string.Join("|", loopB) == string.Join("|", methodB) && string.Join("|", methodB) == string.Join("|", queryB)}");
Console.WriteLine($"    {string.Join("; ", queryB)}");

// (c) The names of the students who failed, with the grade they need to pass
IEnumerable<string> methodC = results.Where(r => r.Grade < 5).Select(r => $"{r.Name} needs {5 - r.Grade} more");
IEnumerable<string> queryC =
    from r in results
    let missing = 5 - r.Grade
    where missing > 0
    select $"{r.Name} needs {missing} more";
Console.WriteLine($"(c) method: {string.Join(", ", methodC)}");
Console.WriteLine($"    query:  {string.Join(", ", queryC)}");

record Result(string Name, char Group, int Grade);
