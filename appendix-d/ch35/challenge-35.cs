// Challenge 35: a JSON-like value as a closed hierarchy, with paths read by list patterns
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Json library = new JObject([
    ("name", new JString("City Library")),
    ("open", new JBool(true)),
    ("books", new JArray([
        new JObject([("title", new JString("Dune")), ("year", new JNumber(1965)), ("tags", new JArray([new JString("scifi"), new JString("classic")]))]),
        new JObject([("title", new JString("Emma")), ("year", new JNumber(1815)), ("tags", new JArray([]))]),
    ])),
    ("manager", new JNull()),
]);

Console.WriteLine(Show(library));
string[] paths = ["name", "books/0/title", "books/1/year", "books/0/tags/1", "books/1/tags/0", "books/2", "books/x", "manager", "open/now", ""];
foreach (string path in paths)
{
    string[] steps = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
    Console.WriteLine($"{path,-16} {Get(library, steps) switch { Json found => Show(found), null => "(not found)" }}");
}
Console.WriteLine($"leaves: {Leaves(library)}, depth: {Depth(library)}, numbers: {string.Join(", ", Numbers(library))}");
Console.WriteLine($"tags of Dune: {Describe(Get(library, ["books", "0", "tags"]))}; of Emma: {Describe(Get(library, ["books", "1", "tags"]))}");

// The path is a list: the empty path is the value itself; otherwise the first step chooses a child
static Json? Get(Json json, string[] path) => (json, path) switch
{
    (_, []) => json,
    (JObject(var members), [var key, .. var rest]) => members.FirstOrDefault(m => m.Key == key) switch
    {
        (_, Json child) => Get(child, rest),
        _ => null,
    },
    (JArray(var items), [var step, .. var rest]) when int.TryParse(step, out int index) && index >= 0 && index < items.Length
        => Get(items[index], rest),
    _ => null,
};

static string Show(Json json) => json switch
{
    JNull => "null",
    JBool(var value) => value ? "true" : "false",
    JNumber(var value) => value.ToString(CultureInfo.InvariantCulture),
    JString(var text) => $"\"{text}\"",
    JArray([]) => "[]",
    JArray(var items) => $"[{string.Join(", ", items.Select(Show))}]",
    JObject([]) => "{}",
    JObject(var members) => $"{{{string.Join(", ", members.Select(m => $"\"{m.Key}\": {Show(m.Value)}"))}}}",
};

static int Leaves(Json json) => json switch
{
    JArray(var items) => items.Sum(Leaves),
    JObject(var members) => members.Sum(m => Leaves(m.Value)),
    JNull or JBool or JNumber or JString => 1,
};

static int Depth(Json json) => json switch
{
    JArray([]) or JObject([]) => 1,
    JArray(var items) => 1 + items.Max(Depth),
    JObject(var members) => 1 + members.Max(m => Depth(m.Value)),
    JNull or JBool or JNumber or JString => 0,
};

static IEnumerable<double> Numbers(Json json) => json switch
{
    JNumber(var value) => [value],
    JArray(var items) => items.SelectMany(Numbers),
    JObject(var members) => members.SelectMany(m => Numbers(m.Value)),
    JNull or JBool or JString => [],
};

static string Describe(Json? json) => json switch
{
    JArray([]) => "no tags",
    JArray([JString(var only)]) => $"only {only}",
    JArray([JString(var first), .. var others]) => $"{first} and {others.Length} more",
    JArray => "tags that are not strings",
    null => "missing",
    _ => "not a list",
};

closed record Json;
sealed record JNull : Json;
sealed record JBool(bool Value) : Json;
sealed record JNumber(double Value) : Json;
sealed record JString(string Text) : Json;
sealed record JArray(Json[] Items) : Json;
sealed record JObject((string Key, Json Value)[] Members) : Json;
