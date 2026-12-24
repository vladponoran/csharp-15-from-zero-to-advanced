// Exercise 53.3: a year in the library, and three questions of the town council
#:project ../../ch53/Lectern/src/Lectern.Core
using System.Globalization;
using Lectern;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Desk desk = Year.Play();
Console.WriteLine($"{desk.History.Count} entries, {desk.Library.Copies.Count} copies, {desk.Library.Members.Count} members");

// Your answers come here.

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
