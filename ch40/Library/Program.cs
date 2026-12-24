using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.CompilerServices;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var today = new DateOnly(2027, 1, 11);
Member[] members = [.. new[] { "Ana", "Ion", "Mia", "Leo" }.Select((name, i) => new Member(i + 1, name))];

// 1. A desk for several counters, and the mail, which takes the notices from a channel
var store = new KeyedStore<string, Book>();
store.Add(new("978-0441013593", "Dune", "Herbert", 1965, 412));
store.Add(new("978-0141439587", "Emma", "Austen", 1815, 474));
var shared = new SharedDesk(store, books => new LendingDesk(books, [], Fines.PerDay(0.25m)));
int sent = 0;
await using var mail = new MailRoom(async (member, message, token) =>
{
    await Task.Delay(20, token);
    Interlocked.Increment(ref sent);
});
Task posting = PostAsync();

// 2. A list of 500 lines is imported while the counters serve the readers
Task<ImportReport> importing = Import.RunAsync(ListAsync("a", 500), PagesAsync, shared);
await Parallel.ForEachAsync(members, async (member, token) =>
{
    await Task.Delay(30, token);
    shared.Lend("978-0441013593", member, today);
});
DeskState during = shared.Snapshot();
Console.WriteLine($"readers served while the import was running: {during.Loans.Length + during.Waiting.Length}, still importing: {!importing.IsCompleted}");
ImportReport report = await importing;
Console.WriteLine($"added: {report.Added}, batches: {report.Batches}, problems: {report.Problems.Length}");
foreach (Problem problem in report.Problems)
{
    Console.WriteLine($"  {problem.Message}");
}
Console.WriteLine($"books in the catalog: {shared.Snapshot().Books.Length}");

// 3. An import that is stopped: what has been added are whole batches
using (var stop = new CancellationTokenSource())
{
    int before = shared.Snapshot().Books.Length;
    try
    {
        await Import.RunAsync(ListAsync("b", 100_000), PagesAsync, shared, added: new StopAfter(100, stop), token: stop.Token);
    }
    catch (OperationCanceledException)
    {
        int more = shared.Snapshot().Books.Length - before;
        Console.WriteLine($"stopped: at least 100 books: {more >= 100}, far fewer than 100000: {more < 1_000}");
    }
}

// 4. A service that breaks down ends the import with its exception
try
{
    await Import.RunAsync(ListAsync("c", 100_000), (isbn, token) => isbn == "c-60" ? throw new IOException("the service is down") : PagesAsync(isbn, token), shared);
}
catch (IOException e)
{
    Console.WriteLine($"failed: {e.Message}");
}

// 5. The end: no more notices, the posting finishes, and then the mail room
shared.Close();
await posting;
ImmutableArray<Problem> unsent = await mail.CloseAsync(TimeSpan.FromSeconds(5));
Console.WriteLine($"mails: {sent}, problems: {unsent.Length}");

async Task PostAsync()
{
    await foreach (DeskEventArgs notice in shared.Notices.ReadAllAsync())     // the only flow that uses the mail room
    {
        mail.OnActivity(shared, notice);
    }
}

// A supplier's list, line by line; three of the lines are wrong, and one book is already known
static async IAsyncEnumerable<string> ListAsync(string supplier, int count, [EnumeratorCancellation] CancellationToken token = default)
{
    for (int n = 1; n <= count; n++)
    {
        if (n % 20 == 0)
        {
            await Task.Delay(1, token);
        }
        yield return n switch
        {
            7 => $"{supplier}-7;New book 7;Author 7",
            11 => $"{supplier}-11;New book 11;Author 11;MMXX",
            13 => ";New book 13;Author 13;1913",
            17 when supplier == "a" => "978-0141439587;Emma;Austen;1815",
            _ => $"{supplier}-{n};New book {n};Author {n % 40};{1900 + n % 120}",
        };
    }
}

// The slow service that knows the number of pages
static async Task<int> PagesAsync(string isbn, CancellationToken token)
{
    await Task.Delay(5, token);
    return isbn.EndsWith("-100") ? throw new KeyNotFoundException() : 100 + isbn.Sum(c => c) % 400;
}

// Asks for the end as soon as enough books have been added
sealed class StopAfter(int books, CancellationTokenSource source) : IProgress<int>
{
    public void Report(int added)
    {
        if (added >= books)
        {
            source.Cancel();
        }
    }
}
