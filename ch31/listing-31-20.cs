// Listing 31.20: projections into anonymous types, tuples and records, and how far each can travel
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Book[] books =
[
    new("Dune", "Herbert", 1965, 412),
    new("Emma", "Austen", 1815, 474),
    new("Persuasion", "Austen", 1817, 249),
    new("Hyperion", "Simmons", 1989, 482),
];

// An anonymous type: names and types inferred, usable only through var in this method
var cards = books
    .Select(b => new { b.Title, Age = 2027 - b.Year, PagesPerYear = (double)b.Pages / (2027 - b.Year) })
    .OrderByDescending(x => x.PagesPerYear);
foreach (var card in cards)
{
    Console.WriteLine($"{card.Title,-11} {card.Age,4} years  {card.PagesPerYear,6:0.00} pages per year");
}

// let creates an anonymous type behind the scenes, carrying b and words to the next clauses
var wordy =
    from b in books
    let words = b.Pages * 300
    where words > 100_000
    select new { b.Title, Words = words };
Console.WriteLine($"wordy: {string.Join(", ", wordy)}");

// A generic method accepts anonymous types: T is inferred, and it has no name to write
PrintAll(cards.Take(2));
var table = new[] { new { Code = "D", Count = 3 }, new { Code = "E", Count = 1 } };   // an array of one anonymous type
PrintAll(table);

// To leave the method, a projection needs a type with a name, or a tuple
Console.WriteLine($"tuples:  {string.Join(", ", Oldest(books, 2))}");
Console.WriteLine($"records: {string.Join(", ", Summaries(books))}");

static void PrintAll<T>(IEnumerable<T> items)
{
    Console.WriteLine($"{typeof(T).Name}: {string.Join(" ; ", items)}");
}

static IEnumerable<(string Title, int Year)> Oldest(IEnumerable<Book> books, int count) =>
    books.OrderBy(b => b.Year).Select(b => (b.Title, b.Year)).Take(count);

static IEnumerable<Summary> Summaries(IEnumerable<Book> books) =>
    books.Where(b => b.Author == "Austen").Select(b => new Summary(b.Title, b.Pages / 30));

record Book(string Title, string Author, int Year, int Pages);
record Summary(string Title, int ReadingHours);
