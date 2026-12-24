using System.Collections.Frozen;

namespace Library;

// The library's rules, written as switch expressions: each arm is one line of the rule book.
public static class Rules
{
    // Patterns compare strings ordinally; a set with a comparer answers "whatever the case" in a when clause.
    private static readonly FrozenSet<string> scienceFiction =
        new[] { "Herbert", "Le Guin", "Asimov" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    // Where a publication goes: type, property and positional patterns, from the most specific to the most general.
    // Publication is closed, so the arms for Book and Magazine cover it: no discard.
    public static string Shelf(Publication item) => item switch
    {
        Book { Pages: > 1000 } => "reference",
        Book(_, _, var author, < 1900, _) => $"classics, {author}",
        Book { Author: var author } when scienceFiction.Contains(author) => "science fiction",
        Book => "general",
        Magazine { Issue: 1 } => "first issues",
        Magazine => "periodicals",
    };

    // How many days a loan lasts: a decision on two values, written as a tuple.
    public static int LoanDays(Publication item, bool warned) => (item, warned) switch
    {
        (Book { Pages: > 800 }, _) => 28,
        (Book, false) => 21,
        (Book, true) => 14,
        (Magazine, _) => 7,
    };

    // How urgent a loan is today: the loan and the days left, tested together.
    public static string Urgency(Loan loan, DateOnly today) => (loan, loan.Due.DayNumber - today.DayNumber) switch
    {
        (_, < 0) => "overdue",
        (_, 0) => "due today",
        ({ Book.Pages: > 400 }, <= 7) => "due soon, and it is a long book",
        (_, <= 3) => "due soon",
        _ => "on time",
    };
}
