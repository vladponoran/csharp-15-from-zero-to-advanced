using Microsoft.Extensions.Time.Testing;

namespace Lectern.Tests;

// A store without a file.
internal sealed class MemoryStore : IEventStore
{
    private readonly List<Entry> entries = [];

    public bool IsFull { get; set; }                                            // then nothing more can be written

    public IReadOnlyList<Entry> Entries => entries;

    public void Append(Entry entry)
    {
        if (IsFull)
        {
            throw new IOException("the disk is full");
        }
        entries.Add(entry);
    }
}

// Every test tells a story. It begins on 1 March 2027 with three titles, four copies and three members.
internal sealed class Story
{
    public static readonly Ean DuneNumber = Number("9780441013593"), EmmaNumber = Number("9780141439587"), HarborNumber = Number("2000000000015");
    public static readonly CopyId Dune1 = new(1), Dune2 = new(2), Emma = new(3), Harbor = new(4);
    public static readonly MemberId Ana = new(1), Ion = new(2), Mia = new(3);                   // Mia is a child
    public static readonly DateOnly FirstDay = new(2027, 3, 1);

    private readonly FakeTimeProvider clock = new(new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero));

    public Story(Policy? policy = null)
    {
        Policy = policy ?? new Policy();
        Desk = Reopen();
        Given(
            new AddTitle(new Book(DuneNumber, "Dune", 1965, "Frank Herbert", 412)),
            new AddTitle(new Book(EmmaNumber, "Emma", 1815, "Jane Austen", 474)),
            new AddTitle(new Game(HarborNumber, "Harbor Master", 2024, 2, 4)),
            new AddCopy(DuneNumber), new AddCopy(DuneNumber), new AddCopy(EmmaNumber), new AddCopy(HarborNumber),
            new Join("Ana Radu", MemberKind.Adult), new Join("Ion Pop", MemberKind.Adult), new Join("Mia Șerban", MemberKind.Child));
    }

    public Policy Policy { get; }
    public MemoryStore Store { get; } = new();
    public Desk Desk { get; }
    public Library Library => Desk.Library;

    // What has happened before the interesting part. It has to work, or the story makes no sense.
    public Story Given(params Command[] commands)
    {
        foreach (Command command in commands)
        {
            Assert.IsType<Accepted>(When(command).Value);
        }
        return this;
    }

    public Story After(int days)
    {
        clock.Advance(TimeSpan.FromDays(days));
        return this;
    }

    public Decision When(Command command) => Desk.Handle(command);

    public Desk Reopen(Policy? policy = null) =>
        Assert.IsType<Desk>(Desk.Open(Store, new Rulebook(policy ?? Policy), clock).Value);

    public static DateOnly Day(int days) => FirstDay.AddDays(days);

    private static Ean Number(string digits) => (Ean)Ean.Parse(digits).Value!;
}

internal static class DecisionChecks
{
    extension(Decision decision)
    {
        // Exactly these events, in this order.
        public void Brings(params Event[] expected) => Assert.Equal(expected, Assert.IsType<Accepted>(decision.Value).Events);

        public void IsRefused(Refusal expected) => Assert.Equal(expected, decision.Value);
    }
}
