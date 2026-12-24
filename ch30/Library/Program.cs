using System.Globalization;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var books = new KeyedStore<string, Book>();
Book[] arrivals =
[
    new("978-0441013593", "Dune", "Herbert", 1965, 412),
    new("978-0141439587", "Emma", "Austen", 1815, 474),
    new("978-0061054884", "The Dispossessed", "Le Guin", 1974, 387),
    new("978-0140449136", "Persuasion", "Austen", 1817, 249),
    new("978-0141439518", "Pride and Prejudice", "Austen", 1813, 480),
    new("978-0441478125", "The Left Hand of Darkness", "Le Guin", 1969, 304),
    new("978-0198611868", "Oxford Dictionary", "Oxford", 1989, 1820),
];
foreach (Book book in arrivals)
{
    books.Add(book);
}

// 1. Conditions combined from small named pieces.
Func<Book, bool> classic = b => b.Year < 1900;
Func<Book, bool> isShort = b => b.Pages < 400;
Func<Book, bool> reference = b => b.Author == "Oxford";
Console.WriteLine($"short classics:        {string.Join(", ", books.Matching(classic.And(isShort)).Titles())}");
Console.WriteLine($"modern, not reference: {string.Join(", ", books.Matching(Functions.Not(classic.Or(reference))).Titles())}");
Func<Book, string> title = b => b.Title;
Func<Book, string> label = title.Then(t => t.ToUpperInvariant());
Console.WriteLine($"labels: {string.Join(", ", books.Matching(isShort).Map(label))}");

// 2. A fine policy composed from pure pieces, and checked before it is used.
Func<int, Money> policy = Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m);
Func<int, Money> withFee = policy.Plus(Fines.Flat(1m));
int[] samples = [0, 3, 9, 58];
foreach (int days in samples)
{
    Console.WriteLine($"{days,2} days late: {policy(days)}, with a handling fee: {withFee(days)}");
}

// 3. The desk raises events; listeners come and go.
var desk = new LendingDesk(books, ["978-0198611868"], policy);
var ledger = new FineLedger(limit: 5m);
Action detachLedger = ledger.Attach(desk);
EventHandler<DeskEventArgs> screen = (sender, e) => Console.WriteLine($"  [screen] {e.Message}");
desk.Activity += screen;
desk.Activity += (sender, e) =>
{
    if (e.Kind == DeskEventKind.Fine)
    {
        throw new InvalidOperationException("the mail server is down");   // a broken listener
    }
};

Member ana = new(7, "Ana"), ion = new(8, "Ion"), maria = new(9, "Maria");
var today = new DateOnly(2027, 1, 4);
desk.Lend("978-0441013593", ana, today);
desk.Lend("978-0140449136", ion, today.AddDays(1));
desk.Lend("978-0141439587", maria, today.AddDays(2));
desk.Overdue(today.AddDays(30));
desk.Return("978-0441013593", today.AddDays(30));                 // 9 days late
desk.Return("978-0140449136", today.AddDays(80));                 // 58 days late
Console.WriteLine($"Ana owes {ledger.Owes(ana)}, Ion owes {ledger.Owes(ion)}; listeners that failed: {desk.FailedListeners}");

Console.WriteLine(desk.Lend("978-0061054884", ion, today.AddDays(80)));   // refused by the ledger
ledger.Pay(ion);
Console.WriteLine(desk.Lend("978-0061054884", ion, today.AddDays(81)));

desk.Activity -= screen;                                           // the screen is closed: unsubscribe
detachLedger();
Console.WriteLine(desk.Lend("978-0441013593", ana, today.AddDays(82)));
Console.WriteLine($"the last entry of the history: {desk.History.Peek()}");
