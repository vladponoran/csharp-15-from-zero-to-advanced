using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
ImmutableArray<Member> members = [new(1, "Ana"), new(2, "Ion"), new(3, "Mia")];

string root = Directory.CreateDirectory("library-files").FullName;
string data = Directory.CreateDirectory(Path.Combine(root, "data")).FullName, catalog = Path.Combine(data, "catalog.json");

// 1. The data of yesterday: a binary catalog, and a journal with a loan
WriteOldCatalog(Path.Combine(data, "catalog.bin"),
    new("978-0441013593", "Dune", "Herbert", 1965, 412), new("978-9734600003", "Plumb și alte poezii", "George Bacovia", 1916, 120));
await File.WriteAllTextAsync(Path.Combine(data, "journal.txt"), "date 2027-01-11\nlend 978-0441013593 to 1\n");
Console.WriteLine($"converted: {(await OldCatalog.ConvertAsync(data)).Value} books, again: {(await OldCatalog.ConvertAsync(data)).Value}");
Console.WriteLine($"files: {string.Join(", ", Directory.GetFiles(data).Select(Path.GetFileName).Order(StringComparer.Ordinal))}");

// 2. Another library of the county sends its catalog as XML
const string Letter = """
    <catalog xmlns="http://example.com/county-libraries" from="South" date="2027-01-12">
      <magazine issn="0028-0836" issue="7"><title>Nature</title><year>2027</year><pages>96</pages><language>en</language></magazine>
      <book isbn="978-0141439587"><author>Austen</author><title>Emma</title><year>1815</year><pages>474</pages></book>
      <book isbn="978-0141183633"><author>Kipling</author><title>Kim</title><year>MCMI</year></book>
      <map><title>The county</title><year>1990</year></map>
    </catalog>
    """;
ImmutableArray<Publication> publications = await LoadAsync();
if (Exchange.Read(new StringReader(Letter)) is Delivery delivery)
{
    Console.WriteLine($"from {delivery.From}: {string.Join(", ", delivery.Publications)}");
    Console.WriteLine($"  {string.Join("\n  ", delivery.Problems.Select(p => p.Message))}");
    publications = publications.AddRange(delivery.Publications);
}

// 3. The catalog in its new form
await CatalogFile.SaveAsync(catalog, publications);
string json = await File.ReadAllTextAsync(catalog);
Console.WriteLine(json);

// 4. The desk does not notice the difference
Result<SavedDesk> opened = await SavedDesk.OpenAsync(data, members, Fines.PerDay(0.25m));
using (SavedDesk desk = (SavedDesk)opened.Value!)
{
    Console.WriteLine($"loans: {string.Join("; ", desk.Desk.Loans())}");
    Console.WriteLine($"lend Emma: {desk.Run("date 2027-01-12")}; {desk.Run("lend 978-0141439587 to 3")}");
}

// 5. Everybody can edit a text file, and everybody makes mistakes
await TryAsync("a comma is missing", json.Replace("\"Dune\",", "\"Dune\""));
await TryAsync("a wrong name", json.Replace("\"language\"", "\"langauge\""));
await TryAsync("a property is missing", json.Replace("\"author\": \"Austen\",", ""));
await TryAsync("a word for a number", json.Replace("1965", "\"old\""));
await TryAsync("an unknown kind", json.Replace("\"magazine\"", "\"newspaper\""));
await TryAsync("no kind", json.Replace("\"kind\": \"magazine\",", ""));
await TryAsync("another version", """{ "version": 2, "shelves": [] }""");
await TryAsync("another file", "[1, 2, 3]");
await TryAsync("null", """{ "version": 1, "publications": [null] }""");
await TryAsync("a mark at the beginning", "\uFEFF" + json);

// 6. Our own catalog for the other libraries, there and back
string xml = Exchange.Write("North", new DateOnly(2027, 1, 12), publications).ToString();
Console.WriteLine($"{string.Join("\n", xml.ReplaceLineEndings("\n").Split('\n')[..7])}\n  ...");
Console.WriteLine($"the same after reading: {Exchange.Read(new StringReader(xml)) is Delivery d && d.Publications.SequenceEqual(publications)}");
Directory.Delete(root, recursive: true);

async Task<ImmutableArray<Publication>> LoadAsync() =>
    await CatalogFile.LoadAsync(catalog) switch
    {
        ImmutableArray<Publication> loaded => loaded,
        Problem problem => throw new InvalidDataException(problem.Message),
    };

async Task TryAsync(string what, string text)
{
    await File.WriteAllTextAsync(catalog, text);
    Result<ImmutableArray<Publication>> result = await CatalogFile.LoadAsync(catalog);
    Console.WriteLine($"{what}:\n  {(result is Problem problem ? problem.Message : "read without a problem")}");
}

static void WriteOldCatalog(string path, params Book[] books)
{
    using var writer = new BinaryWriter(File.Create(path));
    writer.Write("LIBC"u8);
    writer.Write((byte)1);
    writer.Write(books.Length);
    foreach (Book book in books)
    {
        writer.Write(book.Isbn);
        writer.Write(book.Title);
        writer.Write(book.Author);
        writer.Write(book.Year);
        writer.Write(book.Pages);
    }
}
