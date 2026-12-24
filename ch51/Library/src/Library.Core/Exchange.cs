using System.Collections.Immutable;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace Library;

public sealed record Delivery(string From, ImmutableArray<Publication> Publications, ImmutableArray<Problem> Problems);

// The XML format in which the libraries of the county send each other their catalogs. It was agreed on long ago, and is not ours to change.
public static class Exchange
{
    private static readonly XNamespace ns = "http://example.com/county-libraries";

    public static XDocument Write(string from, DateOnly date, IEnumerable<Publication> publications) =>
        new(new XElement(ns + "catalog",
            new XAttribute("from", from),
            new XAttribute("date", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),        // XAttribute would use the culture
            publications.Select(ToElement)));

    // No discard: a new kind of publication is a warning here until it has a form in the format.
    private static XElement ToElement(Publication item) => item switch
    {
        Book book => new XElement(ns + "book", new XAttribute("isbn", book.Isbn), new XElement(ns + "author", book.Author), Common(book)),
        Magazine magazine => new XElement(ns + "magazine", new XAttribute("issn", magazine.Issn), new XAttribute("issue", magazine.Issue), Common(magazine)),
    };

    private static object?[] Common(Publication item) =>
    [
        new XElement(ns + "title", item.Title),
        new XElement(ns + "year", item.Year),
        new XElement(ns + "pages", item.Pages),
        item.Language is null ? null : new XElement(ns + "language", item.Language),                  // null adds nothing
    ];

    // One bad element is a Problem with its line, and the others are still read. A text that is not XML is a Problem as a whole.
    public static Result<Delivery> Read(TextReader text)
    {
        XElement root;
        try
        {
            using var reader = XmlReader.Create(text);                                                // refuses a DTD
            root = XDocument.Load(reader, LoadOptions.SetLineInfo).Root!;
        }
        catch (XmlException e)
        {
            return new Problem($"line {e.LineNumber}: {e.Message}");
        }
        if (root.Name != ns + "catalog")
        {
            return new Problem($"a <{root.Name.LocalName}> of the namespace '{root.Name.NamespaceName}' is not a catalog");
        }
        Result<Publication>[] results = [.. root.Elements().Select(FromElement)];
        return new Delivery(
            (string?)root.Attribute("from") ?? "unknown",
            [.. results.Select(r => r.Value).OfType<Publication>()],
            [.. results.Select(r => r.Value).OfType<Problem>()]);
    }

    private static Result<Publication> FromElement(XElement element)
    {
        try
        {
            string title = Child("title");
            int year = Number(Child("year")), pages = Number(element.Element(ns + "pages")?.Value ?? "0");      // 0: not known
            string? language = element.Element(ns + "language")?.Value;
            return element.Name.LocalName switch
            {
                "book" => new Book(Attribute("isbn"), title, Child("author"), year, pages) { Language = language },
                "magazine" => new Magazine(Attribute("issn"), Number(Attribute("issue")), title, year, pages) { Language = language },
                var other => new Problem($"line {LineOf(element)}: <{other}> is not known"),
            };
        }
        catch (FormatException e)
        {
            return new Problem($"line {LineOf(element)}: {e.Message}");
        }

        string Child(string name) => element.Element(ns + name)?.Value ?? throw new FormatException($"<{name}> is missing");
        string Attribute(string name) => element.Attribute(name)?.Value ?? throw new FormatException($"the attribute {name} is missing");
    }

    private static int Number(string text) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int number) ? number : throw new FormatException($"'{text}' is not a number");

    private static int LineOf(XElement element) => ((IXmlLineInfo)element).LineNumber;
}
