using System.Globalization;
using System.Linq.Expressions;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// 1. Adding books: Add returns a union, a book or a problem, and Notices looks inside it.
var books = new KeyedStore<string, Book>();
Book[] arrivals =
[
    new("978-0441013593", "Dune", "Herbert", 1965, 412),
    new("978-0141439587", "Emma", "Austen", 1815, 474),
    new("978-0061054884", "The Dispossessed", "Le Guin", 1974, 387),
    new("978-0140449136", "Persuasion", "Austen", 1817, 249),
    new("978-0441478125", "The Left Hand of Darkness", "le Guin", 1969, 304),
    new("978-0198611868", "Oxford Dictionary", "Oxford", 1989, 1820),
    new("978-0441172696", "Dune Messiah", "Herbert", 1969, 256),
    new("978-0099448822", "The Remains of the Day", "Ishiguro", 1989, 245),
    new("978-0141439587", "Emma", "Austen", 1815, 474),
];
foreach (Book book in arrivals)
{
    Console.WriteLine(Notices.Describe(books.Add(book)));
}

// 2. The shelves: one switch decides for books and magazines alike.
Publication[] collection =
[
    .. books,
    new Magazine("0028-0836", 1, "Nature", 1869, 30),
    new Magazine("0036-8075", 7215, "Science", 2024, 120),
];
foreach (var shelf in collection.GroupBy(Rules.Shelf))
{
    Console.WriteLine($"{shelf.Key,-17} {string.Join(", ", shelf.Select(p => p.Title))}");
}

// 3. Loan periods: a tuple of the publication and the member's record.
Console.WriteLine($"loan days: Dune {Rules.LoanDays(arrivals[0], warned: false)}, after a warning {Rules.LoanDays(arrivals[0], warned: true)}; " +
                  $"Oxford Dictionary {Rules.LoanDays(arrivals[5], false)}; Nature {Rules.LoanDays(collection[^2], false)}");

// 4. Search criteria explained in words by walking their trees with property patterns.
Expression<Func<Book, bool>> criteria = Filters.Everything.And(Filters.ByAuthor("le guin")).And(Filters.ShorterThan(350));
Console.WriteLine($"criteria: {criteria.Explain()}");
Console.WriteLine($"found:    {string.Join(", ", books.Where(criteria.Compile()))}");
Console.WriteLine($"criteria: {Filters.ByAuthor("Austen").And(Filters.PublishedFrom(1815)).Explain()}; {Filters.Everything.Explain()}");

// 5. The desk: every event becomes a notice.
var desk = new LendingDesk(books, ["978-0198611868"], Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m));
desk.Activity += (_, e) => Console.WriteLine($"  {Notices.Describe(e)}");
var ledger = new FineLedger(5m);
ledger.Attach(desk);
var members = new MemberList { new(7, "Ana"), new(8, "Ion"), new(9, "Maria"), new(10, "Dan") };
Member ana = members[0], ion = members[1], maria = members[2], dan = members[3];
var today = new DateOnly(2027, 1, 4);
Console.WriteLine(desk.Lend("978-0441013593", ana, today));                  // Dune: 21 days
Console.WriteLine(desk.Lend("978-0140449136", ion, today));                  // Persuasion
Console.WriteLine(desk.Lend("978-0441172696", maria, today));                // Dune Messiah
Console.WriteLine(desk.Lend("978-0198611868", dan, today));                  // reference only
Console.WriteLine($"overdue on {today.AddDays(25):yyyy-MM-dd}: {desk.Overdue(today.AddDays(25)).Length}");
Console.WriteLine(desk.Return("978-0140449136", today.AddDays(31)));         // Ion: 10 days late
Console.WriteLine(desk.Return("978-0441172696", today.AddDays(45)));         // Maria: 24 days late
Console.WriteLine(desk.Lend("978-0141439587", ion, today.AddDays(46)));      // Emma: Ion was warned, 14 days
Console.WriteLine(desk.Lend("978-0061054884", dan, today.AddDays(46)));      // The Dispossessed: 21 days
Console.WriteLine(desk.Lend("978-0441478125", maria, today.AddDays(46)));    // Maria owes too much

// 6. How urgent each loan is, a week later.
DateOnly check = today.AddDays(53);
foreach (Loan loan in desk.Loans().OrderBy(l => l.Due))
{
    Console.WriteLine($"{loan,-40} {Rules.Urgency(loan, check)}");
}
