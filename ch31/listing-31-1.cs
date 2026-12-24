// Listing 31.1: one question answered twice, with loops and with a LINQ query
Book[] books =
[
    new("Dune", "Herbert", 1965, 412),
    new("Emma", "Austen", 1815, 474),
    new("The Dispossessed", "Le Guin", 1974, 387),
    new("Persuasion", "Austen", 1817, 249),
    new("Neuromancer", "Gibson", 1984, 271),
    new("The Left Hand of Darkness", "Le Guin", 1969, 304),
    new("Hyperion", "Simmons", 1989, 482),
];

// The question: books of the 20th century with fewer than 450 pages, newest first,
// shown as "YEAR  TITLE (AUTHOR)".

// 1. With loops: we say how to find the answer, step by step.
List<Book> selected = [];
foreach (Book book in books)
{
    if (book.Year >= 1901 && book.Year <= 2000 && book.Pages < 450)
    {
        selected.Add(book);
    }
}
selected.Sort((x, y) => y.Year.CompareTo(x.Year));
List<string> lines = [];
foreach (Book book in selected)
{
    lines.Add($"{book.Year}  {book.Title} ({book.Author})");
}
Console.WriteLine("with loops:");
foreach (string line in lines)
{
    Console.WriteLine("  " + line);
}

// 2. With LINQ: we say what the answer is.
IEnumerable<string> query = books
    .Where(b => b.Year >= 1901 && b.Year <= 2000 && b.Pages < 450)
    .OrderByDescending(b => b.Year)
    .Select(b => $"{b.Year}  {b.Title} ({b.Author})");
Console.WriteLine("with LINQ:");
foreach (string line in query)
{
    Console.WriteLine("  " + line);
}

record Book(string Title, string Author, int Year, int Pages);
