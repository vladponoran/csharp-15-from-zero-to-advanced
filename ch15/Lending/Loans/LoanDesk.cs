// Listing 15.32: Loans/LoanDesk.cs, a class that uses the other namespaces
namespace Lending.Loans;

public class LoanDesk
{
    public int LoansMade { get; private set; }

    public string Lend(Book book, Member member, int today)
    {
        if (book.IsOnLoan)
        {
            return $"refused: '{book.Title}' is already on loan";
        }
        if (member.LoanCount >= LoanRules.MaxLoansPerMember)
        {
            return $"refused: {member.Name} already has {LoanRules.MaxLoansPerMember} books";
        }
        book.IsOnLoan = true;
        member.LoanCount++;
        LoansMade++;
        return $"#{book.Id} '{book.Title}' to {member.Name}, due on day {LoanRules.DueDay(today)}";
    }
}
