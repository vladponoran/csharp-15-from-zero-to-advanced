using System.Collections.Immutable;

namespace Library;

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
                Earlier = [.. reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries)];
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
    public ImmutableArray<string> Earlier { get; }

    public void Write(string command)
    {
        if (command.AsEnumerable().Any(char.IsControl))
        {
            throw new ArgumentException("a command is a single line", nameof(command));
        }
        writer.WriteLine(command);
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
