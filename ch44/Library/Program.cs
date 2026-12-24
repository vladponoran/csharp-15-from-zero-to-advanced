using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
ImmutableArray<Member> members = [new(1, "Ana"), new(2, "Ion"), new(3, "Mia"), new(4, "Mary-Ann O'Hara")];

string root = Directory.CreateDirectory("library-files").FullName;
string data = Directory.CreateDirectory(Path.Combine(root, "data")).FullName, diary = Path.Combine(data, "journal.txt");
await CatalogFile.SaveAsync(Path.Combine(data, "catalog.json"),
[
    new Book("978-0441013593", "Dune", "Herbert", 1965, 412), new Book("978-0141183633", "Kim", "Kipling", 1901, 368),
    new Book("978-0141439587", "Emma", "Austen", 1815, 474), new Book("978-1400079988", "War and Peace", "Tolstoy", 1869, 1296),
    new Book("978-0140424393", "Poems", "Milton", 1645, 992), new Book("978-0394753522", "Poems", "Bishop", 1955, 120),
]);

// 1. A journal with lines of the first two versions
await File.WriteAllTextAsync(diary, "date 2027-03-05\nlend 978-0441013593 to 1\n2027-03-12T08:15:00Z date 2027-03-12\n2027-03-12T08:15:00Z lend 978-0141183633 to 3\n");

var time = new ManualClock(new DateTimeOffset(2027, 3, 26, 8, 0, 0, TimeSpan.Zero));
var clock = new LibraryClock(time, TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"));
var hours = new OpeningHours(Enum.GetValues<DayOfWeek>().ToDictionary(day => day, _ => (new TimeOnly(9, 0), new TimeOnly(18, 0))), []);

// 2. People type what they like
using (SavedDesk desk = await OpenAsync())
{
    foreach (string typed in new[]
    {
        "Lend emma to Ion", "return 978 0 441 01359 3", "  lend  \"War and Peace\"  to #1", "lend 9780141439587 to mary-ann o'hara",
        "waiting Emma", "lend Poems to Ana", "lend 978-0394753522 to Ana", "lend 978-0441013539 to 2", "lend Dune to Bob", "lend Dune", "overdue",
    })
    {
        Console.WriteLine($"{typed,-40} -> {desk.Run(typed)}");
        time.Advance(TimeSpan.FromMinutes(5));
    }
}

// 3. What was written, and what a later start makes of it
Console.Write(await File.ReadAllTextAsync(diary));
using (SavedDesk desk = await OpenAsync())
{
    Console.WriteLine($"loans: {string.Join("; ", desk.Desk.Loans())}");
    Console.WriteLine($"with a remark: {desk.Earlier.Count(e => e.Typed is not null)} of {desk.Earlier.Length}, skipped: {desk.Skipped.Length}");
}

// 4. The list of a supplier
string[] list =
[
    "978-0-14-303500-8;\"The Grapes of Wrath; a novel\";Steinbeck;1939",
    "9780441013593;\"Dune, \"\"the\"\" classic\";Herbert;1965",
    "978-0441013539;Dune;Herbert;1965",
    "978-0141183633;\"Kim;Kipling;1901",
    "978-0141183633;Kim;Kipling;MCMI",
];
foreach (var (text, i) in list.Select((text, i) => (text, i)))
{
    Console.WriteLine(Import.Read(new ListLine(i + 1, text)).Value);
}

// 5. A letter
const string Letter = """
    Dear library,
    could you please keep “Emma” for me, and also 978 0 14 118363 3?
    My friend recommends "War and Peace" (ISBN 978-1-4000-7998-8). My phone number is 0978 0441013593.
    Member no. 2
    > We have a new book for you: "Poems". Member no. 99
    """;
ReaderRequest request = ReaderMail.Read(Letter);
Console.WriteLine($"member {request.MemberId}, numbers: {string.Join(", ", request.Isbns)}, titles: {string.Join(", ", request.Titles)}");
Directory.Delete(root, recursive: true);

async Task<SavedDesk> OpenAsync() => (SavedDesk)(await SavedDesk.OpenAsync(data, members, Fines.PerDay(0.25m), clock, hours)).Value!;
