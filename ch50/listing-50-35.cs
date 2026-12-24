// Listing 50.35: one task for each class
Loan[] loans =
[
    new("Dune", "Ana", new DateOnly(2027, 3, 1)),
    new("Emma", "Ion", new DateOnly(2027, 3, 20)),
    new("Kim", "Ana", new DateOnly(2027, 2, 20)),
];
var today = new DateOnly(2027, 3, 8);

var letters = Overdue.Find(loans, today).Select(loan => LetterText.For(loan, today));
new LetterRun(Console.Out).Send(letters);

public sealed record Loan(string Title, string Reader, DateOnly Due);

public sealed record Letter(string Receiver, string Text);

// Changes when the library changes its rules
public static class Overdue
{
    private const int GraceDays = 3;

    public static IEnumerable<Loan> Find(IEnumerable<Loan> loans, DateOnly today) =>
        loans.Where(loan => loan.Due.AddDays(GraceDays) < today).OrderBy(loan => loan.Due);
}

// Changes when somebody wants a friendlier letter
public static class LetterText
{
    public static Letter For(Loan loan, DateOnly today) =>
        new(loan.Reader, $"Please bring back {loan.Title}. It is {today.DayNumber - loan.Due.DayNumber} days late.");
}

// Changes when the letters go another way
public sealed class LetterRun(TextWriter output)
{
    public void Send(IEnumerable<Letter> letters)
    {
        foreach (Letter letter in letters)
        {
            output.WriteLine($"To {letter.Receiver}: {letter.Text}");
        }
    }
}
