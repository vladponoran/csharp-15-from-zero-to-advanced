// Listing 32.10: group ... by and group ... into in query syntax, composite keys and nested groups
Book[] books =
[
    new("Dune", "Herbert", 1965, 412),
    new("Emma", "Austen", 1815, 474),
    new("The Dispossessed", "Le Guin", 1974, 387),
    new("Persuasion", "Austen", 1817, 249),
    new("Children of Dune", "Herbert", 1976, 444),
    new("The Left Hand of Darkness", "Le Guin", 1969, 304),
    new("Dune Messiah", "Herbert", 1969, 256),
];

// group ... by ends a query, like select: it is translated into GroupBy(b => b.Author, b => b.Title)
IEnumerable<IGrouping<string, string>> titlesByAuthor =
    from b in books
    group b.Title by b.Author;
Console.WriteLine(string.Join(" | ", titlesByAuthor.Select(g => $"{g.Key}: {string.Join(", ", g)}")));

// group ... by ... into continues the query with the groups
var prolific =
    from b in books
    group b by b.Author into g
    where g.Count() > 2
    orderby g.Key
    select new { Author = g.Key, Books = g.Count(), Pages = g.Sum(b => b.Pages) };
Console.WriteLine($"more than two books: {string.Join(", ", prolific)}");

// A composite key: an anonymous object, which compares by value
var byAuthorAndDecade =
    from b in books
    group b.Title by new { b.Author, Decade = b.Year / 10 * 10 } into g
    orderby g.Key.Author, g.Key.Decade
    select $"{g.Key.Author}, {g.Key.Decade}s: {string.Join(", ", g)}";
Console.WriteLine(string.Join("\n", byAuthorAndDecade));

// Nested groups: the centuries, and in each century the authors
var nested =
    from b in books
    group b by b.Year / 100 + 1 into century
    orderby century.Key
    select new
    {
        Century = century.Key,
        Authors = from b in century
                  group b by b.Author into author
                  select $"{author.Key} ({author.Count()})",
    };
foreach (var c in nested)
{
    Console.WriteLine($"century {c.Century}: {string.Join(", ", c.Authors)}");
}

record Book(string Title, string Author, int Year, int Pages);
