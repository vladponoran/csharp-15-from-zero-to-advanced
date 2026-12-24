// Listing 26.24: SortedSet, ranges and the comparer as the judge of equality
SortedSet<int> years = [1965, 1815, 1922, 1854, 1987, 1922];
Console.WriteLine($"sorted, unique: {string.Join(", ", years)}");
Console.WriteLine($"Min {years.Min}, Max {years.Max}");

SortedSet<int> century = years.GetViewBetween(1800, 1899);         // a live view, not a copy
Console.WriteLine($"1800-1899:      {string.Join(", ", century)}");
years.Add(1871);
Console.WriteLine($"after Add 1871: {string.Join(", ", century)} (the view sees it)");
century.Add(1813);                                                  // adds to the original set too
Console.WriteLine($"original:       {string.Join(", ", years)}");

try
{
    century.Add(1999);                                              // outside the view's range
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

Console.Write("Reverse():      ");
foreach (int year in years.Reverse())
{
    Console.Write($"{year} ");
}
Console.WriteLine();

var byLength = new SortedSet<string>(new ByLength()) { "Dune", "Emma", "Walden", "Ulysses" };
Console.WriteLine($"by length:      {string.Join(", ", byLength)}   <- Emma is gone");
Console.WriteLine($"Contains Saga:  {byLength.Contains("Saga")}");

var ignoreCase = new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { "Dune", "dune", "Emma" };
Console.WriteLine($"ignoring case:  {string.Join(", ", ignoreCase)}");

sealed class ByLength : IComparer<string>
{
    public int Compare(string? x, string? y) => (x?.Length ?? 0).CompareTo(y?.Length ?? 0);
}
