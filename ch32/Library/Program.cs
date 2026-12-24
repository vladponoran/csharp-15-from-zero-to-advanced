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
    new("978-0441478125", "The Left Hand of Darkness", "le Guin", 1969, 304),
    new("978-0198611868", "Oxford Dictionary", "Oxford", 1989, 1820),
    new("978-0441172696", "Dune Messiah", "Herbert", 1969, 256),
    new("978-0141439662", "Sense and Sensibility", "Austen", 1811, 409),
];
foreach (Book book in arrivals)
{
    books.Add(book);
}

// 1. Single values: an overview of the catalog, and a few yes-or-no questions.
if (Reports.Overview(books) is CatalogOverview o)
{
    Console.WriteLine($"{o.Books} books, {o.Pages} pages, {o.AveragePages:0.0} on average; oldest: {o.Oldest}; longest: {o.Longest}");
}
Console.WriteLine($"any book over 1000 pages: {books.Any(b => b.Pages > 1000)}; all after 1800: {books.All(b => b.Year > 1800)}");
Console.WriteLine($"title 'emma': {books.WithTitle("emma")?.ToString() ?? "none"}; title 'Kim': {books.WithTitle("Kim")?.ToString() ?? "none"}");

// 2. Groups: shelves by author, and books by decade.
foreach (AuthorShelf shelf in Reports.AuthorShelves(books))
{
    Console.WriteLine($"{shelf.Author,-8} {Count(shelf.Books, "book"),-8} {shelf.Pages,4} pages: {shelf.Titles}");
}
Console.WriteLine($"by decade: {string.Join(", ", Reports.Decades(books).Select(d => $"{d.Decade}s {d.Books}"))}");

// 3. The shelf list in pages of four lines: Chunk replaces InPages.
foreach ((int index, string[] page) in Reports.ShelfList(books).Chunk(4).Index())
{
    Console.WriteLine($"-- page {index + 1} --");
    foreach (string line in page)
    {
        Console.WriteLine(line);
    }
}

// 4. The desk: loans, late returns and the fines they produce.
Func<int, Money> policy = Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m);
var desk = new LendingDesk(books, ["978-0198611868"], policy);
var ledger = new FineLedger(5m);
ledger.Attach(desk);
var members = new MemberList { new(7, "Ana"), new(8, "Ion"), new(9, "Maria"), new(10, "Dan") };
Member ana = members[0], ion = members[1], maria = members[2], dan = members[3];
var today = new DateOnly(2027, 1, 4);
desk.Lend("978-0441013593", ana, today);                 // Dune
desk.Lend("978-0140449136", ion, today);                 // Persuasion
desk.Lend("978-0141439587", ion, today);                 // Emma
desk.Lend("978-0441172696", maria, today);               // Dune Messiah
desk.Lend("978-0441013593", dan, today.AddDays(2));      // Dune is out: Dan waits
desk.Lend("978-0140449136", maria, today.AddDays(3));    // and Maria waits for Persuasion
desk.Return("978-0140449136", today.AddDays(31));        // Ion: 10 days late; Maria gets it
desk.Return("978-0441172696", today.AddDays(45));        // Maria: 24 days late
desk.Lend("978-0141439518", ana, today.AddDays(45));     // Pride and Prejudice
Console.WriteLine(desk.Lend("978-0141439662", maria, today.AddDays(46)));

// 5. Joins: every member with their loans; the debts with the names of the members who owe them.
foreach (MemberCard card in Reports.MemberCards(members, desk))
{
    Console.WriteLine($"{card.Member.Name,-6} {(card.Loans == 0 ? "no loans" : $"{Count(card.Loans, "loan")}: {card.Titles}")}");
}
var debts = ledger.Debts().Join(members, d => d.MemberId, m => m.Id, (d, m) => (m.Name, d.Owed));
Console.WriteLine($"fines: {string.Join(", ", debts.Select(d => $"{d.Name} {d.Owed}"))}; total {ledger.Total}; largest: {debts.MaxBy(d => d.Owed.Amount).Name}");
Console.WriteLine($"waiting: {string.Join(", ", desk.WaitingLines().CountBy(w => w.Title).Select(p => $"{p.Key} {p.Value}"))}");

// 6. A stocktake: what the scanner saw on the shelves, fully joined with the catalog.
string[] scanned = ["978-0141439662", "978-0061054884", "978-0441478125", "978-0198611868", "978-0000000001", "978-0061054884"];
foreach (StockLine line in Reports.Stocktake(books, scanned, desk).Where(l => l.Status != "on the shelf"))
{
    Console.WriteLine($"stocktake: {line.Isbn} {line.Title}: {line.Status}");
}

static string Count(int n, string noun) => n == 1 ? $"1 {noun}" : $"{n} {noun}s";
