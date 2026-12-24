// Listing 42.31: changing a tree
using System.Xml.Linq;

XElement shelf = XElement.Parse("""<shelf><book id="1"><title>Dune</title></book><book id="2"/><book id="3"/><book id="4"/></shelf>""");
XElement dune = shelf.Elements().First();

dune.SetElementValue("year", 1965);                                // adds it, or changes it
dune.SetElementValue("title", "Dune (1st ed.)");
dune.SetAttributeValue("id", null);                                // null removes it
dune.AddAfterSelf(new XElement("book", new XAttribute("id", "1b")));
shelf.Add(new XElement("end"));
Show("changed");

// An element has one parent. Adding it to a second place adds a copy
var other = new XElement("shelf", dune);
other.Element("book")!.SetElementValue("year", 1966);
Console.WriteLine($"the original: {dune.Element("year")!.Value}, the copy: {other.Element("book")!.Element("year")!.Value}");

shelf.Elements("book").Where(b => (string?)b.Attribute("id") is "2" or "3").Remove();        // the extension method for a whole sequence
Show("removed");

// A loop that removes what it is walking over
foreach (XElement book in shelf.Elements("book"))
{
    book.Remove();
}
Show("the lazy loop");
foreach (XElement book in shelf.Elements("book").ToList())
{
    book.Remove();
}
Show("with ToList");
Console.WriteLine($"equal: with other white space {XNode.DeepEquals(XElement.Parse("<a><b/></a>"), XElement.Parse("<a>\n  <b/>\n</a>"))}, "
    + $"<b/> and <b></b> {XNode.DeepEquals(XElement.Parse("<b/>"), XElement.Parse("<b></b>"))}");

void Show(string title) => Console.WriteLine($"{title + ":",-15}{shelf.ToString(SaveOptions.DisableFormatting)}");
