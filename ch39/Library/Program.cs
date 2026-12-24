using System.Collections.Immutable;
using System.Globalization;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var today = new DateOnly(2027, 1, 4);
Member[] members = [.. new[] { "Ana", "Ion", "Mia", "Leo", "Eva", "Dan" }.Select((name, i) => new Member(i + 1, name))];
Book[] titles =
[
    new("978-0441013593", "Dune", "Herbert", 1965, 412),
    new("978-0141439587", "Emma", "Austen", 1815, 474),
    new("978-0140449136", "Persuasion", "Austen", 1817, 249),
    new("978-0061054884", "The Dispossessed", "Le Guin", 1974, 387),
];

// 1. A desk that is shared by several counters, a mail room that is not
var store = new KeyedStore<string, Book>();
foreach (Book book in titles)
{
    store.Add(book);
}
var shared = new SharedDesk(store, books => new LendingDesk(books, ["978-0198611868"], Fines.PerDay(0.25m)));
var popularity = new Popularity();
int sent = 0;
await using var mail = new MailRoom(async (member, message, token) =>
{
    await Task.Delay(20, token);
    Interlocked.Increment(ref sent);                                          // mails end on any thread
});
Task posting = Task.Factory.StartNew(() =>
{
    foreach (DeskEventArgs notice in shared.Notices())                        // the only thread that uses the mail room
    {
        mail.OnActivity(shared, notice);
    }
}, TaskCreationOptions.LongRunning);

// 2. Every member asks for every title, at three counters, while new books are being delivered
var requests = from member in members from book in titles select (member, book);
Task delivery = Task.Run(() =>
{
    for (int n = 1; n <= 500; n++)
    {
        shared.Add(new Book($"new-{n}", $"New book {n}", $"Author {n % 40}", 1900 + n % 120, 100 + n * 37 % 900));
    }
});
await Parallel.ForEachAsync(requests, new ParallelOptions { MaxDegreeOfParallelism = 3 }, async (request, token) =>
{
    var (member, book) = request;
    await Task.Delay(5, token);                                               // the readers say what they want
    popularity.Count(book.Title);
    shared.Lend(book.Isbn, member, today);
});
await delivery;

DeskState state = shared.Snapshot();
Console.WriteLine($"books: {state.Books.Length}, loans: {state.Loans.Length}, waiting: {state.Waiting.Length}, failed listeners: {state.FailedListeners}");
Console.WriteLine($"lent to one reader each: {state.Loans.Select(l => l.Book.Isbn).Distinct().Count() == titles.Length}");
Console.WriteLine($"lines without gaps: {state.Waiting.GroupBy(w => w.Title).All(line => line.Select(w => w.Position).Order().SequenceEqual([1, 2, 3, 4, 5]))}");
Console.WriteLine($"asked for: {string.Join(", ", popularity.Top(3).Select(p => $"{p.Title} {p.Requests}"))}");

// 3. All the books come back, from two counters; each one goes to the next reader in line, until nobody is waiting
int returns = 0;
await Task.WhenAll(Enumerable.Range(0, 2).Select(counter => Task.Run(() =>
{
    foreach (Book book in titles.Where((_, i) => i % 2 == counter))
    {
        while (!shared.Return(book.Isbn, today).EndsWith("is not on loan"))
        {
            Interlocked.Increment(ref returns);
        }
    }
})));
Console.WriteLine($"returns: {returns}, loans left: {shared.Snapshot().Loans.Length}");
Console.WriteLine(shared.Lend(titles[0].Isbn, members[0], today));
Console.WriteLine(shared.Exchange(titles[0].Isbn, titles[1].Isbn, members[0], today));

// 4. The end: no more notices, the poster finishes, and then the mail room
shared.Close();
await posting;
ImmutableArray<Problem> problems = await mail.CloseAsync(TimeSpan.FromSeconds(5));
Console.WriteLine($"mails: {sent}, problems: {problems.Length}");

// 5. A computation over a snapshot, on all the processors; nobody has to wait for it
ImmutableArray<Book> catalog = shared.Snapshot().Books;
int[] closest = Similarity.Closest(catalog);
Console.WriteLine($"readers of {catalog[0].Title} may like {catalog[closest[0]].Title}");
Console.WriteLine($"readers of {catalog[1].Title} may like {catalog[closest[1]].Title}");
Console.WriteLine($"same as one after another: {closest.SequenceEqual(catalog.Select((_, i) => Similarity.ClosestTo(catalog, i)))}");
