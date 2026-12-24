using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;

// 1. Before the doors open, the program examines itself
Report("the checks of the library", SelfChecks.Run(typeof(FormatChecks)));
Report("what would happen if somebody wrote a simpler reader", SelfChecks.Run(typeof(Rehearsal)));

// 2. The desk explains its own commands
var books = new KeyedStore<string, Book>();
books.Add(new Book("978-0441013593", "Dune", "Herbert", 1965, 412));
books.Add(new Book("978-0141439587", "Emma; with an introduction", "Austen", 1815, 474));
books.Add(new Book("978-0141183633", "Kim", "Kipling", 1901, 368));
ImmutableArray<Member> members = [new(1, "Ana"), new(2, "Ion")];
Func<int, Money> fine = Fines.PerDay(0.25m);
var desk = new LendingDesk(books, [], fine);
var console = new DeskConsole(desk, members, new DateOnly(2027, 3, 1));
foreach (string line in (string[])["help", "lend dune", "return", "history many", "steal 978-0441013593",
    "lend 978-0441013593 to 1", "lend 978-0141439587 to 2", "date 2027-03-25", "lend 978-0141183633 to 2"])
{
    Console.WriteLine($"> {line}\n{console.Run(line)}");
}

// 3. A list for the county: only the properties with a column
IEnumerable<LateLoan> late =
    from loan in desk.Loans()
    let days = console.Today.DayNumber - loan.Due.DayNumber
    where days > 0
    orderby loan.Due, loan.Book.Isbn
    select new LateLoan(loan.Book.Isbn, loan.Book.Title, loan.Due, fine(days).Amount, loan.Member.Name);
Console.WriteLine("late loans:");
foreach (string line in Export.Lines(late))
{
    Console.WriteLine($"  {line}");
}

static void Report(string title, IEnumerable<CheckResult> results)
{
    Console.WriteLine($"{title}:");
    foreach (CheckResult result in results)
    {
        Console.WriteLine($"  {(result.Trouble is null ? "ok    " : "FAILED")} {result.Claim}{(result.Trouble is null ? "" : $"\n         {result.Trouble}")}");
    }
}

static class Rehearsal
{
    [SelfCheck("line.Split(';') is enough")]
    public static string? Simple() => FormatChecks.Difference(line => line.Split(';'));

    [SelfCheck("a check with a wrong form is noticed")]
    public static bool Wrong(int number) => number > 0;
}
