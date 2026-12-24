Author herbert = new Author("Frank Herbert", 1920);
Author austen = new Author("Jane Austen", 1775);
Author sagan = new Author("Carl Sagan", 1934);

LibraryCatalog catalog = new LibraryCatalog();
Book dune = new Book(Isbn.Parse("978-0-441-17271-9"), "Dune", herbert, 1965, Genre.Fiction);
catalog.Add(dune, 2);
catalog.Add(new Book(Isbn.Parse("9780141439587"), "Emma", austen, 1815, Genre.Fiction), 1);
catalog.Add(new Book(Isbn.Parse("978 0 345 53943 4"), "  Cosmos ", sagan, 1980, Genre.Science), 3);
catalog.Add(new Book(Isbn.Parse("978-0-679-78326-8"), "Pride and Prejudice", new Author("Jane Austen", 1775), 1813, Genre.Fiction), 1);

// the same book again, built separately and with a differently written ISBN
Book again = new Book(Isbn.Parse("9780441172719"), "Dune", new Author("Frank Herbert", 1920), 1965, Genre.Fiction);
Console.WriteLine($"same book: {again == dune}, added as new: {catalog.Add(again, 1)}");

try
{
    catalog.Add(dune with { Title = "Dune Messiah", Year = 1969 }, 1);
}
catch (ArgumentException e)
{
    Console.WriteLine($"refused: {e.Message}");
}

string[] wrong = ["978-0-441-17271-8", "978-0-441-1727", "978-0-441-1727X-9"];
foreach (string text in wrong)
{
    try
    {
        Isbn.Parse(text);
    }
    catch (FormatException e)
    {
        Console.WriteLine($"refused: {e.Message}");
    }
}

Isbn emma = Isbn.Parse("978-0-14-143958-7");
for (int i = 0; i < 2; i++)
{
    var (done, message) = catalog.Lend(emma);
    Console.WriteLine($"{(done ? "ok  " : "fail")} {message}");
}
Console.WriteLine($"{(catalog.Lend(dune.Isbn).Done ? "ok  " : "fail")} Dune");
catalog.Return(emma);
Console.WriteLine($"Emma after the return: {catalog.Find(emma).Stock}");

Book cosmos = catalog.Find(Isbn.Parse("9780345539434")).Book;
Book old = catalog.Correct(cosmos.Isbn, cosmos with { Year = 1981 });
Console.WriteLine($"corrected: {old} -> {catalog.Find(cosmos.Isbn).Book}");

Console.WriteLine();
Console.WriteLine("ISBN           free/all  book");
Isbn[] shelf = [dune.Isbn, emma, cosmos.Isbn, Isbn.Parse("9780679783268")];
foreach (Isbn isbn in shelf)
{
    var (book, stock) = catalog.Find(isbn);
    Console.WriteLine($"{book.Isbn}  {stock.Available,4}/{stock.Total,-3}  {book}");
}
var (titles, copies, onLoan) = catalog.Totals();
Console.WriteLine($"{titles} titles, {copies} copies, {onLoan} on loan");
var (oldest, newest) = catalog.Extremes();
Console.WriteLine($"oldest: {oldest.Title}, newest: {newest.Title}");
foreach (var (genre, count) in catalog.CountByGenre())
{
    Console.WriteLine($"{genre,-8} {count}");
}
