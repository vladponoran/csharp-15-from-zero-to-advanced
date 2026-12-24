namespace Library;

public record LoanLine(string Reader, string Title, DateOnly Due, int DaysLeft)
{
    public override string ToString() =>
        DaysLeft < 0 ? $"{Reader}: {Title}, {-DaysLeft} days late" : $"{Reader}: {Title}, due in {DaysLeft} days";
}

// Read-only views of the library, written as queries: none of them changes anything.
public static class Reports
{
    // Query syntax: let names the days left once, and orderby uses it before select.
    public static IEnumerable<LoanLine> DueWithin(LendingDesk desk, DateOnly today, int days) =>
        from loan in desk.Loans()
        let left = loan.Due.DayNumber - today.DayNumber
        where left <= days
        orderby left, loan.Member.Name
        select new LoanLine(loan.Member.Name, loan.Book.Title, loan.Due, left);

    // Method syntax: the index overload of Select numbers the lines of the shelf list.
    public static IEnumerable<string> ShelfList(IEnumerable<Book> books) =>
        books.InShelfOrder().Select((b, i) => $"{i + 1,2}. {b.Author,-8} {b.Year}  {b.Title}");

    // A pure function turned into a table: one row per number of days.
    public static IEnumerable<(int Days, Money Fine)> FineTable(Func<int, Money> policy, IEnumerable<int> days) =>
        days.Select(d => (d, policy(d)));
}
