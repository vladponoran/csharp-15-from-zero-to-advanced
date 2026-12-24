// Listing 42.12: enums as numbers and as names
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

var loan = new Loan("Dune", State.OnLoan, Rights.Read | Rights.Copy);
var names = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
var lower = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower) } };
var onlyNames = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false) } };

Console.WriteLine($"numbers:   {JsonSerializer.Serialize(loan)}");
Console.WriteLine($"names:     {JsonSerializer.Serialize(loan, names)}");
Console.WriteLine($"lower:     {JsonSerializer.Serialize(loan, lower)}");
Console.WriteLine($"attribute: {JsonSerializer.Serialize(new Member("Ana", Level.Gold))}");
Console.WriteLine($"as a key:  {JsonSerializer.Serialize(new Dictionary<State, int> { [State.OnLoan] = 12 })}");

foreach (string text in new[] { "2", "\"Lost\"", "\"lost\"", "\"2\"", "\"Stolen\"", "77" })
{
    Console.WriteLine($"{text,-9} default {Read(text, JsonSerializerOptions.Default),-11} names {Read(text, names),-11} only names {Read(text, onlyNames)}");
}

static string Read(string json, JsonSerializerOptions options)
{
    try
    {
        return JsonSerializer.Deserialize<State>(json, options).ToString();
    }
    catch (JsonException)
    {
        return "refused";
    }
}

enum State { Available, OnLoan, Lost }

[Flags]
enum Rights { None = 0, Read = 1, Write = 2, Copy = 4 }

[JsonConverter(typeof(JsonStringEnumConverter<Level>))]            // for this type, everywhere
enum Level
{
    Normal,
    [JsonStringEnumMemberName("gold-member")]                      // the name in JSON, independent of the one in the code
    Gold,
}

record Loan(string Title, State State, Rights Rights);
record Member(string Name, Level Level);
