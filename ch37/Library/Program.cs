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
Task<UnionCatalog> reading = BranchNetwork.ReadAllAsync(branches, (branch, ok) =>
    Console.WriteLine($"  {branch.Name,-8} {(ok ? "read" : "failed")}"));
Console.WriteLine("the desk is already open");                         // nothing is blocked while the branches answer
UnionCatalog union = await reading;
Console.WriteLine($"five branches in about {watch.ElapsedMilliseconds / 100 * 100} ms");
foreach (Holding holding in union.Holdings)
{
    Console.WriteLine($"  {holding.Book.Title,-17} {string.Join(", ", holding.Branches)}");
}
foreach (Problem problem in union.Problems)
{
    Console.WriteLine($"  problem: {problem.Message}");
}

// 2. The first branch that has a book: no need to wait for the slower ones
watch.Restart();
Branch? first = await BranchNetwork.FirstWithAsync(branches, "978-0141439587");
Console.WriteLine($"Emma: {first?.Name ?? "nowhere"}, known after about {watch.ElapsedMilliseconds / 100 * 100} ms");
Console.WriteLine($"Ulysses: {(await BranchNetwork.FirstWithAsync(branches, "978-0141182803"))?.Name ?? "nowhere"}");

// 3. Five hundred branches: no thread waits for any of them
Branch[] many = [.. Enumerable.Range(1, 500).Select(n =>
    new Branch($"Branch {n}", 200, true, $"isbn-{n % 50};Title {n % 50};Author;2000;100"))];
watch.Restart();
UnionCatalog large = await BranchNetwork.ReadAllAsync(many);
Console.WriteLine($"500 branches, {large.Holdings.Length} titles, in less than a second: {watch.ElapsedMilliseconds < 1000}, "
    + $"pool threads no more than processors + 2: {ThreadPool.ThreadCount <= Environment.ProcessorCount + 2}");

// 4. The desk: notices go out by mail while the desk works on
var store = new KeyedStore<string, Book>();
foreach (Holding holding in union.Holdings)
{
    store.Add(holding.Book);
}
var desk = new LendingDesk(store, ["978-0198611868"], Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m));
var mail = new MailRoom(SendAsync);
desk.Activity += mail.OnActivity;
var console = new DeskConsole(desk, [new(7, "Ana"), new(8, "Ion")], new DateOnly(2027, 1, 4));
foreach (string line in new[] { "lend 978-0441013593 to 7", "lend 978-0141439587 to 8", "date 2027-02-01", "return 978-0441013593" })
{
    Console.WriteLine($"> {line}");
    Console.WriteLine($"  {console.Run(line)}");
}
Console.WriteLine("closing the desk");
foreach (Problem problem in await mail.CloseAsync())
{
    Console.WriteLine($"  problem: {problem.Message}");
}
Console.WriteLine($"failed listeners: {desk.FailedListeners}");

static async Task SendAsync(Member member, string message)
{
    await Task.Delay(member.Id * 20);                                  // a mail server, simulated
    if (member.Name == "Ion")
    {
        throw new IOException("the address is unknown");
    }
    Console.WriteLine($"  mail to {member.Name}: {message}");
}
