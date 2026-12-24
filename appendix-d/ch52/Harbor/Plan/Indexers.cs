// Exercise 52.2, unchanged from listing 52.4: two indexers for types that belong to .NET
using System.Xml.Linq;

public static class Indexers
{
    extension(XElement element)
    {
        public string this[string attribute] => element.Attribute(attribute)?.Value
            ?? throw new FormatException($"<{element.Name}> has no attribute '{attribute}'");
    }

    extension(Dictionary<string, Mooring?[]> plan)
    {
        public Mooring? this[string berth, int hour]
        {
            get => plan[berth][hour];
            set => plan[berth][hour] = value;
        }
    }
}
