using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Lectern.Storage;

// A text file that only grows: a header, and then one line of JSON for each entry.
// While it is open, other programs may read it, but nobody else can write into it.
public sealed class EventFile : IEventStore, IDisposable
{
    private static readonly Header expected = new("lectern", 1);

    // The options of the attribute, and letters such as ș and é as they are. An encoder cannot be named in an attribute.
    private static readonly LecternJson json =
        new(new JsonSerializerOptions(LecternJson.Default.Options) { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) });

    private readonly FileStream stream;
    private readonly List<Entry> entries;

    private EventFile(FileStream stream, List<Entry> entries) => (this.stream, this.entries) = (stream, entries);

    public IReadOnlyList<Entry> Entries => entries;

    // A damaged file is a Problem, and it is not changed. A file that is locked or protected is an exception.
    public static Result<EventFile> Open(string path)
    {
        // Without a buffer: a line that could not be written must not be tried again in secret, when the file is closed.
        var stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read, bufferSize: 0);
        EventFile? opened = null;
        try
        {
            byte[] content = new byte[stream.Length];
            stream.ReadExactly(content);
            byte[] first = Line(JsonSerializer.SerializeToUtf8Bytes(expected, json.Header));
            if (content.Length < first.Length && first.AsSpan().StartsWith(content))
            {
                stream.SetLength(0);                                            // a new file, or the power failed during the very first line
                stream.Write(first);
                stream.Flush(flushToDisk: true);
                return opened = new EventFile(stream, []);
            }
            var entries = new List<Entry>();
            if (Read(content, entries) is Problem(var message))
            {
                return new Problem($"{Path.GetFileName(path)}, {message}");
            }
            // What follows the last line feed was never finished, and nobody has been told that it happened.
            stream.SetLength(content.LastIndexOf((byte)'\n') + 1);
            return opened = new EventFile(stream, entries);
        }
        finally
        {
            if (opened is null)
            {
                stream.Dispose();                                               // nobody else could: there is no object
            }
        }
    }

    public void Append(Entry entry)
    {
        byte[] line = Line(JsonSerializer.SerializeToUtf8Bytes(entry, json.Entry));
        long end = stream.Length;
        try
        {
            stream.Write(line);
            stream.Flush(flushToDisk: true);                                    // it is on the disk, and not only on its way
        }
        catch (IOException)
        {
            stream.SetLength(end);                                              // half a line would damage the next one
            throw;
        }
        entries.Add(entry);
    }

    public void Dispose() => stream.Dispose();

    private static byte[] Line(byte[] text) => [.. text, (byte)'\n'];

    // Returns the first problem, or null.
    private static Problem? Read(ReadOnlySpan<byte> content, List<Entry> entries)
    {
        int number = 0;
        while (content.IndexOf((byte)'\n') is >= 0 and var end)
        {
            number++;
            ReadOnlySpan<byte> line = content[..end];
            content = content[(end + 1)..];
            try
            {
                if (number == 1)
                {
                    Header? header = JsonSerializer.Deserialize(line, json.Header);
                    if (header != expected)
                    {
                        return new Problem(header?.Format == expected.Format
                            ? $"line 1: version {header.Version} is unknown, this program reads version {expected.Version}"
                            : "line 1: this is not a file of Lectern");
                    }
                    continue;
                }
                Entry? entry = JsonSerializer.Deserialize(line, json.Entry);
                if (entry is null || entry.Events.Contains(null!))              // the options do not look at the elements of an array
                {
                    return new Problem($"line {number}: something is null");
                }
                entries.Add(entry);
            }
            catch (Exception e) when (e is JsonException or NotSupportedException)
            {
                return new Problem(number == 1 ? "line 1: this is not a file of Lectern" : $"line {number}: {e.Message.Split(" Path:")[0]}");
            }
        }
        return number == 0 ? new Problem("line 1: this is not a file of Lectern") : null;
    }
}
