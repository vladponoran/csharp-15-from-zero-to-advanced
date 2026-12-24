using System.Collections.Frozen;
using System.Collections.Immutable;

namespace Library;

public sealed class LendingDesk(
    KeyedStore<string, Book> books,
    FrozenSet<string> referenceOnly,
    Func<int, Money> finePolicy,                                              // days late -> fine
    Action<string>? notify = null)                                            // whoever wants to know
{
    private readonly Dictionary<string, Loan> active = [];                    // ISBN -> current loan
    private readonly Dictionary<string, Queue<Member>> waiting = [];          // ISBN -> readers in line
    private readonly PriorityQueue<Loan, DateOnly> dueDates = new();          // earliest due date first
    private readonly HashSet<int> warned = [];                                // members warned at least once

    public ImmutableStack<string> History { get; private set; } = [];         // safe to hand out as it is

    public Action<string>? Notify { get; set; } = notify;                     // may be combined with +=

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

    public IEnumerable<Loan> LoansWhere(Func<Loan, bool> condition) => Loans().Matching(condition);

    public IEnumerable<(string Title, Member Member, int Position)> WaitingLines()
    {
        foreach (var (isbn, line) in waiting)
        {
            string title = books.Find(isbn) is Book book ? book.Title : isbn;
            int position = 0;
            foreach (Member member in line)
            {
                yield return (title, member, ++position);
            }
        }
    }

    public string Lend(string isbn, Member member, DateOnly today)
    {
        if (books.Find(isbn) is not Book book)
        {
            return $"no book with the ISBN {isbn}";
        }
        if (referenceOnly.Contains(isbn))
        {
            return $"{book.Title} is for reference only";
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
        if (!active.Remove(isbn, out Loan? loan))
        {
            return $"{isbn} is not on loan";
        }
        History = History.Push($"{loan.Member.Name} returned {loan.Book.Title}");
        int daysLate = today.DayNumber - loan.Due.DayNumber;
        if (daysLate > 0)
        {
            Money fine = finePolicy(daysLate);
            Notify?.Invoke($"{loan.Member.Name} owes {fine} for {daysLate} days late");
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
        var overdue = ImmutableArray.CreateBuilder<Loan>();
        while (dueDates.TryPeek(out Loan? loan, out DateOnly due) && due < today)
        {
            dueDates.Dequeue();
            if (active.TryGetValue(loan.Book.Isbn, out Loan? current) && current == loan)
            {
                overdue.Add(loan);
                warned.Add(loan.Member.Id);
                Notify?.Invoke($"reminder to {loan.Member.Name}: {loan.Book.Title} was due {loan.Due:yyyy-MM-dd}");
            }
        }
        return overdue.DrainToImmutable();                   // no copy when Count equals Capacity
    }

    private string Start(Book book, Member member, DateOnly today)
    {
        var loan = new Loan(book, member, today.AddDays(21));
        active.Add(book.Isbn, loan);
        dueDates.Enqueue(loan, loan.Due);
        History = History.Push($"{member.Name} borrowed {book.Title}");
        Notify?.Invoke($"{member.Name} borrowed {book.Title}");
        return $"lent: {loan}";
    }
}
