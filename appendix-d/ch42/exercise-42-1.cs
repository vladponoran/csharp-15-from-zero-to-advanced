// Exercise 42.1: settings that are written by hand
using System.Text.Json;
using System.Text.Json.Serialization;

string folder = Directory.CreateDirectory("files-ex-42-1").FullName, path = Path.Combine(folder, "settings.json");
Show("no file");
Write("{}");
Show("an empty object");
Write("""
    {
      // the branch in the north
      "library": "North",
      "loanDays": 28,
      "mail": { "server": "mail.example.com" },
    }
    """);
Show("a part");
Write("""
    {
      "library": "North",
      "loandays": 28
    }
    """);
Show("a wrong name");
Write("""
    {
      "library": "North",
      "mail": { "port": "twenty-five" }
    }
    """);
Show("a wrong value");
Write("""{ "loanDays": 0, "mail": { "server": null } }""");
Show("null");
Write("""{ "loanDays": 0, "mail": { "port": 99999 } }""");
Show("impossible numbers");

Settings.Save(path, new Settings { Theme = Theme.Dark });
Console.WriteLine(File.ReadAllText(path));
Show("saved");
Directory.Delete(folder, recursive: true);

void Write(string text) => File.WriteAllText(path, text);

void Show(string title)
{
    var (settings, problem) = Settings.Load(path);
    Console.WriteLine($"{title}: {problem ?? $"{settings!.Library}, {settings.LoanDays} days, {settings.Theme}, {settings.Mail.Server}:{settings.Mail.Port}"}");
}

enum Theme { Light, Dark }

sealed record MailSettings
{
    public string Server { get; init; } = "localhost";
    public int Port { get; init; } = 25;
}

sealed record Settings
{
    public string Library { get; init; } = "Main";
    public int LoanDays { get; init; } = 21;
    public Theme Theme { get; init; } = Theme.Light;
    public MailSettings Mail { get; init; } = new();

    // The settings, or a sentence for the person who has written the file.
    public static (Settings? Settings, string? Problem) Load(string path)
    {
        Settings settings;
        try
        {
            using FileStream stream = File.OpenRead(path);
            settings = JsonSerializer.Deserialize(stream, SettingsContext.Default.Settings) ?? new Settings();
        }
        catch (FileNotFoundException)
        {
            return (new Settings(), null);                         // a program should start without any settings
        }
        catch (JsonException e)
        {
            return (null, $"line {e.LineNumber + 1}, {e.Path}: {e.Message.Split(" Path:")[0]}");
        }
        string[] problems = [.. settings.Check()];
        return problems.Length == 0 ? (settings, null) : (null, string.Join("; ", problems));
    }

    public static void Save(string path, Settings settings)
    {
        string temporary = path + ".new";
        File.WriteAllText(temporary, JsonSerializer.Serialize(settings, SettingsContext.Default.Settings));
        File.Move(temporary, path, overwrite: true);
    }

    private IEnumerable<string> Check()
    {
        if (LoanDays is < 1 or > 365)
        {
            yield return $"loanDays is {LoanDays}, and should be between 1 and 365";
        }
        if (Mail.Port is < 1 or > 65_535)
        {
            yield return $"mail.port is {Mail.Port}, and should be between 1 and 65535";
        }
    }
}

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true, WriteIndented = true,
    ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, RespectNullableAnnotations = true, AllowDuplicateProperties = false)]
[JsonSerializable(typeof(Settings))]
partial class SettingsContext : JsonSerializerContext;
