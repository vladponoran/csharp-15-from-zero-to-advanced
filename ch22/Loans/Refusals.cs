// Refusals.cs: every reason why the library can say no, as one union
public sealed record NoSuchMember(int Id);
public sealed record NoSuchBook(string Isbn);
public sealed record MemberBlocked(Member Member);
public sealed record AlreadyOnLoan(Book Book, DateOnly DueBack);
public sealed record LimitReached(Member Member);
public sealed record NotOnLoan(Book Book);

public union Refusal(
    NoSuchMember, NoSuchBook, MemberBlocked, AlreadyOnLoan, LimitReached, NotOnLoan)
{
    public string Message => this switch
    {
        NoSuchMember m => $"there is no member {m.Id}",
        NoSuchBook b => $"there is no book {b.Isbn}",
        MemberBlocked b => $"{b.Member.Name} is blocked",
        AlreadyOnLoan l => $"\"{l.Book.Title}\" is on loan until {l.DueBack:yyyy-MM-dd}",
        LimitReached l => $"{l.Member.Name} already has {l.Member.MaxLoans} books",
        NotOnLoan n => $"\"{n.Book.Title}\" is not on loan",
        null => "no reason given",
    };
}
