// Exercise 42.4: a feed in XML becomes JSON, and the way back
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;

const string Xml = """
    <feed xmlns="http://www.w3.org/2005/Atom" xmlns:lib="http://example.com/library">
      <title>New books &amp; magazines</title>
      <entry>
        <title>Good Omens</title>
        <author><name>Pratchett</name></author>
        <author><name>Gaiman</name></author>
        <lib:copies>3</lib:copies>
      </entry>
      <entry>
        <title>Beowulf</title>
      </entry>
    </feed>
    """;
Feed feed = FeedXml.Read(XElement.Parse(Xml));
var context = new FeedContext(new JsonSerializerOptions(FeedContext.Default.Options) { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
string json = JsonSerializer.Serialize(feed, context.Feed);
Console.WriteLine(json);

Feed copy = JsonSerializer.Deserialize(json, context.Feed)!;
XElement again = FeedXml.Write(copy);
Console.WriteLine(again);
Console.WriteLine($"the same tree: {XNode.DeepEquals(XElement.Parse(Xml), again)}");

sealed record Entry(string Title, string[] Authors, int? Copies);
sealed record Feed(string Title, Entry[] Entries);

static class FeedXml
{
    private static readonly XNamespace atom = "http://www.w3.org/2005/Atom", lib = "http://example.com/library";

    public static Feed Read(XElement root) => new(
        (string)root.Element(atom + "title")!,
        [.. root.Elements(atom + "entry").Select(e => new Entry(
            (string)e.Element(atom + "title")!,
            [.. e.Elements(atom + "author").Select(a => (string)a.Element(atom + "name")!)],
            (int?)e.Element(lib + "copies")))]);

    public static XElement Write(Feed feed) =>
        new(atom + "feed",
            new XAttribute("xmlns", atom),
            new XAttribute(XNamespace.Xmlns + "lib", lib),
            new XElement(atom + "title", feed.Title),
            feed.Entries.Select(e => new XElement(atom + "entry",
                new XElement(atom + "title", e.Title),
                e.Authors.Select(a => new XElement(atom + "author", new XElement(atom + "name", a))),
                e.Copies is int copies ? new XElement(lib + "copies", copies) : null)));
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(Feed))]
partial class FeedContext : JsonSerializerContext;
