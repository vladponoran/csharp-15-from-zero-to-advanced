using System.Collections.Immutable;
using System.Globalization;

namespace Library;

// A line of the journal: a command, and the moment at which it was given. The lines of the first version have no moment.
public sealed record JournalEntry(DateTimeOffset? At, string Command)
{
    private const string Form = "yyyy-MM-dd'T'HH:mm:ss'Z'";                   // always UTC, whole seconds, 20 characters

    public override string ToString() =>
        At is DateTimeOffset at ? $"{at.UtcDateTime.ToString(Form, CultureInfo.InvariantCulture)} {Command}" : Command;

    public static JournalEntry Parse(string line) =>
        line.Split(' ', 2) is [var moment, var command]
            && DateTimeOffset.TryParseExact(moment, Form, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset at)
            ? new(at, command) : new(null, line);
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
        if (entry.Command.AsEnumerable().Any(char.IsControl))
        {
            throw new ArgumentException("a command is a single line", nameof(entry));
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
