namespace Library;

public record LoanLine(string Reader, string Title, DateOnly Due, int DaysLeft)
{
    public override string ToString() =>
        DaysLeft < 0 ? $"{Reader}: {Title}, {-DaysLeft} days late" : $"{Reader}: {Title}, due in {DaysLeft} days";
}

public record CatalogOverview(int Books, int Pages, double AveragePages, Book Oldest, Book Longest);

public record AuthorShelf(string Author, int Books, int Pages, string Titles);

public record MemberCard(Member Member, int Loans, string Titles);

public record StockLine(string Isbn, string Title, string Status);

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

    // Five single values; five operators read the books, so a query is copied once, and a collection is not copied at all.
    public static CatalogOverview? Overview(IEnumerable<Book> books)
    {
        IReadOnlyList<Book> all = books.Materialize();
        if (all.Count == 0)
        {
            return null;
        }
        return new(all.Count, all.Sum(b => b.Pages), all.Average(b => b.Pages),
                   all.MinBy(b => b.Year)!, all.MaxBy(b => b.Pages)!);
    }

    // One shelf per author, whatever the case of the name; the authors with the most books first.
    public static IEnumerable<AuthorShelf> AuthorShelves(IEnumerable<Book> books) =>
        books.GroupBy(b => b.Author, StringComparer.OrdinalIgnoreCase)
             .Select(g => new AuthorShelf(g.Key, g.Count(), g.Sum(b => b.Pages),
                                          string.Join(", ", g.OrderBy(b => b.Year).Titles())))
             .OrderByDescending(s => s.Books)
             .ThenBy(s => s.Author, StringComparer.Ordinal);

    // Query syntax: group ... by ... into, then a query over the groups.
    public static IEnumerable<(int Decade, int Books)> Decades(IEnumerable<Book> books) =>
        from b in books
        group b by b.Year / 10 * 10 into decade
        orderby decade.Key
        select (decade.Key, decade.Count());

    // A group join: every member, with the loans that are theirs, including members with none.
    public static IEnumerable<MemberCard> MemberCards(IEnumerable<Member> members, LendingDesk desk) =>
        from m in members
        join l in desk.Loans() on m.Id equals l.Member.Id into theirs
        orderby m.Name
        select new MemberCard(m, theirs.Count(), string.Join(", ", theirs.Select(l => l.Book.Title).Order()));

    // Each fine with the running total of all the fines so far: Scan, the library's own operator.
    public static IEnumerable<(string Member, Money Fine, Money SoFar)> RunningFines(FineLedger ledger) =>
        ledger.Fines.Zip(ledger.Fines.Select(f => f.Fine).Scan(new Money(0m), (total, fine) => total + fine),
                         (f, total) => (f.Member.Name, f.Fine, total));

    // A full join of the catalog and the ISBNs scanned on the shelves. A stocktake records one moment,
    // so the result is a list, computed when the method is called.
    public static IReadOnlyList<StockLine> Stocktake(IEnumerable<Book> books, IEnumerable<string> scanned, LendingDesk desk)
    {
        HashSet<string> lent = desk.Loans().Select(l => l.Book.Isbn).ToHashSet();
        return books.FullJoin(scanned.Distinct(), b => b.Isbn, isbn => isbn, (book, isbn) =>
                book is null ? new StockLine(isbn!, "?", "not in the catalog")
                : isbn is not null ? new StockLine(book.Isbn, book.Title, "on the shelf")
                : new StockLine(book.Isbn, book.Title, lent.Contains(book.Isbn) ? "on loan" : "missing"))
            .ToList();
    }
}
