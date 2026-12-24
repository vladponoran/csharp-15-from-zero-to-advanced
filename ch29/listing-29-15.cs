// Listing 29.15: comparers from lambdas, and functions given to immutable and frozen collections
using System.Collections.Frozen;
using System.Collections.Immutable;

Book[] books =
[
    new("978-0441013593", "Dune", 1965),
    new("978-0141439587", "Emma", 1815),
    new("978-0140449136", "Persuasion", 1817),
    new("978-0061054884", "The Dispossessed", 1974),
];

// A comparer without a class: Comparer<T>.Create wraps a Comparison<T>.
IComparer<Book> byYear = Comparer<Book>.Create((a, b) => a.Year.CompareTo(b.Year));
var shelf = new SortedSet<Book>(byYear);                  // any API that wants an IComparer<T>
foreach (Book book in books)
{
    shelf.Add(book);
}
Console.WriteLine($"SortedSet by year: {string.Join(", ", shelf)}");
Console.WriteLine($"Comparer.Create returns a {byYear.GetType().Name}");

// An equality comparer needs two functions: equality, and a hash code that agrees with it.
IEqualityComparer<string> byLetters = EqualityComparer<string>.Create(
    (a, b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase),
    s => s is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(s));
HashSet<string> authors = new(byLetters) { "Austen", "AUSTEN", "Herbert" };
Console.WriteLine($"authors: {authors.Count}");

// Key and value selectors build dictionaries from a sequence.
FrozenDictionary<string, Book> byIsbn = books.ToFrozenDictionary(b => b.Isbn);
ImmutableDictionary<string, int> yearByTitle = books.ToImmutableDictionary(b => b.Title, b => b.Year);
Console.WriteLine($"byIsbn[\"978-0141439587\"]: {byIsbn["978-0141439587"]}, yearByTitle[\"Dune\"]: {yearByTitle["Dune"]}");

ImmutableList<Book> list = [.. books];
ImmutableList<Book> modern = list.RemoveAll(b => b.Year < 1900);   // a new list; the old one is unchanged
Book? first19th = list.Find(b => b.Year < 1900);
Console.WriteLine($"RemoveAll: {modern.Count} of {list.Count} kept, Find: {first19th}");

try
{
    var duplicates = books.ToFrozenDictionary(b => b.Year / 100);   // two books share a century
}
catch (ArgumentException e)
{
    Console.WriteLine($"ToFrozenDictionary: {e.Message}");
}

record Book(string Isbn, string Title, int Year)
{
    public override string ToString() => $"{Title} ({Year})";
}
