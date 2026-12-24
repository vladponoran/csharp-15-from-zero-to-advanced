using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
ImmutableArray<Member> members = [new(1, "Ana"), new(2, "Ion"), new(3, "Mia")];

string root = Directory.CreateDirectory("library-files").FullName;
string data = Directory.CreateDirectory(Path.Combine(root, "data")).FullName;
string catalog = Path.Combine(data, "catalog.json"), diary = Path.Combine(data, "journal.txt");

// 1. The files of the previous version: a catalog of version 1, and a journal without times
await File.WriteAllTextAsync(catalog, """
    { "version": 1, "publications": [
      { "kind": "book", "isbn": "978-0441013593", "author": "Herbert", "title": "Dune", "year": 1965, "pages": 412 },
      { "kind": "book", "isbn": "978-0141183633", "author": "Kipling", "title": "Kim", "year": 1901, "pages": 368 }
    ] }
    """);
await File.WriteAllTextAsync(diary, "date 2027-03-05\nlend 978-0441013593 to 1\n");

// 2. A clock for the demonstration; the real program passes TimeProvider.System
var time = new ManualClock(new DateTimeOffset(2027, 3, 26, 6, 30, 0, TimeSpan.Zero));
var clock = new LibraryClock(time, TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"));
var week = new Dictionary<DayOfWeek, (TimeOnly, TimeOnly)> { [DayOfWeek.Saturday] = (new(10, 0), new(14, 0)) };
for (DayOfWeek day = DayOfWeek.Monday; day <= DayOfWeek.Friday; day++)
{
    week.Add(day, (new(9, 0), new(18, 0)));
}
var hours = new OpeningHours(week, [new(2027, 4, 30), new(2027, 5, 1), new(2027, 5, 3)]);
Say("the program starts");

// 3. A new book, with the day on which it was added
ImmutableArray<Publication> publications = await LoadAsync();
publications = publications.Add(new Book("978-0141439587", "Emma", "Austen", 1815, 474) { Added = clock.Today });
await CatalogFile.SaveAsync(catalog, publications);
Console.WriteLine(string.Join("\n", (await File.ReadAllLinesAsync(catalog))[^12..]));

// 4. Four days at the desk, with a round of reminders each morning at nine
Result<SavedDesk> opened = await OpenAsync();
using (var desk = (SavedDesk)opened.Value!)
{
    using var stop = new CancellationTokenSource();
    Task reminders = clock.EveryDayAsync(new TimeOnly(9, 0), day => Say(hours.IsOpen(day) ? desk.Run("overdue") : "no reminders on a closed day"), stop.Token);
    foreach (var (pause, command) in new[] { (9.0, "lend 978-0141439587 to 2"), (19.5, "date 2027-04-01"), (24, "history"), (25, "return 978-0441013593") })
    {
        time.Advance(TimeSpan.FromHours(pause));
        Say($"{command} -> {desk.Run(command)}");
    }
    stop.Cancel();
    await reminders.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    time.Advance(clock.At(new(2027, 4, 9), new(17, 0)) - clock.Now);
    Say($"reminders {reminders.Status}; lend Kim -> {desk.Run("lend 978-0141183633 to 3")}");
}

// 5. What is in the journal, and what a later start makes of it
Console.Write(await File.ReadAllTextAsync(diary));
time.Advance(TimeSpan.FromDays(30));
using (var desk = (SavedDesk)(await OpenAsync()).Value!)
{
    Say($"loans: {string.Join("; ", desk.Desk.Loans())}");
    var times = desk.Earlier.Where(e => e.At is not null && !e.Command.StartsWith("date")).CountBy(e => clock.InLibrary(e.At!.Value).Hour);
    Console.WriteLine($"commands by the hour: {string.Join(", ", times.OrderBy(t => t.Key).Select(t => $"{t.Key}h: {t.Value}"))}");
}

// 6. The reading group meets on Thursdays at seven in the evening. One reader takes part from New York
TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
foreach (var (day, host) in Rota.Meetings(members, new(2027, 3, 11), 7, hours.IsOpen).Take(4))
{
    DateTimeOffset start = clock.At(day, new(19, 0));
    Console.WriteLine($"{day:d MMM}: {host.Name}, {start:HH:mm} here, {TimeZoneInfo.ConvertTime(start, newYork):HH:mm} in New York, {start.UtcDateTime:HH:mm} UTC");
}
Directory.Delete(root, recursive: true);

void Say(string what) => Console.WriteLine($"[{clock.Now:ddd dd MMM HH:mm zzz}, {hours.Describe(clock.Now)}] {what}");

async Task<Result<SavedDesk>> OpenAsync() => await SavedDesk.OpenAsync(data, members, Fines.PerDay(0.25m), clock, hours);

async Task<ImmutableArray<Publication>> LoadAsync() =>
    await CatalogFile.LoadAsync(catalog) switch
    {
        ImmutableArray<Publication> loaded => loaded,
        Problem problem => throw new InvalidDataException(problem.Message),
    };
