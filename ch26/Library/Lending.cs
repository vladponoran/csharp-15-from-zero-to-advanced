namespace Library;

public sealed class LendingDesk(KeyedStore<string, Book> books)
{
    private readonly Dictionary<string, Loan> active = [];                    // ISBN -> current loan
    private readonly Dictionary<string, Queue<Member>> waiting = [];          // ISBN -> readers in line
    private readonly PriorityQueue<Loan, DateOnly> dueDates = new();          // earliest due date first
    private readonly HashSet<int> warned = [];                                // members warned at least once
    private readonly Stack<string> history = new();                           // the latest event on top

    public bool WasWarned(Member member) => warned.Contains(member.Id);

    public string Lend(string isbn, Member member, DateOnly today)
    {
        if (books.Find(isbn) is not Book book)
        {
            return $"no book with the ISBN {isbn}";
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
        history.Push($"{loan.Member.Name} returned {loan.Book.Title}");
        if (waiting.TryGetValue(isbn, out Queue<Member>? line) && line.TryDequeue(out Member? next))
        {
            if (line.Count == 0)
            {
                waiting.Remove(isbn);                        // no empty queues left behind
            }
            return $"{loan.Book.Title} returned; {Start(loan.Book, next, today)}";
        }
        return $"{loan.Book.Title} returned";
    }

    public List<Loan> Overdue(DateOnly today)
    {
        var overdue = new List<Loan>();
        while (dueDates.TryPeek(out Loan? loan, out DateOnly due) && due < today)
        {
            dueDates.Dequeue();
            if (active.TryGetValue(loan.Book.Isbn, out Loan? current) && current == loan)
            {
                overdue.Add(loan);                           // still on loan: really overdue
                warned.Add(loan.Member.Id);
            }                                                // otherwise returned already: skipped
        }
        return overdue;
    }

    public List<string> LatestEvents(int count)
    {
        var events = new List<string>();
        foreach (string entry in history)                    // a Stack is walked from the top
        {
            if (events.Count == count)
            {
                break;
            }
            events.Add(entry);
        }
        return events;
    }

    private string Start(Book book, Member member, DateOnly today)
    {
        var loan = new Loan(book, member, today.AddDays(21));
        active.Add(book.Isbn, loan);
        dueDates.Enqueue(loan, loan.Due);
        history.Push($"{member.Name} borrowed {book.Title}");
        return $"lent: {loan}";
    }
}
