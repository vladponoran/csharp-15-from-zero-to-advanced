// Listing 26.5: sorting, reversing and binary search
List<int> years = [1965, 1815, 1974, 1854, 1922];
years.Sort();                                        // the natural order of int
Console.WriteLine($"sorted:      {string.Join(", ", years)}");

int index = years.BinarySearch(1922);
Console.WriteLine($"1922 found:  {index}");

int missing = years.BinarySearch(1900);              // not present: a negative number
Console.WriteLine($"1900 search: {missing}, insert at {~missing}");
years.Insert(~missing, 1900);                        // the list stays sorted
Console.WriteLine($"inserted:    {string.Join(", ", years)}");

years.Reverse();
Console.WriteLine($"reversed:    {string.Join(", ", years)}");

List<Book> books =
[
    new("Walden", 1854), new("Dune", 1965), new("Emma", 1815), new("Ulysses", 1922), new("Beloved", 1987),
];
books.Sort(new ByYear());                            // an IComparer<Book> chooses the order
Console.WriteLine($"by year:     {string.Join(", ", books)}");
books.Sort(1, 3, new ByTitle());                     // only elements 1 to 3
Console.WriteLine($"partly:      {string.Join(", ", books)}");

try
{
    books.Sort();                                    // Book has no natural order
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    Console.WriteLine($"  inner {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
}

record Book(string Title, int Year)
{
    public override string ToString() => $"{Title} {Year}";
}

sealed class ByYear : IComparer<Book>
{
    public int Compare(Book? x, Book? y) => (x?.Year ?? 0).CompareTo(y?.Year ?? 0);
}

sealed class ByTitle : IComparer<Book>
{
    public int Compare(Book? x, Book? y) => string.CompareOrdinal(x?.Title, y?.Title);
}
