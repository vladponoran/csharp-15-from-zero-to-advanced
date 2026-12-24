namespace LoanDesk;

// ILoanable is listed again, so that LoanDays below implements ILoanable.LoanDays (section 18.1).
public class Book(string id, string title, string author) : LoanItem(id, title), ILoanable
{
    public string Author { get; } = author;
    public int LoanDays => 21;
}
