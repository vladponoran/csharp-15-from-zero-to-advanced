// Listing 42.22: a union is written without any wrapper, and recognized by the kind of value
#:property PublishAot=false
using System.Text.Json;

Setting[] settings = [30, "Cluj", new Range(1, 9), true, default];
string json = JsonSerializer.Serialize(settings);
Console.WriteLine(json);
Setting[] copy = JsonSerializer.Deserialize<Setting[]>(json)!;
Console.WriteLine(string.Join(", ", copy.Select(Describe)));

foreach (string text in new[] { "\"30\"", "null", "30.5", "[1,9]", "{}" })
{
    Try(text, JsonSerializerOptions.Default);
}
Try("\"30\"", JsonSerializerOptions.Web);

static void Try(string json, JsonSerializerOptions options)
{
    try
    {
        Console.WriteLine($"{json}: {Describe(JsonSerializer.Deserialize<Setting>(json, options))}");
    }
    catch (JsonException e)
    {
        Console.WriteLine($"{json}: {e.Message}");
    }
}

static string Describe(Setting setting) => setting switch
{
    int n => $"number {n}",
    string s => $"text '{s}'",
    bool b => $"switch {b}",
    Range(var from, var to) => $"range {from} to {to}",
    null => "empty",
};

record Range(int From, int To);
union Setting(int, string, bool, Range);
