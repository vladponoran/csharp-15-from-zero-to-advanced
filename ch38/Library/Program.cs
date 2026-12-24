using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// 1. Six branches; two of them fail, and one is much too slow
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
    new("Island", 60_000, true,
        "978-0140186390;East of Eden;Steinbeck;1952;601"),
];
var limit = TimeSpan.FromMilliseconds(700);
var watch = Stopwatch.StartNew();
var screen = new DirectProgress<BranchReading>(r =>
    Console.WriteLine($"  {r.Branch.Name,-8} {(r.Result is ImmutableArray<Book> books ? $"{books.Length} books" : "failed")}"));
UnionCatalog union = await BranchNetwork.ReadAllAsync(branches, limit, screen);
Console.WriteLine($"six branches in about {About(watch)} ms, {union.Holdings.Length} titles");
foreach (Problem problem in union.Problems)
{
    Console.WriteLine($"  problem: {problem.Message}");
}

// 2. The first branch that has a book; the questions to the others are withdrawn
watch.Restart();
Branch? first = await BranchNetwork.FirstWithAsync(branches, "978-0141439587", limit);
Console.WriteLine($"Emma: {first?.Name ?? "nowhere"}, known after about {About(watch)} ms");

// 3. A reader who does not want to wait any longer
using (var reader = new CancellationTokenSource(TimeSpan.FromMilliseconds(250)))
{
    try
    {
        await BranchNetwork.ReadAllAsync(branches, limit, screen, reader.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"canceled by the reader: {reader.IsCancellationRequested}");
    }
}

// 4. A delivery, book by book, until the desk opens
var store = new KeyedStore<string, Book>();
var supplier = new Supplier(union.Holdings.Select(h => h.Book), 100);
using (var opening = new CancellationTokenSource(TimeSpan.FromMilliseconds(450)))
{
    try
    {
        await foreach (Book book in supplier.DeliverAsync(opening.Token))
        {
            store.Add(book);
            Console.WriteLine($"  delivered: {book.Title}");
        }
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"the desk opens with {store.Count} of {union.Holdings.Length} books");
    }
}

// 5. The desk: notices go out by mail, and the mail room is closed before the program ends
var desk = new LendingDesk(store, ["978-0198611868"], Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m));
await using var mail = new MailRoom(SendAsync);
desk.Activity += mail.OnActivity;
var console = new DeskConsole(desk, [new(7, "Ana"), new(8, "Ion"), new(9, "Mia")], new DateOnly(2027, 1, 4));
foreach (string line in new[] { "lend 978-0441013593 to 7", "lend 978-0141439587 to 8", "lend 978-0140449136 to 9" })
{
    Console.WriteLine($"> {line}");
    Console.WriteLine($"  {console.Run(line)}");
}
Console.WriteLine("closing the desk");
foreach (Problem problem in await mail.CloseAsync(TimeSpan.FromMilliseconds(300)))
{
    Console.WriteLine($"  problem: {problem.Message}");
}
Console.WriteLine($"failed listeners: {desk.FailedListeners}");

static async Task SendAsync(Member member, string message, CancellationToken token)
{
    await Task.Delay(member.Name == "Mia" ? 60_000 : 50, token);              // a mail server, simulated
    if (member.Name == "Ion")
    {
        throw new IOException("the address is unknown");
    }
    Console.WriteLine($"  mail to {member.Name}: {message}");
}

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;     // rounded

// Calls the handler at once, on the flow that reports
sealed class DirectProgress<T>(Action<T> handler) : IProgress<T>
{
    public void Report(T value) => handler(value);
}
