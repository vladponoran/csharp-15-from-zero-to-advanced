// Listing 31.11: OrderBy, ThenBy, the descending variants, Order, comparers and null keys
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Book[] books =
[
    new("Persuasion", "Austen", 1817, 249),
    new("Dune", "Herbert", 1965, 412),
    new("emma", "Austen", 1815, 474),
    new("Lavinia", "le Guin", 2008, 279),
    new("Sanditon", "Austen", 1817, 160),
    new("Malafrena", "Le Guin", 1979, 369),
];

Show("by year", books.OrderBy(b => b.Year));
Show("by pages, descending", books.OrderByDescending(b => b.Pages));
Show("by author, then year", books.OrderBy(b => b.Author).ThenBy(b => b.Year));

// The comparer decides what "equal keys" means: ordinal comparison separates "le Guin" from "Le Guin"
Show("ordinal author, then title descending", books.OrderBy(b => b.Author, StringComparer.Ordinal).ThenByDescending(b => b.Title));

// A second OrderBy does not refine the first: it starts a new sort, and the last one decides
Show("OrderBy, OrderBy (wrong)", books.OrderBy(b => b.Author).OrderBy(b => b.Year));

// OrderBy returns IOrderedEnumerable<T>; only that type has ThenBy
IOrderedEnumerable<Book> byAuthor = books.OrderBy(b => b.Author);
IEnumerable<Book> plain = byAuthor;
Console.WriteLine($"OrderBy returns {nameof(IOrderedEnumerable<Book>)}: {byAuthor is IOrderedEnumerable<Book>}, after Where: {plain.Where(b => true) is IOrderedEnumerable<Book>}");

// Order and OrderDescending sort by the items themselves
int[] years = [1965, 1815, 1974, 1813];
Console.WriteLine($"Order:           {string.Join(" ", years.Order())}");
Console.WriteLine($"OrderDescending: {string.Join(" ", years.OrderDescending())}");

// Null keys come first in ascending order (Comparer<T>.Default puts null before everything)
string?[] notes = ["late", null, "lost", "damaged", null];
Console.WriteLine($"with nulls:      {string.Join(" ", notes.Order().Select(n => n ?? "(null)"))}");

static void Show(string label, IEnumerable<Book> books) =>
    Console.WriteLine($"{label}:\n  {string.Join(", ", books.Select(b => $"{b.Title}/{b.Author}/{b.Year}"))}");

record Book(string Title, string Author, int Year, int Pages);
