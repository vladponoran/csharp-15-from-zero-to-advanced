// Library.cs: checkouts and returns that report refusals as values, not exceptions
public sealed class Library
{
    public const int LoanDays = 21;
    public const decimal FinePerDay = 0.25m;

    private readonly Member[] members;
    private readonly Book[] books;
    private readonly Loan?[] loans;          // one slot per book: the loan of that book, or null

    public Library(Member[] members, Book[] books)
    {
        this.members = members;
        this.books = books;
        loans = new Loan?[books.Length];
    }

    public CheckoutResult Checkout(int memberId, string isbn, DateOnly today)
    {
        Member? member = FindMember(memberId);
        // Conversions do not chain: each refusal becomes a Refusal first
        if (member is null) return (Refusal)new NoSuchMember(memberId);
        int index = FindBook(isbn);
        if (index < 0) return (Refusal)new NoSuchBook(isbn);
        if (member.Blocked) return (Refusal)new MemberBlocked(member);
        if (loans[index] is Loan current)
            return (Refusal)new AlreadyOnLoan(current.Book, current.Due);
        if (CountLoans(member) >= member.MaxLoans) return (Refusal)new LimitReached(member);

        Loan loan = new Loan(member, books[index], today.AddDays(LoanDays));
        loans[index] = loan;
        return loan;                         // a Loan converts to CheckoutResult
    }

    public ReturnResult Return(string isbn, DateOnly today)
    {
        int index = FindBook(isbn);
        if (index < 0) return (Refusal)new NoSuchBook(isbn);
        if (loans[index] is not Loan loan) return (Refusal)new NotOnLoan(books[index]);

        loans[index] = null;
        int daysLate = Math.Max(0, today.DayNumber - loan.Due.DayNumber);
        return new Returned(loan, daysLate, daysLate * FinePerDay);
    }

    public int CountLoans(Member member)
    {
        int count = 0;
        foreach (Loan? loan in loans)
        {
            if (loan is not null && loan.Member.Id == member.Id) count++;
        }
        return count;
    }

    private Member? FindMember(int id)
    {
        foreach (Member member in members)
        {
            if (member.Id == id) return member;
        }
        return null;
    }

    private int FindBook(string isbn)
    {
        for (int i = 0; i < books.Length; i++)
        {
            if (books[i].Isbn == isbn) return i;
        }
        return -1;
    }
}
