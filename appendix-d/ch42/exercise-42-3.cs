// Exercise 42.3: a log of events in JSON Lines
using System.Text.Json;
using System.Text.Json.Serialization;

string folder = Directory.CreateDirectory("files-ex-42-3").FullName, path = Path.Combine(folder, "events.jsonl");
EventLog.Append(path, new Lent("Dune", "Ana"), new Lent("Emma\nor Ema", "Ion"), new Returned("Dune", 4));
File.AppendAllText(path, """{"type":"stolen","title":"Kim"}""" + "\n");                    // from a newer version
File.AppendAllText(path, """{"type":"lent","title":"Ki""");                                // the program was switched off
EventLog.Append(path, new Lent("Ulysses", "Mia"));
Console.Write(File.ReadAllText(path));

int lent = 0, daysLate = 0;
foreach (var (number, entry, problem) in EventLog.Read(path))
{
    switch (entry)
    {
        case Lent:
            lent++;
            break;
        case Returned(_, var days):
            daysLate += days;
            break;
        case null:
            Console.WriteLine($"line {number}: {problem}");
            break;
    }
}
Console.WriteLine($"lent: {lent}, days late: {daysLate}");
Directory.Delete(folder, recursive: true);

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Lent), "lent")]
[JsonDerivedType(typeof(Returned), "returned")]
closed record DeskEvent(string Title);
sealed record Lent(string Title, string Reader) : DeskEvent(Title);
sealed record Returned(string Title, int DaysLate) : DeskEvent(Title);

static class EventLog
{
    public static void Append(string path, params DeskEvent[] events)
    {
        using var stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        if (stream.Length > 0)
        {
            stream.Seek(-1, SeekOrigin.End);
            if (stream.ReadByte() != '\n')
            {
                stream.WriteByte((byte)'\n');                      // the unfinished line stays alone, and damages no other
            }
        }
        foreach (DeskEvent e in events)
        {
            JsonSerializer.Serialize(stream, e, EventContext.Default.DeskEvent);
            stream.WriteByte((byte)'\n');
        }
    }

    public static IEnumerable<(int Number, DeskEvent? Event, string? Problem)> Read(string path)
    {
        foreach (var (index, line) in File.ReadLines(path).Index())
        {
            var (e, problem) = Parse(line);
            yield return (index + 1, e, problem);
        }
    }

    private static (DeskEvent? Event, string? Problem) Parse(string line)
    {
        try
        {
            return JsonSerializer.Deserialize(line, EventContext.Default.DeskEvent) is DeskEvent e ? (e, null) : (null, "null is not an event");
        }
        catch (Exception e) when (e is JsonException or NotSupportedException)
        {
            return (null, e.Message.Split(" Path:")[0]);
        }
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(DeskEvent))]
partial class EventContext : JsonSerializerContext;
