using System.Collections.Immutable;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Library;

// A line of the journal: the moment, the command in its strict form, and what was typed if it looked different.
//     2027-03-26T15:30:00Z lend 978-0141439587 to 2 # Lend emma to Ion
// The lines of older versions have no remark, and those of the first one no moment either.
public sealed partial record JournalEntry(DateTimeOffset? At, string Command, string? Typed = null)
{
    private const string Form = "yyyy-MM-dd'T'HH:mm:ss'Z'";                   // always UTC, whole seconds, 20 characters

    [GeneratedRegex("""
        ^ (?: (?<at> [0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}:[0-9]{2}Z ) \ )?
          (?<command> .*? )
          (?: \ \#\  (?<typed> .* ) )? \z
        """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex Line { get; }

    public override string ToString() =>
        (At is DateTimeOffset at ? $"{at.UtcDateTime.ToString(Form, CultureInfo.InvariantCulture)} " : "")
        + Command
        + (Typed is null ? "" : $" # {Typed}");

    public static JournalEntry Parse(string line)
    {
        GroupCollection g = Line.Match(line).Groups;
        string? typed = g["typed"].Success ? g["typed"].Value : null;
        if (!g["at"].Success)
        {
            return new(null, g["command"].Value, typed);
        }
        return DateTimeOffset.TryParseExact(g["at"].Value, Form, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset at)
            ? new(at, g["command"].Value, typed)
            : new(null, line);                                                // the form of a moment, but not a real one
    }
}

// A text file that only grows: one line for each command. Every line is given to the operating system at once,
// so a program that breaks down loses at most the line that it was writing.
public sealed class Journal : IDisposable
{
    private readonly StreamWriter writer;

    public Journal(string path)
    {
        var stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        try
        {
            stream.SetLength(EndOfLastLine(stream));                          // a line without its end was never finished
            stream.Position = 0;
            using (var reader = new StreamReader(stream, leaveOpen: true))
            {
                Earlier = [.. reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(JournalEntry.Parse)];
            }
            writer = new StreamWriter(stream) { NewLine = "\n", AutoFlush = true };      // the position is at the end
        }
        catch
        {
            stream.Dispose();                                                 // nobody else could: there is no object yet
            throw;
        }
    }

    // What the file contained when it was opened.
    public ImmutableArray<JournalEntry> Earlier { get; }

    public void Write(JournalEntry entry)
    {
        if (entry.ToString().Any(char.IsControl))
        {
            throw new ArgumentException("an entry is a single line", nameof(entry));
        }
        writer.WriteLine(entry);
    }

    public void Dispose() => writer.Dispose();                                // closes the stream as well

    // The position after the last line feed, looked for from the end. In UTF-8, the byte 10 is never part of another character.
    private static long EndOfLastLine(FileStream stream)
    {
        for (long position = stream.Length; position > 0; position--)
        {
            stream.Position = position - 1;
            if (stream.ReadByte() == '\n')
            {
                return position;
            }
        }
        return 0;
    }
}
