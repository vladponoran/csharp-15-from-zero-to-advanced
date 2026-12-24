// Listing 42.14: a document as a sequence of tokens
using System.Text;
using System.Text.Json;

// Utf8JsonWriter writes token after token, and takes care of the commas and quotes
var memory = new MemoryStream();
using (var writer = new Utf8JsonWriter(memory))
{
    writer.WriteStartObject();
    writer.WriteString("title", "Dune");
    writer.WriteStartArray("copies");
    writer.WriteNumberValue(1);
    writer.WriteBooleanValue(true);
    writer.WriteNullValue();
    writer.WriteEndArray();
    writer.WriteEndObject();
    try
    {
        writer.WriteEndObject();
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    }
}
byte[] json = memory.ToArray();
Console.WriteLine(Encoding.UTF8.GetString(json));

// Utf8JsonReader does the opposite: Read goes to the next token
var reader = new Utf8JsonReader(json);
while (reader.Read())
{
    string value = reader.TokenType switch
    {
        JsonTokenType.PropertyName or JsonTokenType.String => reader.GetString()!,
        JsonTokenType.Number => reader.GetInt32().ToString(),
        _ => "",
    };
    Console.WriteLine($"{new string(' ', 2 * reader.CurrentDepth)}{reader.TokenType} {value}".TrimEnd());
}
