using System.Globalization;
using System.Linq.Expressions;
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
];
foreach (Book book in arrivals)
{
    books.Add(book);
}

// 1. An asynchronous delivery: new books arrive one by one; the ones already in the catalog are skipped.
var supplier = new Supplier(
[
    new("978-0441478125", "The Left Hand of Darkness", "le Guin", 1969, 304),
    new("978-0141439587", "Emma", "Austen", 1815, 474),
    new("978-0198611868", "Oxford Dictionary", "Oxford", 1989, 1820),
    new("978-0441172696", "Dune Messiah", "Herbert", 1969, 256),
    new("978-0141439662", "Sense and Sensibility", "Austen", 1811, 409),
], millisecondsPerBook: 30);
await foreach (Book book in supplier.DeliverAsync().Where(b => !books.ByKey.ContainsKey(b.Isbn)))
{
    books.Add(book);
    Console.WriteLine($"delivered: {book}");
}
Console.WriteLine($"{books.Count} books; a second delivery would bring {await supplier.DeliverAsync().CountAsync(b => !books.ByKey.ContainsKey(b.Isbn))} new ones");

// 2. Search criteria as expression trees: combined, printed, compiled, used.
Expression<Func<Book, bool>> criteria = Filters.Everything.And(Filters.ByAuthor("le guin")).And(Filters.ShorterThan(350));
Console.WriteLine($"criteria: {criteria}");
Console.WriteLine($"found:    {string.Join(", ", books.Where(criteria.Compile()))}");
var austenSince1815 = Filters.ByAuthor("Austen").And(Filters.PublishedFrom(1815));
Console.WriteLine($"found:    {string.Join(", ", books.AsQueryable().Where(austenSince1815).Select(b => b.Title))}");

// 3. The overview reads the store directly: it is already a list, so Materialize copies nothing.
if (Reports.Overview(books) is CatalogOverview o)
{
    Console.WriteLine($"{o.Books} books, {o.Pages} pages, {o.AveragePages:0.0} on average; oldest: {o.Oldest}; longest: {o.Longest}");
}

// 4. The desk, and the fines with running totals.
Func<int, Money> policy = Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m);
var desk = new LendingDesk(books, ["978-0198611868"], policy);
var ledger = new FineLedger(5m);
ledger.Attach(desk);
var members = new MemberList { new(7, "Ana"), new(8, "Ion"), new(9, "Maria"), new(10, "Dan") };
Member ana = members[0], ion = members[1], maria = members[2], dan = members[3];
var today = new DateOnly(2027, 1, 4);
desk.Lend("978-0441013593", ana, today);                 // Dune
desk.Lend("978-0140449136", ion, today);                 // Persuasion
desk.Lend("978-0441172696", maria, today);               // Dune Messiah
desk.Lend("978-0141439587", ion, today.AddDays(1));      // Emma
desk.Return("978-0140449136", today.AddDays(31));        // Ion: 10 days late
desk.Return("978-0441172696", today.AddDays(45));        // Maria: 24 days late
desk.Return("978-0441013593", today.AddDays(26));        // Ana: 5 days late
desk.Return("978-0141439587", today.AddDays(50));        // Ion: 28 days late
foreach (var (member, fine, soFar) in Reports.RunningFines(ledger))
{
    Console.WriteLine($"fine: {member,-6} {fine}, total so far {soFar}");
}
Console.WriteLine($"owed now: {ledger.Total}; first time the fines passed EUR 5: {Reports.RunningFines(ledger).First(f => f.SoFar.Amount > 5m).Member}");

// 5. One loan list, used three times: materialized once instead of walking the desk three times.
desk.Lend("978-0141439518", ana, today.AddDays(51));     // Pride and Prejudice
desk.Lend("978-0061054884", ana, today.AddDays(51));     // The Dispossessed
desk.Lend("978-0441478125", dan, today.AddDays(52));     // The Left Hand of Darkness
Console.WriteLine(desk.Lend("978-0441172696", maria, today.AddDays(52)));
IReadOnlyList<Loan> loans = desk.Loans().Materialize();
Console.WriteLine($"{loans.Count} loans; readers: {string.Join(", ", loans.Select(l => l.Member.Name).Distinct())}; " +
                  $"next due: {loans.MinBy(l => l.Due)}");
