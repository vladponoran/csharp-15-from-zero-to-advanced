using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// 1. Five branches, read at the same time; two of them fail
Branch[] branches =
[
    new("Central", 400, true,
        "978-0441013593;Dune;Herbert;1965;412",
        "978-0141439587;Emma;Austen;1815;474",
        "978-0198611868;Oxford Dictionary;Oxford;1989;1820"),
    new("North", 100, true,
        "978-0441013593;Dune;Herbert;1965;412",
        "978-0061054884;The Dispossessed;Le Guin;1974;387"),
    new("Harbor", 200, false),
    new("Hill", 300, true,
        "978-0140449136;Persuasion;Austen;1817;249",
        "978-0441013593;Dune;Herbert;1965;412",
        "978-0141439587;Emma;Austen;1815;474"),
    new("Mill", 500, true,
        "978-0099448822;The Remains of the Day;Ishiguro;1989"),
];
var watch = Stopwatch.StartNew();
UnionCatalog union = BranchNetwork.ReadAll(branches, (branch, ok) =>
    Console.WriteLine($"  {branch.Name,-8} {(ok ? "read" : "failed")}"));
Console.WriteLine($"five branches in about {watch.ElapsedMilliseconds / 100 * 100} ms; one after another, the waits alone take 1500 ms");
foreach (Holding holding in union.Holdings)
{
    Console.WriteLine($"  {holding.Book.Title,-17} {string.Join(", ", holding.Branches)}");
}
foreach (Problem problem in union.Problems)
{
    Console.WriteLine($"  problem: {problem.Message}");
}

// 2. Three reports at the same time, over a snapshot that cannot change
ImmutableArray<Book> books = [.. union.Holdings.Select(h => h.Book)];
Task<CatalogOverview?> overview = Task.Run(() => Reports.Overview(books));
Task<List<AuthorShelf>> shelves = Task.Run(() => Reports.AuthorShelves(books).ToList());     // ToList: the query runs in the task
Task<List<(int Decade, int Books)>> decades = Task.Run(() => Reports.Decades(books).ToList());
Task.WaitAll(overview, shelves, decades);
Console.WriteLine($"overview: {overview.Result!.Books} books, {overview.Result.Pages} pages, oldest {overview.Result.Oldest}");
Console.WriteLine($"authors:  {string.Join("; ", shelves.Result.Select(s => $"{s.Author} {s.Books}"))}");
Console.WriteLine($"decades:  {string.Join("; ", decades.Result.Select(d => $"{d.Decade}s {d.Books}"))}");

// 3. The desk belongs to this thread; its listeners may fail, and their failures are kept
var store = new KeyedStore<string, Book>();
foreach (Book book in books)
{
    store.Add(book);
}
var desk = new LendingDesk(store, ["978-0198611868"], Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m));
desk.Activity += (_, e) => throw new IOException($"mail server down, not sent: {e.Message}");
desk.Activity += (_, e) => Console.WriteLine($"    {Notices.Describe(e)}");
desk.Activity += (_, e) => { if (e.Kind == DeskEventKind.Fine) throw new NotSupportedException("the till cannot take fines"); };
var console = new DeskConsole(desk, [new(7, "Ana"), new(8, "Ion")], new DateOnly(2027, 1, 4));
foreach (string line in new[] { "lend 978-0441013593 to 7", "date 2027-02-01", "return 978-0441013593" })
{
    Console.WriteLine($"> {line}");
    Console.WriteLine($"  {console.Run(line)}");
}
Console.WriteLine($"failed listeners: {desk.FailedListeners}");
try
{
    desk.ListenerFailures?.Handle(x => x is IOException);              // the mail server is a known problem
}
catch (AggregateException e)
{
    Console.WriteLine($"not expected: {string.Join(", ", e.InnerExceptions.Select(x => $"{x.GetType().Name} ({x.Message})"))}");
}
