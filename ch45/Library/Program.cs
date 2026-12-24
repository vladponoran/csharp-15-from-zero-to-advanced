using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;

if (args is ["ask", .. var numbers])                                          // dotnet run -- ask 978-0441013593
{
    TitleService openLibrary = TitleService.Create(new SocketsHttpHandler(), TimeProvider.System);
    foreach (string number in numbers)
    {
        Console.WriteLine(Isbn.Parse(number) is string isbn ? $"{isbn}: {(await openLibrary.FindAsync(isbn)).Value}" : $"{number} is not an ISBN");
    }
    return;
}

ImmutableArray<Member> members = [new(1, "Ana"), new(2, "Ion")];
string root = Directory.CreateDirectory("library-files").FullName, catalog = Path.Combine(root, "catalog.json");
await CatalogFile.SaveAsync(catalog, [new Book("978-0441013593", "Dune", "Herbert", 1965, 412)]);

var time = new ManualClock(new DateTimeOffset(2027, 3, 26, 8, 0, 0, TimeSpan.Zero));
var clock = new LibraryClock(time, TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"));
var standIn = new ServiceStandIn(time, new()
{
    ["9780141183633"] = """{"title":"Kim","author_name":["Rudyard Kipling"],"first_publish_year":1901,"number_of_pages_median":368}""",
    ["9780141439587"] = """{"title":"Emma ","author_name":["Jane Austen","Fiona Stafford"],"first_publish_year":1815,"number_of_pages_median":474}""",
    ["9780143035008"] = """{"title":"The Grapes of Wrath","author_name":["John Steinbeck"]}""",
    ["9781400079988"] = """{"title":"War and Peace","author_name":["Leo Tolstoy"],"first_publish_year":1869,"number_of_pages_median":1296}""",
    ["9780441478125"] = """{"title":"The Left Hand of Darkness","author_name":["Ursula K. Le Guin"],"first_publish_year":1969,"number_of_pages_median":304}""",
    ["9780141439686"] = """{"title":"Persuasion","first_publish_year":1817}""",
});
TitleService service = TitleService.Create(standIn, time);

// 1. A box of books
standIn.BusyAnswers = 1;
await ScanAsync("the first box",
    ["978-0141183633", "978 0 14 143958 7", "9780441013593", "978-0441013539", "978-0394753522", "978-0143035008", "9780141183633"]);

// 2. Another one, and the service disappears; later, the rest
standIn.IsDown = true;
ImmutableArray<string> rest = await ScanAsync("the second box", ["978-1400079988", "978-0441478125", "978-0141439686"]);
standIn.IsDown = false;
await ScanAsync("the rest", rest);

// 3. The desk knows the new books
var hours = new OpeningHours(Enum.GetValues<DayOfWeek>().ToDictionary(day => day, _ => (new TimeOnly(9, 0), new TimeOnly(18, 0))), []);
using (var desk = (SavedDesk)(await SavedDesk.OpenAsync(root, members, Fines.PerDay(0.25m), clock, hours)).Value!)
{
    Console.WriteLine(desk.Run("lend \"war and peace\" to Ana"));
    Console.WriteLine(desk.Run("lend kim to Ion"));
}
Directory.Delete(root, recursive: true);

async Task<ImmutableArray<string>> ScanAsync(string name, IEnumerable<string> scanned)
{
    Console.WriteLine($"{name}:");
    Task<Result<AcquisitionReport>> running = Acquisitions.RunAsync(scanned, catalog, service, clock.Today);
    while (!running.IsCompleted)
    {
        time.Advance(TimeSpan.FromMilliseconds(100));                         // the pauses pass quickly
        await Task.Delay(1);
    }
    var report = (AcquisitionReport)(await running).Value!;
    Console.WriteLine($"  requests: {standIn.TakeLog()}");
    foreach (Book book in report.Added)
    {
        Console.WriteLine($"  new:      {book.Isbn} {book} by {book.Author}, {book.Pages} pages, since {book.Added:yyyy-MM-dd}");
    }
    foreach (Problem problem in report.Problems)
    {
        Console.WriteLine($"  problem:  {problem.Message}");
    }
    if (report.Later is not [])
    {
        Console.WriteLine($"  later:    {string.Join(", ", report.Later)}");
    }
    return report.Later;
}
