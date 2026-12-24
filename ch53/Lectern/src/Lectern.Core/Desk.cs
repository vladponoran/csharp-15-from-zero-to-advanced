using System.Collections.Immutable;

namespace Lectern;

// One decision that was accepted: when, and everything that happened with it.
public sealed record Entry(DateTimeOffset At, ImmutableArray<Event> Events);

// Where the entries are kept. The core does not know whether this is a file.
public interface IEventStore
{
    IReadOnlyList<Entry> Entries { get; }
    void Append(Entry entry);
}

// The library at work: decides, writes down, and only then changes. One caller at a time.
public sealed class Desk
{
    private readonly IEventStore store;
    private readonly Rulebook rules;
    private readonly TimeProvider clock;

    private Desk(IEventStore store, Rulebook rules, TimeProvider clock, Library library) =>
        (this.store, this.rules, this.clock, Library) = (store, rules, clock, library);

    public Library Library { get; private set; }

    public IReadOnlyList<Entry> History => store.Entries;

    public DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    // The library of today is the result of everything that has ever happened.
    public static Result<Desk> Open(IEventStore store, Rulebook rules, TimeProvider clock)
    {
        Library library = Library.Empty;
        foreach ((int index, Entry entry) in store.Entries.Index())
        {
            try
            {
                library = library.Apply(entry.Events);
            }
            catch (Exception e) when (e is KeyNotFoundException or ArgumentException or InvalidOperationException)
            {
                return new Problem($"entry {index + 1} does not fit to the entries before it: {e.Message}");
            }
        }
        return new Desk(store, rules, clock, library);
    }

    public Decision Handle(Command command)
    {
        Decision decision = rules.Decide(Library, command, Today);
        if (decision is Accepted { Events: [_, ..] events })
        {
            Library next = Library.Apply(events);                               // an event that cannot be applied must not get into the file
            DateTimeOffset now = clock.GetUtcNow();
            store.Append(new Entry(now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond)), events));      // if this fails, nothing has happened
            Library = next;
        }
        return decision;
    }
}
