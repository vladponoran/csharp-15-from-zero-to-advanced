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
];
foreach (Book book in arrivals)
{
    Console.WriteLine($"add {book.Title,-20} -> {Describe(books.Add(book))}");
}

var magazines = new KeyedStore<string, Magazine>();
magazines.Add(new Magazine("0047-4959", 788, "Locus", 2026, 84));
magazines.Add(new Magazine("1059-2113", 1, "Analog", 2027, 192));

var members = new KeyedStore<int, Member>();
Member ana = new(7, "Ana"), ion = new(8, "Ion"), maria = new(9, "Maria");
members.Add(ana);
members.Add(ion);
members.Add(maria);
Console.WriteLine($"find Emma:    {Describe(books.Find("978-0141439587"))}");
Console.WriteLine($"find 12:      {Describe(members.Find(12))}");
Console.WriteLine($"remove Emma:  {books.Remove("978-0141439587")}, books left: {books.Count}");

Console.WriteLine($"by year:      {string.Join(", ", Ordering.SortedCopy<Book>(books.Snapshot(), new ByYear()))}");
foreach (var (decade, titles) in Ordering.ByDecade(books))
{
    Console.WriteLine($"  {decade}s: {string.Join(", ", titles)}");
}
foreach (var (decade, titles) in Ordering.ByDecade(magazines))
{
    Console.WriteLine($"  {decade}s: {string.Join(", ", titles)}");
}

List<int> pages = Stats.PagesOf(books);
Console.WriteLine($"book pages:   total {Stats.Sum(pages)}, average {Stats.Average<int, double>(pages):0.0}, longest {Ordering.Largest(pages)}");

var desk = new LendingDesk(books);
var today = new DateOnly(2027, 1, 4);
Console.WriteLine(desk.Lend("978-0441013593", ana, today));
Console.WriteLine(desk.Lend("978-0441013593", ion, today));
Console.WriteLine(desk.Lend("978-0441013593", maria, today));
Console.WriteLine(desk.Lend("978-0140449136", ion, today.AddDays(3)));
Console.WriteLine(desk.Lend("978-0141439587", ana, today));
Console.WriteLine(desk.Return("978-0441013593", today.AddDays(10)));
Console.WriteLine(desk.Return("978-0441013593", today.AddDays(12)));

var later = new DateOnly(2027, 2, 1);
Console.WriteLine($"overdue on {later:yyyy-MM-dd}:");
foreach (Loan loan in desk.Overdue(later))
{
    Console.WriteLine($"  {loan}");
}
Console.WriteLine($"warned:       Ana {desk.WasWarned(ana)}, Ion {desk.WasWarned(ion)}, Maria {desk.WasWarned(maria)}");
Console.WriteLine($"latest:       {string.Join(" | ", desk.LatestEvents(3))}");

Money[] fines = [new(0.40m), new(1.25m), new(2.00m)];
Console.WriteLine($"fines:        {Stats.Sum(new List<Money>(fines))}");

static string Describe<T>(Result<T> result) where T : notnull => result switch
{
    T value => $"ok, {value}",
    Problem problem => $"refused, {problem.Message}",
};
