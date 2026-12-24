using System.Collections.Immutable;
using System.Globalization;

namespace Library.Benchmarks;

// The library of a town after almost three and a half years: 20,000 books, 5,000 members, and 100,000 lines in the journal. Always the same one.
public static class BigLibrary
{
    public const int Books = 20_000, Members = 5_000, Lines = 100_000;

    public static async Task CreateAsync(string folder)
    {
        if (File.Exists(Path.Combine(folder, "journal.txt")))
        {
            return;                                                            // there already
        }
        Directory.CreateDirectory(folder);
        Book[] books = [.. Enumerable.Range(0, Books).Select(i => new Book(Number(i), $"Book {i}", $"Author {i % 700}", 1900 + i % 120, 80 + i % 900))];
        await CatalogFile.SaveAsync(Path.Combine(folder, "catalog.json"), books);
        await File.WriteAllLinesAsync(Path.Combine(folder, "members.txt"), Enumerable.Range(1, Members).Select(id => $"{id};Member {id}"));
        await File.WriteAllTextAsync(Path.Combine(folder, "journal.txt"), string.Concat(Journal(books, new Random(51)).Select(line => line + "\n")));
    }

    // 80 commands on each day. About 2,000 books are on loan at the same time.
    private static IEnumerable<string> Journal(Book[] books, Random random)
    {
        var onLoan = new List<string>();
        var at = new DateTimeOffset(2022, 1, 3, 9, 0, 0, TimeSpan.Zero);
        for (int i = 0; i < Lines; i++)
        {
            string command;
            if (i % 80 == 0)
            {
                at = new DateTimeOffset(at.Date.AddDays(1).AddHours(9), TimeSpan.Zero);
                command = $"date {at:yyyy-MM-dd}";
            }
            else if (onLoan.Count > 2_000 || onLoan.Count > 0 && random.Next(10) < 4)
            {
                int place = random.Next(onLoan.Count);
                command = $"return {onLoan[place]}";
                onLoan.RemoveAt(place);
            }
            else
            {
                string isbn;
                do
                {
                    isbn = books[random.Next(Books)].Isbn;
                }
                while (onLoan.Contains(isbn));
                onLoan.Add(isbn);
                command = $"lend {isbn} to {random.Next(Members) + 1}";
            }
            yield return string.Create(CultureInfo.InvariantCulture, $"{at:yyyy-MM-dd'T'HH:mm:ss'Z'} {command}");
            at = at.AddMinutes(6);
        }
    }

    // 978, nine more digits, and the check digit
    private static string Number(int i)
    {
        string digits = string.Create(CultureInfo.InvariantCulture, $"978{i:000000000}");
        int sum = digits.Index().Sum(digit => (digit.Item - '0') * (digit.Index % 2 == 0 ? 1 : 3));
        return $"{digits[..3]}-{digits[3..]}{(10 - sum % 10) % 10}";
    }

    public static async Task<SavedDesk> OpenAsync(string folder)
    {
        var members = (ImmutableArray<Member>)MemberFile.Load(Path.Combine(folder, "members.txt")).Value!;
        var clock = new LibraryClock(TimeProvider.System, TimeZoneInfo.Utc);
        var hours = new OpeningHours(new Dictionary<DayOfWeek, (TimeOnly, TimeOnly)> { [DayOfWeek.Monday] = (new(9, 0), new(18, 0)) }, []);
        return (SavedDesk)(await SavedDesk.OpenAsync(folder, members, Fines.PerDay(0.25m), clock, hours)).Value!;
    }
}
