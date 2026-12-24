using System.Collections.Immutable;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
ImmutableArray<Member> members = [.. new[] { "Ana", "Ion", "Mia" }.Select((name, i) => new Member(i + 1, name))];

string root = Directory.CreateDirectory("library-files").FullName;
string data = Path.Combine(root, "data"), backups = Path.Combine(root, "backups"), catalog = Path.Combine(data, "catalog.bin");
Directory.CreateDirectory(data);

// 1. Two suppliers have sent their lists: a plain text in UTF-8, and a compressed one from an old Windows program
string first = Path.Combine(root, "classics.txt"), second = Path.Combine(root, "poetry.txt.gz");
await File.WriteAllLinesAsync(first, ["978-0441013593;Dune;Herbert;1965", "978-0141439587;Emma;Austen;1815", "978-0141183633;Kim;Kipling"]);
await using (var writer = new StreamWriter(new GZipStream(File.Create(second), CompressionLevel.Optimal), Encoding.GetEncoding(1250)))
{
    await writer.WriteLineAsync("978-9734600001;Joc secund;Ion Barbu;1930");
    await writer.WriteLineAsync("978-9734600002;Cuvinte potrivite;Tudor Arghezi;1927");
    await writer.WriteLineAsync("978-9734600003;Plumb şi alte poezii;George Bacovia;1916");         // 1250 has only the ş with a cedilla
}

var receiving = new SharedDesk(new KeyedStore<string, Book>(), books => new LendingDesk(books, [], Fines.PerDay(0.25m)));
foreach (var (path, encoding) in new[] { (first, Encoding.UTF8), (second, Encoding.GetEncoding(1250)) })
{
    ImportReport report = await Import.RunAsync(SupplierList.ReadLinesAsync(path, encoding), PagesAsync, receiving);
    Console.WriteLine($"{Path.GetFileName(path)}: added {report.Added}, problems: {string.Join(", ", report.Problems.Select(p => p.Message))}");
}

// 2. The catalog becomes a file
await CatalogFile.SaveAsync(catalog, [.. receiving.Snapshot().Books.InShelfOrder()]);
Console.WriteLine($"catalog: {new FileInfo(catalog).Length} bytes, {await DescribeAsync(catalog)}");

// 3. The first day at the desk
using (SavedDesk desk = await OpenAsync())
{
    RunAll(desk, "date 2027-01-11", "lend 978-0441013593 to 1", "lend 978-0441013593 to 2", "lend 978-0000000000 to 3", "waiting 978-0441013593");
}
Console.WriteLine($"backup: {Path.GetFileName(await Backup.CreateAsync(data, backups, new DateOnly(2027, 1, 11)))}");

// 4. The next day. The program had been switched off in the middle of a line
string journal = Path.Combine(data, "journal.txt");
await File.AppendAllTextAsync(journal, "return 978-04410");
using (SavedDesk desk = await OpenAsync())
{
    Console.WriteLine($"commands from the journal: {desk.Replayed}, loans: {string.Join(", ", desk.Desk.Loans())}");
    RunAll(desk, "date 2027-01-12", "return 978-0441013593");
}
Console.WriteLine($"the journal:\n  {string.Join("\n  ", File.ReadLines(journal))}");
foreach (int day in new[] { 12, 13, 14 })
{
    await Backup.CreateAsync(data, backups, new DateOnly(2027, 1, day));
}
Console.WriteLine($"old backups deleted: {Backup.KeepNewest(backups, 3)}, left: {string.Join(", ", Directory.GetFiles(backups).Select(Path.GetFileName).Order())}");

// 5. Another day, and a damaged catalog. Only this file comes back from the backup
using (SavedDesk desk = await OpenAsync())
{
    RunAll(desk, "date 2027-01-15", "lend 978-0141439587 to 3");
}
byte[] bytes = await File.ReadAllBytesAsync(catalog);
await File.WriteAllBytesAsync(catalog, bytes[..^20]);
Console.WriteLine(await DescribeAsync(catalog));
await Backup.RestoreAsync(Path.Combine(backups, "library-2027-01-14.zip"), catalog);
Console.WriteLine($"restored: {await DescribeAsync(catalog)}");
using (SavedDesk desk = await OpenAsync())
{
    Console.WriteLine($"loans: {string.Join("; ", desk.Desk.Loans())}; commands skipped: {desk.Skipped.Length}");
}
Directory.Delete(root, recursive: true);

async Task<SavedDesk> OpenAsync()
{
    Result<SavedDesk> opened = await SavedDesk.OpenAsync(data, members, Fines.PerDay(0.25m));
    return opened is SavedDesk desk ? desk : throw new InvalidDataException(((Problem)opened.Value!).Message);
}

static void RunAll(SavedDesk desk, params string[] lines)
{
    foreach (string line in lines)
    {
        Console.WriteLine($"  > {line}\n    {desk.Run(line)}");
    }
}

static async Task<string> DescribeAsync(string path)
{
    Result<ImmutableArray<Book>> loaded = await CatalogFile.LoadAsync(path);
    return loaded is ImmutableArray<Book> books ? $"{books.Length} books: {string.Join(", ", books.Titles())}" : ((Problem)loaded.Value!).Message;
}

// The slow service that knows the number of pages
static async Task<int> PagesAsync(string isbn, CancellationToken token)
{
    await Task.Delay(5, token);
    return 100 + isbn.Sum(c => c) % 400;
}
