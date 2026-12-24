// Challenge 13 (solution): a small lending library
Library library = new Library(maxLoansPerMember: 2);
library.AddBook("B1", "Dune");
library.AddBook("B2", "Emma");
library.AddBook("B3", "Ulysses");
library.AddMember("M1", "Ana");
library.AddMember("M2", "Bogdan");

string[] requests = ["lend B1 M1", "lend B2 M1", "lend B3 M1", "lend B1 M2", "return B1", "lend B1 M2", "lend B9 M2", "return B3", "lend B2 M3"];
foreach (string request in requests)
{
    string[] parts = request.Split(' ');
    try
    {
        if (parts[0] == "lend")
        {
            library.Lend(parts[1], parts[2]);
        }
        else
        {
            library.Return(parts[1]);
        }
        Console.WriteLine($"{request,-11} ok");
    }
    catch (Exception e) when (e is InvalidOperationException or ArgumentException)
    {
        Console.WriteLine($"{request,-11} refused: {e.Message}");
    }
}
library.PrintReport();

class Book
{
    public readonly string Id;
    public readonly string Title;
    public Member? Borrower;                         // null while the book is on the shelf

    public Book(string id, string title)
    {
        Id = id;
        Title = title;
    }
}

class Member
{
    public readonly string Id;
    public readonly string Name;
    public int Loans;

    public Member(string id, string name)
    {
        Id = id;
        Name = name;
    }
}

class Library
{
    private readonly int maxLoansPerMember;
    private Book[] books = new Book[2];
    private int bookCount;
    private Member[] members = new Member[2];
    private int memberCount;

    public Library(int maxLoansPerMember)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxLoansPerMember);
        this.maxLoansPerMember = maxLoansPerMember;
    }

    public void AddBook(string id, string title)
    {
        if (bookCount == books.Length)
        {
            Array.Resize(ref books, books.Length * 2);
        }
        books[bookCount] = new Book(id, title);
        bookCount++;
    }

    public void AddMember(string id, string name)
    {
        if (memberCount == members.Length)
        {
            Array.Resize(ref members, members.Length * 2);
        }
        members[memberCount] = new Member(id, name);
        memberCount++;
    }

    public void Lend(string bookId, string memberId)
    {
        Book book = FindBook(bookId);               // every check comes before any change
        Member member = FindMember(memberId);
        if (book.Borrower is not null)
        {
            throw new InvalidOperationException($"{book.Title} is already lent to {book.Borrower.Name}.");
        }
        if (member.Loans == maxLoansPerMember)
        {
            throw new InvalidOperationException($"{member.Name} already has {member.Loans} books.");
        }
        book.Borrower = member;
        member.Loans++;
    }

    public void Return(string bookId)
    {
        Book book = FindBook(bookId);
        if (book.Borrower is null)
        {
            throw new InvalidOperationException($"{book.Title} is not lent.");
        }
        book.Borrower.Loans--;
        book.Borrower = null;
    }

    public void PrintReport()
    {
        Console.WriteLine("books:");
        for (int i = 0; i < bookCount; i++)
        {
            Book b = books[i];
            Console.WriteLine($"  {b.Id} {b.Title,-8} {(b.Borrower is null ? "on the shelf" : $"lent to {b.Borrower.Name}")}");
        }
        Console.WriteLine("members:");
        for (int i = 0; i < memberCount; i++)
        {
            Console.WriteLine($"  {members[i].Id} {members[i].Name,-7} {members[i].Loans} loan(s)");
        }
    }

    private Book FindBook(string id)
    {
        for (int i = 0; i < bookCount; i++)
        {
            if (books[i].Id == id)
            {
                return books[i];
            }
        }
        throw new ArgumentException($"There is no book {id}.", nameof(id));
    }

    private Member FindMember(string id)
    {
        for (int i = 0; i < memberCount; i++)
        {
            if (members[i].Id == id)
            {
                return members[i];
            }
        }
        throw new ArgumentException($"There is no member {id}.", nameof(id));
    }
}
