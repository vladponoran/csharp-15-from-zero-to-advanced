// Listing 42.30: reading XML, and asking it questions with LINQ
using System.Globalization;
using System.Xml.Linq;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
XElement library = XElement.Parse("""
    <library name="North">
      <shelf id="A3">
        <book isbn="978-0441013593"><title>Dune</title><author>Herbert</author><year>1965</year><price>12.50</price></book>
        <book isbn="978-0141439587"><title>Emma</title><author>Austen</author><year>1815</year></book>
      </shelf>
      <shelf id="B1">
        <book isbn="978-0140449136"><title>Good Omens</title><author>Pratchett</author><author>Gaiman</author><year>1990</year><price>9.99</price></book>
      </shelf>
    </library>
    """);

Console.WriteLine($"{(string?)library.Attribute("name")}: {library.Elements("shelf").Count()} shelves, "
    + $"{library.Elements("book").Count()} books directly below, {library.Descendants("book").Count()} at any depth");

// The conversions: a missing element is null, for the types that can be null
foreach (XElement book in library.Descendants("book"))
{
    string title = (string)book.Element("title")!;
    int year = (int)book.Element("year")!;
    decimal? price = (decimal?)book.Element("price");
    Console.WriteLine($"  {title}, {year}, {price?.ToString() ?? "no price"}, shelf {(string?)book.Parent!.Attribute("id")}, authors {string.Join(" and ", book.Elements("author").Select(a => a.Value))}");
}

var perCentury = from book in library.Descendants("book")
                 let year = (int)book.Element("year")!
                 group (string)book.Element("title")! by (year - 1) / 100 + 1 into century
                 orderby century.Key
                 select $"{century.Key}: {string.Join(", ", century)}";
Console.WriteLine(string.Join("; ", perCentury));
Console.WriteLine($"the value of a whole element: {library.Descendants("book").Last().Value}");

try
{
    _ = (decimal)library.Descendants("book").ElementAt(1).Element("price")!;
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
try
{
    _ = (int)XElement.Parse("<year>MDCCCXV</year>");
}
catch (FormatException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
