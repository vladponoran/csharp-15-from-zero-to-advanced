using System.Collections.Immutable;
using System.Threading.Channels;

namespace Library;

// One lending desk for several counters: lets one thread at a time use the desk and its store.
// The desk itself knows nothing about threads. Nobody else may keep a reference to the two objects.
public sealed class SharedDesk
{
    private readonly Lock gate = new();                                       // protects desk, books and everything inside
    private readonly LendingDesk desk;
    private readonly KeyedStore<string, Book> books;
    private readonly Channel<DeskEventArgs> notices = Channel.CreateUnbounded<DeskEventArgs>();

    public SharedDesk(KeyedStore<string, Book> books, Func<KeyedStore<string, Book>, LendingDesk> open)
    {
        this.books = books;
        desk = open(books);
        desk.Activity += (_, e) =>                                            // called inside the lock: only puts the notice aside
        {
            if (!notices.Writer.TryWrite(e))
            {
                throw new InvalidOperationException("the desk is closed");    // the desk records it as a failed listener
            }
        };
    }

    public string Lend(string isbn, Member member, DateOnly today)
    {
        lock (gate)
        {
            return desk.Lend(isbn, member, today);
        }
    }

    public string Return(string isbn, DateOnly today)
    {
        lock (gate)
        {
            return desk.Return(isbn, today);
        }
    }

    // Two steps that belong together: nobody can borrow the second book in between.
    public string Exchange(string returned, string wanted, Member member, DateOnly today)
    {
        lock (gate)
        {
            return $"{desk.Return(returned, today)}; {desk.Lend(wanted, member, today)}";
        }
    }

    public Result<Book> Add(Book book)
    {
        lock (gate)
        {
            return books.Add(book);
        }
    }

    // Many books, one lock: a counter waits for the whole batch, but only once. Returns what could not be added.
    public ImmutableArray<Problem> AddRange(IReadOnlyCollection<Book> batch)
    {
        lock (gate)
        {
            return [.. batch.Select(books.Add).Select(result => result.Value).OfType<Problem>()];
        }
    }

    // A copy, made while nobody changes anything. Handing out desk.Loans() would be a mistake: it reads later, without the lock.
    public DeskState Snapshot()
    {
        lock (gate)
        {
            return new([.. books], [.. desk.Loans()], [.. desk.WaitingLines()], desk.FailedListeners);
        }
    }

    // The notices in the order in which things happened. Waits without a thread, and ends after Close.
    public ChannelReader<DeskEventArgs> Notices => notices.Reader;

    public void Close() => notices.Writer.TryComplete();
}

public sealed record DeskState(
    ImmutableArray<Book> Books,
    ImmutableArray<Loan> Loans,
    ImmutableArray<(string Title, Member Member, int Position)> Waiting,
    int FailedListeners);
