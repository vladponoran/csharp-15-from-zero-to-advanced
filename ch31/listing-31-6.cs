// Listing 31.6: the same query in query syntax, in method syntax, and as the compiler translates it
Book[] books =
[
    new("Dune", "Herbert", 1965, 412),
    new("Emma", "Austen", 1815, 474),
    new("The Dispossessed", "Le Guin", 1974, 387),
    new("Persuasion", "Austen", 1817, 249),
    new("The Left Hand of Darkness", "Le Guin", 1969, 304),
];

// Query syntax: clauses that read almost like a sentence
IEnumerable<string> q1 =
    from b in books
    where b.Pages < 450
    orderby b.Author, b.Year descending
    select $"{b.Author}: {b.Title}";

// Method syntax: the same query as a chain of calls
IEnumerable<string> q2 = books
    .Where(b => b.Pages < 450)
    .OrderBy(b => b.Author)
    .ThenByDescending(b => b.Year)
    .Select(b => $"{b.Author}: {b.Title}");

// What the compiler does with q1: exactly the calls of q2, written as static calls
IEnumerable<string> q3 =
    Enumerable.Select(
        Enumerable.ThenByDescending(
            Enumerable.OrderBy(
                Enumerable.Where(books, b => b.Pages < 450),
                b => b.Author),
            b => b.Year),
        b => $"{b.Author}: {b.Title}");

Console.WriteLine(string.Join(" | ", q1));
Console.WriteLine(string.Join(" | ", q2));
Console.WriteLine(string.Join(" | ", q3));

// A query that selects the range variable itself
IEnumerable<Book> all = from b in books select b;              // becomes books.Select(b => b)
IEnumerable<Book> some = from b in books where b.Year > 1900 select b;   // becomes books.Where(...), no Select
Console.WriteLine($"all is books: {ReferenceEquals(all, books)}, type of some: {some.GetType().Name}");

// Mixing the two: a query in parentheses, followed by a method that has no clause
string firstThree = string.Join(", ", (from b in books orderby b.Title select b.Title).Take(3));
Console.WriteLine($"first three titles: {firstThree}");

record Book(string Title, string Author, int Year, int Pages);
