// Listing 42.33: what is not XML, and what a reader should refuse
using System.Xml;
using System.Xml.Linq;

Try("<book><title>Dune</book>");
Try("<book title=Dune/>");
Try("<a/><b/>");
Try("<book>Q & A</book>");
Try("<Book></book>");
Try("<book>\u0001</book>");
Try("");

// A document can define its own abbreviations, and these can grow without limit or read files
string bomb = """
    <!DOCTYPE a [ <!ENTITY x "ha"> <!ENTITY y "&x;&x;&x;&x;"> ]>
    <a>&y;</a>
    """;
Try(bomb);
var strict = new XmlReaderSettings();                              // DtdProcessing.Prohibit is the default
try
{
    using var reader = XmlReader.Create(new StringReader(bomb), strict);
    XDocument.Load(reader);
}
catch (XmlException e)
{
    Console.WriteLine($"with XmlReader: {e.Message}");
}

static void Try(string xml)
{
    try
    {
        Console.WriteLine($"accepted: {XDocument.Parse(xml).Root!.Value}");
    }
    catch (XmlException e)
    {
        Console.WriteLine($"line {e.LineNumber}, position {e.LinePosition}: {e.Message.Replace('\u0001', '?')}");
    }
}
