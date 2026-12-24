using System.Collections.Immutable;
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

// 1. The store walked in two orders: the struct enumerator, and an iterator.
Console.WriteLine($"arrival order: {string.Join(", ", books.Titles().TakeFirst(3))}, ...");
Console.WriteLine($"newest first:  {string.Join(", ", books.NewestFirst().Titles().TakeFirst(3))}, ...");

// 2. A lazy search: nothing runs until the foreach, and it stops after two results.
IEnumerable<Book> search = books.ByAuthor("austen").PublishedBetween(1800, 1820).TakeFirst(2);
Console.WriteLine("search built");
foreach (Book book in search)
{
    Console.WriteLine($"  found {book}");
}

// 3. The catalog in pages of three, printed one page at a time.
int pageNumber = 0;
foreach (ImmutableArray<Book> page in books.InPages(3))
{
    Console.WriteLine($"page {++pageNumber}: {string.Join(" | ", page)}");
}

// 4. The lending desk: lazy views of its loans and its waiting lines.
Member ana = new(7, "Ana"), ion = new(8, "Ion"), maria = new(9, "Maria");
MemberList club = [with(limit: 3), ana, ion, maria];
var desk = new LendingDesk(books, ["978-0198611868"]);
var today = new DateOnly(2027, 1, 4);
desk.Lend("978-0441013593", ana, today);
desk.Lend("978-0441013593", ion, today);
desk.Lend("978-0441013593", maria, today);
desk.Lend("978-0140449136", ion, today);
foreach (var (title, member, position) in desk.WaitingLines())
{
    Console.WriteLine($"waiting for {title}: {position}. {member.Name}");
}

try
{
    foreach (Loan loan in desk.Loans())                    // returning books changes the loans being walked
    {
        Console.WriteLine(desk.Return(loan.Book.Isbn, today.AddDays(7)));
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"stopped: {e.Message}");
}
Loan[] snapshot = [.. desk.Loans()];                       // a snapshot first, then the changes
foreach (Loan loan in snapshot)
{
    Console.WriteLine(desk.Return(loan.Book.Isbn, today.AddDays(14)));
}
Loan[] left = [.. desk.Loans()];
Console.WriteLine($"loans left: {left.Length}, {string.Join("; ", left)}");

// 5. An endless rota of reading-club meetings, of which we print the first four.
foreach (var (date, host) in Rota.Meetings(club, new DateOnly(2027, 1, 8), 14).TakeFirst(4))
{
    Console.WriteLine($"meeting on {date:ddd yyyy-MM-dd}, hosted by {host.Name}");
}
