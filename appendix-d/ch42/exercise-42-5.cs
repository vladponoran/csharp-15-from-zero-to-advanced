// Exercise 42.5: the store, repaired
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");  // a comma in the numbers
string folder = Directory.CreateDirectory("files-ex-42-5").FullName;
var store = new CatalogStore(Path.Combine(folder, "catalog.json"));

Console.WriteLine($"before the first save: {store.Load().Count} items");
store.Save([new Book("Tom & Jerry's \"Dune\"", 12.5m, ["Herbert"], "978-0441013593"), new Item("Map", 3m, [])]);
List<Item> items = store.Load();
foreach (Item item in items)
{
    Console.WriteLine($"{item.GetType().Name}: {item.Title}, {item.Price}, {string.Join(", ", item.Authors)} {(item as Book)?.Isbn}");
}
string xml = CatalogStore.ToXml(items);
Console.WriteLine(xml);
Console.WriteLine($"total: {CatalogStore.Total(xml)}");

File.WriteAllText(Path.Combine(folder, "catalog.json"), "[ {");
try
{
    store.Load();
}
catch (JsonException e)
{
    Console.WriteLine($"{e.GetType().Name}: the damaged file is reported, and not replaced by an empty catalog");
}
Directory.Delete(folder, recursive: true);

[JsonDerivedType(typeof(Item), "item")]
[JsonDerivedType(typeof(Book), "book")]
record Item(string Title, decimal Price, IReadOnlyList<string> Authors);
record Book(string Title, decimal Price, IReadOnlyList<string> Authors, string Isbn) : Item(Title, Price, Authors);

[JsonSourceGenerationOptions(WriteIndented = true, RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(List<Item>))]
partial class StoreContext : JsonSerializerContext;

class CatalogStore(string path)
{
    public void Save(List<Item> items)
    {
        string temporary = path + ".new";
        File.WriteAllText(temporary, JsonSerializer.Serialize(items, StoreContext.Default.ListItem));
        File.Move(temporary, path, overwrite: true);
    }

    // A missing file is an empty catalog. A damaged one is an exception, and the caller has to know about it.
    public List<Item> Load()
    {
        try
        {
            return JsonSerializer.Deserialize(File.ReadAllText(path), StoreContext.Default.ListItem) ?? [];
        }
        catch (FileNotFoundException)
        {
            return [];
        }
    }

    public static string ToXml(List<Item> items) =>
        new XElement("catalog", items.Select(i => new XElement("item", new XAttribute("title", i.Title), new XAttribute("price", i.Price)))).ToString();

    public static decimal Total(string xml) => XElement.Parse(xml).Elements("item").Sum(i => (decimal?)i.Attribute("price") ?? 0);
}
