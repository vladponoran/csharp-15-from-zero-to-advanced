// Listing A.1: an SQL query, written in C#
List<Book> books =
[
    new("The Left Hand of Darkness", "Le Guin", 1969),
    new("The Dispossessed", "Le Guin", 1974),
    new("A Wizard of Earthsea", "Le Guin", 1968),
    new("Foundation", "Asimov", 1951),
    new("The Gods Themselves", "Asimov", 1972),
    new("Dune", "Herbert", 1965),
    new("Brave New World", "Huxley", 1932)
];

var authors =
    from book in books
    where book.Year >= 1950
    group book by book.Author into g
    where g.Count() > 1
    orderby g.Count() descending
    select new { Author = g.Key, Titles = g.Count() };

foreach (var a in authors)
{
    Console.WriteLine($"{a.Author,-10} {a.Titles}");
}

record Book(string Title, string Author, int Year);
