// Listing 42.15: a converter: a type that is a single text in JSON
#:property PublishAot=false
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

var bill = new Bill("Ana", new Money(12.5m, "EUR"), new() { [new Money(1, "EUR")] = 3 });
string json = JsonSerializer.Serialize(bill);
Console.WriteLine(json);
Bill copy = JsonSerializer.Deserialize<Bill>(json)!;
Console.WriteLine($"equal: {copy.Total == bill.Total}, coins: {copy.Coins[new Money(1, "EUR")]}");

foreach (string wrong in new[] { "\"12.50\"", "\"a lot EUR\"", "12.5", "null" })
{
    try
    {
        JsonSerializer.Deserialize<Bill>($$"""{ "Name": "Ana", "Coins": {}, "Total": {{wrong}} }""");
    }
    catch (JsonException e)
    {
        Console.WriteLine($"{wrong} at {e.Path}: {e.Message.Split(" Path:")[0]}");
    }
}

record Bill(string Name, Money Total, Dictionary<Money, int> Coins);

[JsonConverter(typeof(MoneyConverter))]
readonly record struct Money(decimal Amount, string Currency);

// "12.50 EUR" instead of {"Amount":12.50,"Currency":"EUR"}
sealed class MoneyConverter : JsonConverter<Money>
{
    public override Money Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String ? Parse(reader.GetString()!) : throw new JsonException();

    public override void Write(Utf8JsonWriter writer, Money value, JsonSerializerOptions options) =>
        writer.WriteStringValue(Format(value));

    // The same two for the name of a property: needed when Money is the key of a dictionary
    public override Money ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Parse(reader.GetString()!);

    public override void WriteAsPropertyName(Utf8JsonWriter writer, Money value, JsonSerializerOptions options) =>
        writer.WritePropertyName(Format(value));

    private static string Format(Money value) => string.Create(CultureInfo.InvariantCulture, $"{value.Amount:0.00} {value.Currency}");

    private static Money Parse(string text) =>
        text.Split(' ') is [var number, { Length: 3 } currency]
            && decimal.TryParse(number, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount)
            ? new Money(amount, currency)
            : throw new JsonException($"'{text}' is not an amount such as '12.50 EUR'");
}
