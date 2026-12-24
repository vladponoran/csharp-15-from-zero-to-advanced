using System.Globalization;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var books = new KeyedStore<string, Book>();
Book[] arrivals =
[
    new("978-0441013593", "Dune", "Herbert", 1965, 412),
    new("978-0141439587", "Emma", "Austen", 1815, 474),
    new("978-0061054884", "The Dispossessed", "Le Guin", 1974, 387),
    new("978-0140449136", "Persuasion", "Austen", 1817, 249),
    new("978-0141439518", "Pride and Prejudice", "Austen", 1813, 480),
    new("978-0441478125", "The Left Hand of Darkness", "Le Guin", 1969, 304),
    new("978-0198611868", "Oxford Dictionary", "Oxford", 1989, 1820),
];
foreach (Book book in arrivals)
{
    books.Add(book);
}

// 1. The searches of section 30.5, with LINQ's Where and Select instead of Matching and Map.
Func<Book, bool> classic = b => b.Year < 1900;
Func<Book, bool> isShort = b => b.Pages < 400;
Console.WriteLine($"short classics:  {string.Join(", ", books.Where(classic.And(isShort)).Titles())}");
var modern =
    from b in books
    where !classic(b) && b.Author != "Oxford"
    orderby b.Year descending
    select $"{b.Title} ({b.Year})";
Console.WriteLine($"modern, newest first: {string.Join(", ", modern)}");

// 2. The shelf list: author, then year, then title.
Console.WriteLine("shelf list:");
foreach (string line in Reports.ShelfList(books))
{
    Console.WriteLine(line);
}

// 3. A live query and a snapshot: the query sees the book that arrives later, the list does not.
IEnumerable<string> austen = books.ByAuthor("Austen").OrderBy(b => b.Year).Titles();
List<string> austenToday = austen.ToList();
books.Add(new("978-0141439662", "Sense and Sensibility", "Austen", 1811, 409));
Console.WriteLine($"Austen, live:     {string.Join(", ", austen)}");
Console.WriteLine($"Austen, snapshot: {string.Join(", ", austenToday)}");

// 4. A projection into an anonymous type, used only here.
var longest = books
    .Where(b => b.Author != "Oxford")
    .Select(b => new { b.Title, Hours = b.Pages / 30 })
    .OrderByDescending(x => x.Hours)
    .ThenBy(x => x.Title)
    .Take(3);
Console.WriteLine($"longest reads: {string.Join("; ", longest)}");

// 5. The desk, and two reports built from its loans and waiting lines.
Func<int, Money> policy = Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m);
var desk = new LendingDesk(books, ["978-0198611868"], policy);
Member ana = new(7, "Ana"), ion = new(8, "Ion"), maria = new(9, "Maria"), dan = new(10, "Dan");
var today = new DateOnly(2027, 1, 4);
desk.Lend("978-0441013593", ana, today);
desk.Lend("978-0140449136", ion, today.AddDays(5));
desk.Lend("978-0141439587", maria, today.AddDays(9));
desk.Lend("978-0441013593", dan, today.AddDays(10));            // Dune is out: Dan waits
desk.Lend("978-0441013593", maria, today.AddDays(11));          // and so does Maria
DateOnly check = today.AddDays(24);
Console.WriteLine($"due within 7 days of {check:yyyy-MM-dd}:");
foreach (LoanLine line in Reports.DueWithin(desk, check, 7))
{
    Console.WriteLine($"  {line}");
}
Console.WriteLine($"waiting: {string.Join(", ", desk.WaitingLines().Select(w => $"{w.Member.Name} #{w.Position} for {w.Title}"))}");
Console.WriteLine($"loans of Austen books: {string.Join(", ", desk.LoansWhere(l => l.Book.Author == "Austen").Select(l => l.Book.Title).Order())}");

// 6. The fine policy as a table, computed by a query over a few delays.
Console.WriteLine($"fines: {string.Join(", ", Reports.FineTable(policy, [2, 5, 20, 60]).Select(r => $"{r.Days} days {r.Fine}"))}");
