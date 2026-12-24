// Listing 42.32: a namespace is part of the name
using System.Xml.Linq;

XElement feed = XElement.Parse("""
    <feed xmlns="http://www.w3.org/2005/Atom" xmlns:lib="http://example.com/library">
      <title>New books</title>
      <entry><title>Dune</title><lib:copies kind="new">3</lib:copies></entry>
    </feed>
    """);
Console.WriteLine($"Element(\"title\"): {feed.Element("title")?.Value ?? "null"}");

XNamespace atom = "http://www.w3.org/2005/Atom", lib = "http://example.com/library";
Console.WriteLine($"Element(atom + \"title\"): {feed.Element(atom + "title")?.Value}");
XElement copies = feed.Descendants(lib + "copies").Single();
Console.WriteLine($"full name: {copies.Name}, local name: {copies.Name.LocalName}, value {(int)copies}");
Console.WriteLine($"attribute: {(string?)copies.Attribute("kind")}, with the namespace: {(string?)copies.Attribute(lib + "kind") ?? "null"}");

// Writing: every element needs the namespace, the prefix is only an attribute of the root
var written = new XElement(atom + "feed",
    new XAttribute(XNamespace.Xmlns + "lib", lib),
    new XElement(atom + "title", "Loans"),
    new XElement(lib + "copies", 2),
    new XElement("forgotten"));
Console.WriteLine(written);
