using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine(BuildInfo.Text);

// 1. The self-checks are part of every build, the rehearsal only of a special one
Report("the checks of the library", SelfChecks.Run(typeof(FormatChecks)));
#if REHEARSAL
Report("the rehearsal", SelfChecks.Run(typeof(Rehearsal)));
#endif

// 2. Two things for which .NET 10 needs help: a full join, and a letter with the line breaks of three systems
var books = new KeyedStore<string, Book>();
books.Add(new Book("978-0441013593", "Dune", "Herbert", 1965, 412));
books.Add(new Book("978-0141439587", "Emma", "Austen", 1815, 474));
books.Add(new Book("978-0141183633", "Kim", "Kipling", 1901, 368));
ImmutableArray<Member> members = [new(1, "Ana"), new(2, "Ion")];
var desk = new LendingDesk(books, [], Fines.PerDay(0.25m));
var console = new DeskConsole(desk, members, new DateOnly(2027, 3, 1));
Console.WriteLine(console.Run("lend 978-0441013593 to 1"));
foreach (StockLine line in Reports.Stocktake(books, ["978-0141439587", "978-0140424393"], desk))
{
    Console.WriteLine($"  {line}");
}
ReaderRequest request = ReaderMail.Read("Please keep \"Emma\" for me.\r\n> Member no. 99\r> \"Kim\" is back\nMember no. 2");
Console.WriteLine($"letter: member {request.MemberId}, titles: {string.Join(", ", request.Titles)}");

// 3. A book on loan stays in the store, in every build; after its return it can go
foreach (string step in (string[])["remove", "return 978-0441013593", "remove", "lend 978-0141439587 to 2"])
{
    string answer = step == "remove" ? Describe(books.Remove("978-0441013593")) : console.Run(step);
    Console.WriteLine($"> {step}\n{answer}");
}

static string Describe(Result<Book> removed) => removed switch
{
    Book book => $"{book} is no longer in the store",
    Problem(var message) => message,
};

static void Report(string title, IEnumerable<CheckResult> results)
{
    Console.WriteLine($"{title}:");
    foreach (CheckResult result in results)
    {
        Console.WriteLine($"  {(result.Trouble is null ? "ok    " : "FAILED")} {result.Claim}{(result.Trouble is null ? "" : $"\n         {result.Trouble}")}");
    }
}
