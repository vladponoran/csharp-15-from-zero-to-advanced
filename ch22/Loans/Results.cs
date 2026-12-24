// Results.cs: success or failure, as unions whose failure case is itself a union
public interface IResult
{
    bool Succeeded { get; }
    string Describe();
}

public union CheckoutResult(Loan, Refusal) : IResult
{
    public bool Succeeded => this is Loan;

    public string Describe() => this switch
    {
        Loan loan =>
            $"OK    {loan.Member.Name} borrows \"{loan.Book.Title}\" until {loan.Due:yyyy-MM-dd}",
        Refusal refusal => $"NO    {refusal.Message}",
        null => "NO    (empty result)",
    };
}

public union ReturnResult(Returned, Refusal) : IResult
{
    public bool Succeeded => this is Returned;

    public string Describe() => this switch
    {
        Returned r when r.DaysLate == 0 => $"OK    \"{r.Loan.Book.Title}\" returned on time",
        Returned r =>
            $"OK    \"{r.Loan.Book.Title}\" returned {r.DaysLate} days late, fine {r.Fine:F2}",
        Refusal refusal => $"NO    {refusal.Message}",
        null => "NO    (empty result)",
    };
}
