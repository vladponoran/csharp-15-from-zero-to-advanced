// Listing 42.29: XML, built as a tree
using System.Globalization;
using System.Xml.Linq;

var library = new XElement("library",
    new XAttribute("name", "North"),
    new XComment(" the first shelf "),
    new XElement("book",
        new XAttribute("isbn", "978-0441013593"),
        new XElement("title", "Dune"),
        new XElement("year", 1965),
        new XElement("price", 12.50m)),
    new XElement("book",
        new XElement("title", "Q & A <new edition>"),
        new XElement("note")));
Console.WriteLine(library);

// A sequence inside the constructor becomes one element after another
string[] members = ["Ana", "Ion"];
var list = new XElement("members", members.Select((name, i) => new XElement("member", new XAttribute("id", i + 1), name)));
Console.WriteLine(list.ToString(SaveOptions.DisableFormatting));

// Numbers do not depend on the culture. A DateOnly does
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
var due = new DateOnly(2027, 2, 1);
Console.WriteLine($"{new XElement("price", 12.5m)} {new XElement("due", due)} {new XElement("due", due.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))}");

var document = new XDocument(new XDeclaration("1.0", "utf-8", null), list);
Console.WriteLine($"ToString: {document.ToString(SaveOptions.DisableFormatting)[..9]}...");
string folder = Directory.CreateDirectory("files-42-29").FullName, path = Path.Combine(folder, "members.xml");
document.Save(path);
Console.WriteLine($"in the file:\n{File.ReadAllText(path)}");
Directory.Delete(folder, recursive: true);
