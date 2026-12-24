// Listing 42.3: what becomes what
#:property PublishAot=false
using System.Globalization;
using System.Text.Json;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");  // JSON does not care
Console.WriteLine($"in a text: {12.5}, in JSON: {JsonSerializer.Serialize(12.5)}");

Show("string", "She said \"no\"\n");
Show("char", 'x');
Show("bool, null", new bool?[] { true, null });
Show("decimal", 12.50m);
Show("double", 0.1 + 0.2);
Show("DateOnly", new DateOnly(2027, 1, 11));
Show("Guid", Guid.Empty);
Show("byte[]", new byte[] { 68, 117, 110, 101 });
Show("enum", DayOfWeek.Friday);
Show("list", (List<int>)[3, 1, 2]);
Show("dictionary", new Dictionary<string, int> { ["Dune"] = 3, ["Emma"] = 1 });
Show("int as a key", new Dictionary<int, string> { [7] = "Ana" });
Show("anonymous type", new { Title = "Dune", Copies = 3 });
Show("tuple", (Title: "Dune", Copies: 3));
Show("tuple, with fields", (Title: "Dune", Copies: 3), new JsonSerializerOptions { IncludeFields = true });
Show("object with fields", new Shelf());
Show("a sequence", Enumerable.Range(1, 3).Select(n => n * n));

static void Show<T>(string kind, T value, JsonSerializerOptions? options = null) =>
    Console.WriteLine($"{kind,-20}{JsonSerializer.Serialize(value, options)}");

class Shelf
{
    public string Name { get; set; } = "A3";
    public int Books => 12;                                        // no setter: written, but never read
    public int Width = 80;                                         // a field: ignored
    private int Secret { get; set; } = 7;                          // not public: ignored
}
