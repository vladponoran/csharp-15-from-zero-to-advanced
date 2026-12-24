using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Globalization;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var books = new KeyedStore<string, Book>();
Book[] arrivals =
[
    new("978-0441013593", "Dune", "Herbert", 1965, 412),
    new("978-0141439587", "Emma", "Austen", 1815, 474),
    new("978-0441013593", "Dune (second copy)", "Herbert", 1965, 412),
    new("978-0061054884", "The Dispossessed", "Le Guin", 1974, 387),
    new("978-0140449136", "Persuasion", "Austen", 1817, 249),
    new("978-0198611868", "Oxford Dictionary", "Oxford", 1989, 1820),
];
foreach (Book book in arrivals)
{
    Console.WriteLine($"add {book.Title,-20} -> {Describe(books.Add(book))}");
}

var magazines = new KeyedStore<string, Magazine>();
magazines.Add(new Magazine("0047-4959", 788, "Locus", 2026, 84));
magazines.Add(new Magazine("1059-2113", 1, "Analog", 2027, 192));

Member ana = new(7, "Ana"), ion = new(8, "Ion"), maria = new(9, "Maria");
MemberList club = [with(limit: 3), ana, ion];             // MemberList(int limit), then Add twice
try
{
    club.Add(new Member(7, "Ana again"));
}
catch (ArgumentException e)
{
    Console.WriteLine($"club:         refused, {e.Message}");
}
club.Add(maria);
Console.WriteLine($"club:         {string.Join(", ", club)} ({club.Count} of {club.Limit})");

Console.WriteLine($"remove Emma:  {books.Remove("978-0141439587")}, books left: {books.Count}");
Console.WriteLine($"by key:       {books.ByKey.Count} keys, has Dune: {books.ByKey.ContainsKey("978-0441013593")}");
Console.WriteLine($"by year:      {string.Join(", ", Ordering.SortedCopy(books, new ByYear()))}");

IReadOnlyList<Publication> everything = [.. books, .. magazines];   // each element converts to Publication
foreach (var (decade, titles) in Ordering.ByDecade(everything))
{
    Console.WriteLine($"  {decade}s: {string.Join(", ", titles)}");
}

ImmutableArray<int> pages = Stats.PagesOf(books);                   // KeyedStore<string, Book> as IReadOnlyList<Publication>
Console.WriteLine($"book pages:   total {Stats.Sum(pages)}, average {Stats.Average<int, double>(pages):0.0}, longest {Ordering.Largest(pages)}");

FrozenSet<string> referenceOnly = ["978-0198611868"];               // built once, read on every loan
var desk = new LendingDesk(books, referenceOnly);
var today = new DateOnly(2027, 1, 4);
Console.WriteLine(desk.Lend("978-0441013593", ana, today));
Console.WriteLine(desk.Lend("978-0441013593", ion, today));
Console.WriteLine(desk.Lend("978-0441013593", maria, today));
Console.WriteLine($"waiting:      {string.Join(", ", desk.Waiting("978-0441013593"))}");
Console.WriteLine(desk.Lend("978-0198611868", ana, today));
Console.WriteLine(desk.Lend("978-0140449136", ion, today.AddDays(3)));

ImmutableStack<string> before = desk.History;                        // a snapshot that never changes
Console.WriteLine(desk.Return("978-0441013593", today.AddDays(10)));
Console.WriteLine(desk.Return("978-0441013593", today.AddDays(12)));

var later = new DateOnly(2027, 2, 1);
ImmutableArray<Loan> overdue = desk.Overdue(later);
Console.WriteLine($"overdue on {later:yyyy-MM-dd}: {overdue.Length}");
foreach (Loan loan in overdue)
{
    Console.WriteLine($"  {loan}");
}
Console.WriteLine($"warned:       Ana {desk.WasWarned(ana)}, Ion {desk.WasWarned(ion)}, Maria {desk.WasWarned(maria)}");
Console.WriteLine($"latest:       {desk.History.Peek()}");
Console.WriteLine($"before:       {before.Peek()}");

Money[] fines = [new(0.40m), new(1.25m), new(2.00m)];
Console.WriteLine($"fines:        {Stats.Sum(fines)}");

static string Describe<T>(Result<T> result) where T : notnull => result switch
{
    T value => $"ok, {value}",
    Problem problem => $"refused, {problem.Message}",
};
