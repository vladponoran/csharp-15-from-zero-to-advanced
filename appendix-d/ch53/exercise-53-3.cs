// Exercise 53.3 (solution): a year in the library, and three questions of the town council
#:project ../../ch53/Lectern/src/Lectern.Core
using System.Globalization;
using Lectern;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Desk desk = Year.Play();
Console.WriteLine($"{desk.History.Count} entries, {desk.Library.Copies.Count} copies, {desk.Library.Members.Count} members");

// One list with all the events and their days: from here on, every question is ordinary LINQ.
(DateOnly Day, Event Happened)[] events =
    [.. desk.History.SelectMany(entry => entry.Events.Select(happened => (DateOnly.FromDateTime(entry.At.UtcDateTime), happened)))];

// 1. How many loans were there in each month?
Console.WriteLine("\nloans in each month");
foreach ((int month, int count) in events.Where(e => e.Happened is CopyLent).CountBy(e => e.Day.Month))
{
    Console.WriteLine($"  {new DateOnly(2027, month, 1):MMM} {count,3} {new string('*', count / 2)}");
}

// 2. How long does a loan really last? For each copy, loans and returns alternate, so the first return belongs to the first loan.
Console.WriteLine("\naverage days until the return");
var loans =
    from e in events
    where e.Happened is CopyLent or CopyReturned
    group e by e.Happened is CopyLent lent ? lent.Copy : ((CopyReturned)e.Happened).Copy into copy
    let title = desk.Library.Titles[desk.Library.Copies[copy.Key].Ean]
    from loan in copy.Where(e => e.Happened is CopyLent).Zip(copy.Where(e => e.Happened is CopyReturned))
    select (Type: title.GetType().Name, Days: loan.Second.Day.DayNumber - loan.First.Day.DayNumber);
foreach (var type in loans.GroupBy(loan => loan.Type).OrderBy(type => type.Key))
{
    Console.WriteLine($"  {type.Key}: {type.Average(loan => loan.Days):0.0} days, {type.Count()} loans");
}

// 3. How much was charged in fees, and how much of it is not paid yet?
decimal charged = events.Select(e => e.Happened).OfType<FeeCharged>().Sum(fee => fee.Amount.Amount);
decimal open = desk.Library.Members.Values.Sum(member => member.Owes.Amount);
Console.WriteLine($"\nfees: {charged:0.00}, not paid: {open:0.00}");
Console.WriteLine($"members who owe too much to borrow anything: {desk.Library.Members.Values.Count(member => member.Owes.Amount > 5)} of {desk.Library.Members.Count}");

internal static class Year
{
    // Random, but the same every time: twelve titles, twenty members, and a year with some 40 loans a month.
    public static Desk Play()
    {
        var random = new Random(2027);
        var clock = new MovingClock();
        var desk = (Desk)Desk.Open(new NoFile(), new Rulebook(new Policy()), clock).Value!;
        for (int i = 1; i <= 12; i++)
        {
            Ean ean = Number(i);
            desk.Handle(new AddTitle(i % 3 == 0 ? new Game(ean, $"Game {i}", 2020, 2, 4) : new Book(ean, $"Book {i}", 1990 + i, $"Author {i % 4}", 100 + 40 * i)));
            desk.Handle(new AddCopy(ean));
            desk.Handle(new AddCopy(ean));
        }
        for (int i = 1; i <= 20; i++)
        {
            desk.Handle(new Join($"Member {i}", i % 4 == 0 ? MemberKind.Child : MemberKind.Adult));
        }
        for (; clock.Days < 365; clock.Days++)
        {
            int visits = clock.Today.Month is 7 or 8 ? 1 : 3;                   // many people are on holiday
            for (int visit = 0; visit < visits; visit++)
            {
                desk.Handle(new Lend(new CopyId(random.Next(1, 25)), new MemberId(random.Next(1, 21))));
                desk.Handle(new Return(new CopyId(random.Next(1, 25))));
            }
        }
        return desk;
    }

    private static Ean Number(int i)
    {
        string digits = $"29{i:0000000000}";
        int sum = digits.Select((c, position) => (c - '0') * (position % 2 == 0 ? 1 : 3)).Sum();
        return (Ean)Ean.Parse($"{digits}{(10 - sum % 10) % 10}").Value!;
    }
}

internal sealed class NoFile : IEventStore
{
    private readonly List<Entry> entries = [];
    public IReadOnlyList<Entry> Entries => entries;
    public void Append(Entry entry) => entries.Add(entry);
}

internal sealed class MovingClock : TimeProvider
{
    public int Days { get; set; }
    public DateOnly Today => DateOnly.FromDateTime(GetUtcNow().DateTime);
    public override DateTimeOffset GetUtcNow() => new DateTimeOffset(2027, 1, 1, 9, 0, 0, TimeSpan.Zero).AddDays(Days);
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
