// Listing 42.26: hierarchies, unions and converters in a context
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Answer[] answers = [new Lent("Dune", new Money(1.5m)), "no such book", new Returned("Emma"), default];
string json = JsonSerializer.Serialize(answers, DeskContext.Default.AnswerArray);
Console.WriteLine(json);
foreach (Answer answer in JsonSerializer.Deserialize(json, DeskContext.Default.AnswerArray)!)
{
    Console.WriteLine($"  {answer.Value ?? "nothing"}");
}

closed record DeskEvent;
sealed record Lent(string Title, Money Fee) : DeskEvent;
sealed record Returned(string Title) : DeskEvent;
union Answer(DeskEvent, string);

[JsonConverter(typeof(MoneyConverter))]
readonly record struct Money(decimal Amount);

sealed class MoneyConverter : JsonConverter<Money>
{
    public override Money Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => new(reader.GetDecimal());
    public override void Write(Utf8JsonWriter writer, Money value, JsonSerializerOptions options) => writer.WriteNumberValue(value.Amount);
}

[JsonSourceGenerationOptions(InferClosedTypePolymorphism = true)]
[JsonSerializable(typeof(Answer[]))]                               // the types inside are found by the generator
partial class DeskContext : JsonSerializerContext;
