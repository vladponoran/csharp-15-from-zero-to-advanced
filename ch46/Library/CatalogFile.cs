using System.Collections.Immutable;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace Library;

// What is in the file. The version belongs to the format, not to the program.
public sealed record CatalogDocument(int Version, ImmutableArray<Publication> Publications);

// Strict on purpose: whatever the program does not understand would be lost at the next save.
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    AllowDuplicateProperties = false,
    WriteIndented = true,
    NewLine = "\n")]
[JsonSerializable(typeof(CatalogDocument))]
internal sealed partial class CatalogJson : JsonSerializerContext;

// The catalog as a JSON file that can be read by people and by other programs.
public static class CatalogFile
{
    private const int Version = 2;                                            // 2: with the day on which a publication was added

    // The options of the attribute, and letters such as ș as they are. An encoder cannot be named in an attribute.
    private static readonly CatalogJson json =
        new(new JsonSerializerOptions(CatalogJson.Default.Options) { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) });

    // Whoever opens the file sees the old catalog or the new one, never a part of it.
    public static async Task SaveAsync(string path, IEnumerable<Publication> publications, CancellationToken token = default)
    {
        var document = new CatalogDocument(Version, [.. publications]);
        string temporary = path + ".new";
        try
        {
            await using (FileStream stream = File.Create(temporary))
            {
                await JsonSerializer.SerializeAsync(stream, document, json.CatalogDocument, token);
            }
            File.Move(temporary, path, overwrite: true);
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }

    // A file that is not a catalog, or a damaged one, is a Problem. A missing file, or one that is locked, is an exception.
    public static async Task<Result<ImmutableArray<Publication>>> LoadAsync(string path, CancellationToken token = default)
    {
        string name = Path.GetFileName(path);
        var stream = new MemoryStream(await File.ReadAllBytesAsync(path, token));                 // a stream may begin with a byte order mark
        try
        {
            int? version = VersionOf(stream);
            if (version is not (1 or Version))
            {
                return new Problem(version is null ? $"{name} is not a catalog" : $"{name} has the unknown version {version}");
            }
            stream.Position = 0;
            CatalogDocument document = JsonSerializer.Deserialize(stream, json.CatalogDocument)!;
            int missing = document.Publications.IndexOf(null!);                       // the options do not look at the elements of an array
            return missing < 0 ? document.Publications : new Problem($"{name}: publication {missing + 1} is null");
        }
        catch (JsonException e)
        {
            return new Problem($"{name}, line {e.LineNumber + 1}: {WithoutPosition(e.Message)}");
        }
        catch (NotSupportedException e)                                               // no "kind", or not at the beginning
        {
            return new Problem($"{name}: {WithoutPosition(e.Message)}");
        }
    }

    // The messages end with a path and a position that count from 0. People count from 1.
    private static string WithoutPosition(string message) => message.Split([" Path:", " LineNumber:"], StringSplitOptions.None)[0];

    // Asked first and separately: a newer version may have a form that this program cannot read at all.
    private static int? VersionOf(Stream stream)
    {
        using JsonDocument document = JsonDocument.Parse(stream);
        return document.RootElement.ValueKind == JsonValueKind.Object
            && document.RootElement.TryGetProperty("version", out JsonElement element)
            && element.ValueKind == JsonValueKind.Number
            && element.TryGetInt32(out int version) ? version : null;
    }
}
