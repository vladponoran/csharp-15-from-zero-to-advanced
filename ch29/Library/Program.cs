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

// 1. Searches written by the caller, with lambdas, on the two general stages.
int maxPages = 400;
var shortNovels = books.Matching(b => b.Pages <= maxPages && b.Author != "Oxford").Map(b => $"{b.Title} [{b.Pages}]");
Console.WriteLine($"at most {maxPages} pages: {string.Join(", ", shortNovels)}");
Console.WriteLine($"Austen, 1814-1820: {string.Join(", ", books.ByAuthor("austen").PublishedBetween(1814, 1820).Titles())}");

// 2. Orders composed from keys, without a single comparer class.
Comparison<Book> byAuthorThenNewest = Ordering.By((Book b) => b.Author)
    .Then(Ordering.By((Book b) => b.Year).Descending());
Console.WriteLine("by author, newest first:");
foreach (Book book in books.SortedBy(byAuthorThenNewest).TakeFirst(4))
{
    Console.WriteLine($"  {book.Author,-8}{book}");
}
SortedSet<Book> shelf = [with(Ordering.ByYear), .. books];  // an IComparer<Publication> used for Book
Console.WriteLine($"oldest: {shelf.Min}, newest: {shelf.Max}");
foreach (var (century, titles) in Ordering.GroupTitles(books, b => b.Year / 100 + 1))
{
    Console.WriteLine($"century {century}: {string.Join(", ", titles)}");
}

// 3. The desk with a fine policy and two listeners combined in one delegate.
List<string> log = [];
var desk = new LendingDesk(books, ["978-0198611868"], finePolicy: days => new Money(Math.Min(days * 0.25m, 10m)));
desk.Notify += message => Console.WriteLine($"  [screen] {message}");
desk.Notify += log.Add;                                    // a method group: List<string>.Add
Member ana = new(7, "Ana"), ion = new(8, "Ion"), maria = new(9, "Maria");
var today = new DateOnly(2027, 1, 4);
desk.Lend("978-0441013593", ana, today);
desk.Lend("978-0140449136", ion, today.AddDays(1));
desk.Lend("978-0141439587", maria, today.AddDays(2));
Console.WriteLine($"Austen's books on loan: {string.Join("; ", desk.LoansWhere(l => l.Book.Author == "Austen"))}");
desk.Overdue(today.AddDays(30));                           // three reminders
desk.Return("978-0441013593", today.AddDays(30));          // due Jan 25: 9 days late
desk.Return("978-0140449136", today.AddDays(80));          // due Jan 26: 58 days late, capped
Console.WriteLine($"the log kept {log.Count} messages; the last: {log[^1]}");

// 4. The reading club meets every week, but not in the library's closed weeks.
MemberList club = [with(limit: 3), ana, ion, maria];
DateOnly closedFrom = new(2027, 1, 20), closedTo = new(2027, 2, 2);
var meetings = Rota.Meetings(club, new DateOnly(2027, 1, 8), 7, isOpen: d => d < closedFrom || d > closedTo);
foreach (var (date, host) in meetings.TakeFirst(4))
{
    Console.WriteLine($"meeting on {date:ddd yyyy-MM-dd}, hosted by {host.Name}");
}
