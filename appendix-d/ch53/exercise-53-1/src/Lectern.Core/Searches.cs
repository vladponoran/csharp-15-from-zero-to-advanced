using System.Collections.Immutable;
using System.Globalization;

namespace Lectern;

public sealed record Hit(Title Title, int Copies, int OnShelf, DateOnly? NextBack);

public sealed record LateLoan(Member Member, Title Title, CopyId Copy, int Days);

// What a member is told at the desk: the loans, what is ready behind the desk, and the place in each line.
public sealed record Account(
    Member Member,
    ImmutableArray<(Title Title, CopyId Copy, DateOnly Due)> Loans,
    ImmutableArray<(Title Title, CopyId Copy, DateOnly Until)> Ready,
    ImmutableArray<(Title Title, int Place)> Waiting);

// The questions. They read a library and never change it, so they can be asked at any time.
public static class Searches
{
    extension(Library library)
    {
        // Every word has to appear somewhere. The names that begin with the first word come first.
        public IEnumerable<Hit> Find(string text)
        {
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return library.Titles.Values
                .Where(title => words.All(word => IndexOf(WordsOf(title), word) >= 0))
                .GroupJoin(
                    library.Copies.Values.Where(copy => copy.State is not Withdrawn),
                    title => title.Ean,
                    copy => copy.Ean,
                    (title, copies) => (title, States: copies.Select(copy => copy.State).ToArray()))
                .OrderBy(found => words is [var first, ..] && IndexOf(found.title.Name, first) == 0 ? 0 : 1)
                .ThenBy(found => found.title.Name, StringComparer.InvariantCultureIgnoreCase)
                .ThenBy(found => found.title.Ean.Digits, StringComparer.Ordinal)
                .Select(found => new Hit(
                    found.title,
                    found.States.Length,
                    found.States.Count(state => state is OnShelf),
                    found.States.OfType<OnLoan>().Select(loan => (DateOnly?)loan.Due).Min()));
        }

        // The longest delay first.
        public IEnumerable<LateLoan> LateLoans(DateOnly today) =>
            from copy in library.Copies.Values
            let loan = copy.State as OnLoan
            where loan is not null && loan.Due < today
            orderby loan.Due, copy.Id.Value
            select new LateLoan(library.Members[loan.By], library.Titles[copy.Ean], copy.Id, today.DayNumber - loan.Due.DayNumber);

        public Account? AccountOf(MemberId id)
        {
            if (!library.Members.TryGetValue(id, out Member? member))
            {
                return null;
            }
            return new Account(
                member,
                [.. from copy in library.LoansOf(id) select (library.Titles[copy.Ean], copy.Id, ((OnLoan)copy.State).Due)],
                [.. from copy in library.Copies.Values
                    where copy.State is SetAside aside && aside.For == id
                    orderby copy.Id.Value
                    select (library.Titles[copy.Ean], copy.Id, ((SetAside)copy.State).Until)],
                [.. from line in library.Holds.GroupBy(hold => hold.Ean)
                    from place in line.Index()
                    where place.Item.For == id
                    select (library.Titles[line.Key], place.Index + 1)]);
        }
    }

    // A question about the past. The library of today does not know the answer, but the history does.
    extension(IEnumerable<Entry> history)
    {
        public IEnumerable<(Title Title, int Loans)> MostPopular(Library library)
        {
            Event[] events = [.. history.SelectMany(entry => entry.Events)];
            return events.OfType<CopyLent>().Select(lent => (lent.Copy, Loans: 1))
                .Concat(events.OfType<LoanUndone>().Select(undone => (undone.Copy, Loans: -1)))     // a loan by mistake does not count
                .AggregateBy(step => library.Copies[step.Copy].Ean, 0, (sum, step) => sum + step.Loans)
                .Where(pair => pair.Value > 0)
                .Select(pair => (Title: library.Titles[pair.Key], Loans: pair.Value))
                .OrderByDescending(pair => pair.Loans)
                .ThenBy(pair => pair.Title.Name, StringComparer.InvariantCultureIgnoreCase);
        }
    }

    private static string WordsOf(Title title) => title switch
    {
        Book book => $"{book.Name} {book.Author}",
        AudioBook audio => $"{audio.Name} {audio.Author} {audio.Reader}",
        Game => title.Name,
        Film film => $"{film.Name} {film.Director}",
    };

    // Small and capital letters are the same here, and so are s and ș.
    private static int IndexOf(string text, string word) =>
        CultureInfo.InvariantCulture.CompareInfo.IndexOf(text, word, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
}
