// Listing 42.16: a converter for an object, and one for a generic type
#:property PublishAot=false
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
// Two old programs write the same place in two ways
Place[] places = JsonSerializer.Deserialize<Place[]>("""[ [46.77, 23.59], {"lat":44.43,"extra":[1,{"a":2}],"lon":26.1} ]""")!;
Console.WriteLine($"{string.Join(", ", places)}\nwritten: {JsonSerializer.Serialize(places)}");

string json = JsonSerializer.Serialize(new Change(Option<string>.Of("Dune"), Option<int>.Of(1965), default));
Console.WriteLine(json);
Change change = JsonSerializer.Deserialize<Change>("""{"Title":null,"Year":7}""")!;
Console.WriteLine($"Title: {change.Title}, Year: {change.Year}, Pages: {change.Pages}");

record Change(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] Option<string> Title,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] Option<int> Year,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] Option<int> Pages);

[JsonConverter(typeof(PlaceConverter))]
readonly record struct Place(double Latitude, double Longitude);

// Reads [46.77,23.59] as well as {"lat":46.77,"lon":23.59}, and writes the first form
sealed class PlaceConverter : JsonConverter<Place>
{
    public override Place Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        double? latitude = null, longitude = null;
        if (reader.TokenType == JsonTokenType.StartArray)
        {
            latitude = ReadNumber(ref reader);
            longitude = ReadNumber(ref reader);
            Require(reader.Read() && reader.TokenType == JsonTokenType.EndArray);
        }
        else
        {
            Require(reader.TokenType == JsonTokenType.StartObject);
            while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
            {
                switch (reader.GetString())
                {
                    case "lat": latitude = ReadNumber(ref reader); break;
                    case "lon": longitude = ReadNumber(ref reader); break;
                    default: reader.Skip(); break;                 // the value too, even if it is a whole tree
                }
            }
        }                                                          // the reader stands on the last token of the value, not after it
        return latitude is double lat && longitude is double lon ? new Place(lat, lon) : throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, Place value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.Latitude);
        writer.WriteNumberValue(value.Longitude);
        writer.WriteEndArray();
    }

    private static double ReadNumber(ref Utf8JsonReader reader)
    {
        Require(reader.Read() && reader.TokenType == JsonTokenType.Number);
        return reader.GetDouble();
    }

    private static void Require(bool condition)
    {
        if (!condition)
        {
            throw new JsonException();
        }
    }
}

[JsonConverter(typeof(OptionConverter<>))]                         // an open generic type: new in .NET 11
readonly record struct Option<T>(bool HasValue, T? Value)
{
    public static Option<T> Of(T value) => new(true, value);
    public override string ToString() => HasValue ? $"set to {Value?.ToString() ?? "null"}" : "not mentioned";
}

sealed class OptionConverter<T> : JsonConverter<Option<T>>
{
    public override Option<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        new(true, JsonSerializer.Deserialize<T>(ref reader, options));

    public override void Write(Utf8JsonWriter writer, Option<T> value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, value.Value, options);
}
