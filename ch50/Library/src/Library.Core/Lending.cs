using System.Collections.Frozen;
using System.Collections.Immutable;
using System.ComponentModel;

namespace Library;

public sealed partial class LendingDesk
{
    private readonly KeyedStore<string, Book> books;
    private readonly FrozenSet<string> referenceOnly;
    private readonly Func<int, Money> finePolicy;                             // days late -> fine, a pure function
    private readonly Func<DateOnly, DateOnly>? dueDay;                        // moves a due date to a day on which the library is open
    private readonly Dictionary<string, Loan> active = [];                    // ISBN -> current loan
    private readonly Dictionary<string, Queue<Member>> waiting = [];          // ISBN -> readers in line
    private readonly PriorityQueue<Loan, DateOnly> dueDates = new();          // earliest due date first
    private readonly HashSet<int> warned = [];                                // members warned at least once
    private readonly List<Exception> failures = [];                           // what the listeners threw

    public LendingDesk(
        KeyedStore<string, Book> books, FrozenSet<string> referenceOnly, Func<int, Money> finePolicy, Func<DateOnly, DateOnly>? dueDay = null)
    {
        (this.books, this.referenceOnly, this.finePolicy, this.dueDay) = (books, referenceOnly, finePolicy, dueDay);
        books.Removing += KeepBooksOnLoan;                                    // the store now knows the desk, and keeps it alive
    }

    private void KeepBooksOnLoan(object? sender, RemovingEventArgs<Book> e)
    {
        if (active.TryGetValue(e.Item.Isbn, out Loan? loan))
        {
            e.Cancel = true;
            e.Reason = $"it is on loan to {loan.Member.Name}";
        }
    }

    public ImmutableStack<string> History { get; private set; } = [];         // safe to hand out as it is

    // Before a loan starts: any listener may refuse it.
    public event EventHandler<LendingEventArgs>? Lending;

    // After something happened: listeners are told, and one that fails does not stop the others.
    public event EventHandler<DeskEventArgs>? Activity;

    public int FailedListeners => failures.Count;

    // Every failure of a listener so far, in one exception that the desk never throws; null if there is none.
    public AggregateException? ListenerFailures =>
        failures.Count == 0 ? null : new AggregateException("Some listeners failed.", failures);

    public bool WasWarned(Member member) => warned.Contains(member.Id);

    public ImmutableArray<Member> Waiting(string isbn) =>
        waiting.TryGetValue(isbn, out Queue<Member>? line) ? [.. line] : [];  // a copy of the line

    public IEnumerable<Loan> Loans()                                            // read while it is walked
    {
        foreach (Loan loan in active.Values)
        {
            yield return loan;
        }
    }

    public IEnumerable<Loan> LoansWhere(Func<Loan, bool> condition) => Loans().Where(condition);

    // Every reader in every line, numbered: two from clauses walk the lines and the readers in each.
    public IEnumerable<(string Title, Member Member, int Position)> WaitingLines() =>
        from line in waiting
        let title = books.Find(line.Key) is Book book ? book.Title : line.Key
        from reader in line.Value.Select((member, index) => (Member: member, Position: index + 1))
        select (title, reader.Member, reader.Position);

    public string Lend(string isbn, Member member, DateOnly today)
    {
        CheckState();                                                         // only in Debug builds
        if (books.Find(isbn) is not Book book)
        {
            return $"no book with the ISBN {isbn}";
        }
        if (referenceOnly.Contains(isbn))
        {
            return $"{book.Title} is for reference only";
        }
        var request = new LendingEventArgs(book, member);
        Lending?.Invoke(this, request);
        if (request.Cancel)
        {
            return $"{member.Name} may not borrow {book.Title}: {request.Reason ?? "refused"}";
        }
        if (active.TryGetValue(isbn, out Loan? current))
        {
            if (!waiting.TryGetValue(isbn, out Queue<Member>? line))
            {
                line = new Queue<Member>();
                waiting.Add(isbn, line);
            }
            line.Enqueue(member);
            return $"{book.Title} is on loan to {current.Member.Name}; {member.Name} is number {line.Count} in line";
        }
        return Start(book, member, today);
    }

    public string Return(string isbn, DateOnly today)
    {
        CheckState();
        if (!active.Remove(isbn, out Loan? loan))
        {
            return $"{isbn} is not on loan";
        }
        History = History.Push($"{loan.Member.Name} returned {loan.Book.Title}");
        int daysLate = today.DayNumber - loan.Due.DayNumber;
        if (daysLate > 0)
        {
            Money fine = finePolicy(daysLate);
            if (fine.Amount > 0)
            {
                Report(new DeskEventArgs(DeskEventKind.Fine, loan.Member, $"{loan.Member.Name} owes {fine} for {daysLate} days late", fine));
            }
        }
        if (waiting.TryGetValue(isbn, out Queue<Member>? line) && line.TryDequeue(out Member? next))
        {
            if (line.Count == 0)
            {
                waiting.Remove(isbn);
            }
            return $"{loan.Book.Title} returned; {Start(loan.Book, next, today)}";
        }
        return $"{loan.Book.Title} returned";
    }

    public ImmutableArray<Loan> Overdue(DateOnly today)
    {
        CheckState();
        var overdue = ImmutableArray.CreateBuilder<Loan>();
        while (dueDates.TryPeek(out Loan? loan, out DateOnly due) && due < today)
        {
            dueDates.Dequeue();
            if (active.TryGetValue(loan.Book.Isbn, out Loan? current) && current == loan)
            {
                overdue.Add(loan);
                warned.Add(loan.Member.Id);
                Report(new DeskEventArgs(DeskEventKind.Reminder, loan.Member, $"reminder to {loan.Member.Name}: {loan.Book.Title} was due {loan.Due:yyyy-MM-dd}"));
            }
        }
        return overdue.DrainToImmutable();                   // no copy when Count equals Capacity
    }

    private string Start(Book book, Member member, DateOnly today)
    {
        DateOnly due = today.AddDays(Rules.LoanDays(book, warned.Contains(member.Id)));
        var loan = new Loan(book, member, dueDay?.Invoke(due) ?? due);
        active.Add(book.Isbn, loan);
        dueDates.Enqueue(loan, loan.Due);
        History = History.Push($"{member.Name} borrowed {book.Title}");
        Report(new DeskEventArgs(DeskEventKind.Lent, member, $"{member.Name} borrowed {book.Title}"));
        return $"lent: {loan}";
    }

    private void Report(DeskEventArgs e)
    {
        EventHandler<DeskEventArgs>? handlers = Activity;                         // read the field once
        if (handlers is null)
        {
            return;
        }
        foreach (Delegate d in handlers.GetInvocationList())
        {
            try
            {
                ((EventHandler<DeskEventArgs>)d)(this, e);
            }
            catch (Exception failure)
            {
                failures.Add(failure);                                           // the desk goes on
            }
        }
    }
}

public enum DeskEventKind { Lent, Reminder, Fine }

public sealed class DeskEventArgs(DeskEventKind kind, Member member, string message, Money fine = default) : EventArgs
{
    public DeskEventKind Kind { get; } = kind;
    public Member Member { get; } = member;
    public string Message { get; } = message;
    public Money Fine { get; } = fine;
}

public sealed class LendingEventArgs(Book book, Member member) : CancelEventArgs
{
    public Book Book { get; } = book;
    public Member Member { get; } = member;
    public string? Reason { get; set; }                                          // why a listener said no
}
