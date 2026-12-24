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
];
foreach (Book book in arrivals)
{
    Console.WriteLine($"add {book.Title,-20} -> {Describe(books.Add(book))}");
}

var magazines = new KeyedStore<string, Magazine>();
magazines.Add(new Magazine("0047-4959", 788, "Locus", 2026, 84));
magazines.Add(new Magazine("1059-2113", 1, "Analog", 2027, 192));

var members = new KeyedStore<int, Member>();
members.Add(new Member(7, "Ada"));
Console.WriteLine($"find Emma:    {Describe(books.Find("978-0141439587"))}");
Console.WriteLine($"find 9:       {Describe(members.Find(9))}");

Print("books", books);                                 // IReadOnlyStore<Book> as IReadOnlyStore<Publication>
Print("magazines", magazines);

Book[] byYear = Ordering.SortedCopy<Book>(books.ToArray(), new ByYear());   // ByYear used as an IComparer<Book>
Console.WriteLine($"by year:      {string.Join(", ", byYear)}");
Console.WriteLine($"latest year:  {Ordering.Largest(YearsOf(byYear))}");

int[] pages = Stats.PagesOf(books);
Console.WriteLine($"book pages:   total {Stats.Sum(pages)}, average {Stats.Average<int, double>(pages):0.0}");
Console.WriteLine($"all pages:    {Stats.Sum(Stats.PagesOf(books)) + Stats.Sum(Stats.PagesOf(magazines))}");

Money[] fines = [new(0.40m), new(1.25m), new(2.00m)];
Console.WriteLine($"fines:        {Stats.Sum(fines)}");

static void Print(string label, IReadOnlyStore<Publication> store)
{
    Console.Write($"{label + ":",-14}");
    for (int i = 0; i < store.Count; i++)
    {
        Console.Write($"{(i > 0 ? "; " : "")}{store[i]}, {store[i].Pages} p.");
    }
    Console.WriteLine();
}

static int[] YearsOf(Publication[] items)
{
    var years = new int[items.Length];
    for (int i = 0; i < items.Length; i++)
    {
        years[i] = items[i].Year;
    }
    return years;
}

static string Describe<T>(Result<T> result) where T : notnull => result switch
{
    T value => $"ok, {value}",
    Problem problem => $"refused, {problem.Message}",
};
