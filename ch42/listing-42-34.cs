// Listing 42.34: a large file, one element at a time
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string folder = Directory.CreateDirectory("files-42-34").FullName, path = Path.Combine(folder, "books.xml");

// Writing step by step: nothing but the current element is in memory
await using (XmlWriter writer = XmlWriter.Create(path, new XmlWriterSettings { Async = true, Indent = true }))
{
    await writer.WriteStartElementAsync(null, "books", null);
    for (int n = 1; n <= 200_000; n++)
    {
        var book = new XElement("book", new XAttribute("id", n), new XElement("title", $"Book {n}"), new XElement("pages", 100 + n % 400));
        await book.WriteToAsync(writer, CancellationToken.None);
    }
    await writer.WriteEndElementAsync();
}
Console.WriteLine($"the file has {new FileInfo(path).Length / 1_000_000.0:0.0} million bytes");

long before = GC.GetTotalMemory(forceFullCollection: true);
XDocument all = XDocument.Load(path);
long sum = all.Root!.Elements("book").Sum(b => (long)b.Element("pages")!);
Console.WriteLine($"XDocument: {sum} pages, {Used(before):0} MB in use");
GC.KeepAlive(all);
all = new XDocument();

before = GC.GetTotalMemory(forceFullCollection: true);
sum = 0;
int count = 0;
double middle = 0;
await foreach (XElement book in ElementsAsync(path, "book"))
{
    sum += (long)book.Element("pages")!;
    if (++count == 100_000)
    {
        middle = Used(before);
    }
}
Console.WriteLine($"XmlReader: {sum} pages, {middle:0} MB in use in the middle");
Directory.Delete(folder, recursive: true);

// Goes through the file with a reader, and makes a small tree of each element with this name
static async IAsyncEnumerable<XElement> ElementsAsync(string path, string name)
{
    using XmlReader reader = XmlReader.Create(path, new XmlReaderSettings { Async = true, IgnoreWhitespace = true });
    await reader.MoveToContentAsync();
    while (!reader.EOF)
    {
        if (reader.NodeType == XmlNodeType.Element && reader.LocalName == name)
        {
            yield return (XElement)await XNode.ReadFromAsync(reader, CancellationToken.None);         // moves behind the element
        }
        else
        {
            await reader.ReadAsync();
        }
    }
}

static double Used(long before) => Math.Max(0, GC.GetTotalMemory(forceFullCollection: true) - before) / 1_000_000.0;
