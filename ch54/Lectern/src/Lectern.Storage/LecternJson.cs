using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lectern.Storage;

// The first line of every file: what this is, and in which form the other lines are written.
internal sealed record Header(string Format, int Version);

// The form of the file, in one place. Strict: whatever this program does not understand is a reason to stop.
[JsonSourceGenerationOptions(
    JsonSerializerDefaults.Strict,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    Converters = [typeof(EanConverter), typeof(CopyIdConverter), typeof(MemberIdConverter), typeof(MoneyConverter), typeof(MemberKindConverter)])]
[JsonSerializable(typeof(Header))]
[JsonSerializable(typeof(Entry))]
internal sealed partial class LecternJson : JsonSerializerContext;

// Five types that are a single value in the file. What they do not accept is an error in the text, so it is a JsonException.
internal sealed class EanConverter : JsonConverter<Ean>
{
    public override Ean Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Ean.Parse(reader.GetString() ?? "") switch
        {
            Ean ean => ean,
            Problem(var message) => throw new JsonException(message),
        };

    public override void Write(Utf8JsonWriter writer, Ean value, JsonSerializerOptions options) => writer.WriteStringValue(value.Digits);
}

internal sealed class CopyIdConverter : JsonConverter<CopyId>
{
    public override CopyId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => new(reader.GetInt32());

    public override void Write(Utf8JsonWriter writer, CopyId value, JsonSerializerOptions options) => writer.WriteNumberValue(value.Value);
}

internal sealed class MemberIdConverter : JsonConverter<MemberId>
{
    public override MemberId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => new(reader.GetInt32());

    public override void Write(Utf8JsonWriter writer, MemberId value, JsonSerializerOptions options) => writer.WriteNumberValue(value.Value);
}

internal sealed class MoneyConverter : JsonConverter<Money>
{
    public override Money Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        decimal amount = reader.GetDecimal();                                   // the digits as they are written, without a double in between
        try
        {
            return new Money(amount);
        }
        catch (ArgumentOutOfRangeException e)
        {
            throw new JsonException(string.Create(CultureInfo.InvariantCulture, $"{amount} is not an amount of money"), e);
        }
    }

    public override void Write(Utf8JsonWriter writer, Money value, JsonSerializerOptions options) => writer.WriteNumberValue(value.Amount);
}

// The name of the kind, and never a number.
internal sealed class MemberKindConverter() : JsonStringEnumConverter<MemberKind>(JsonNamingPolicy.CamelCase, allowIntegerValues: false);
