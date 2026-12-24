// Model.cs: the members, the books and the loans of a small library
public sealed record Member(int Id, string Name, int MaxLoans)
{
    public bool Blocked { get; init; }
}

public sealed record Book(string Isbn, string Title);

public sealed record Loan(Member Member, Book Book, DateOnly Due);

public sealed record Returned(Loan Loan, int DaysLate, decimal Fine);
