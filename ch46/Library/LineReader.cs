using System.Buffers;

namespace Library;

// Reads a text line by line without creating a string for each line. The buffer is borrowed and grows for a long line.
// A line ends with \n or \r\n. Unlike in ReadLine, a \r alone does not end it.
public sealed class LineReader(TextReader source) : IDisposable
{
    private char[] buffer = ArrayPool<char>.Shared.Rent(4096);
    private int start, end;                                                   // what is in the buffer and has not been delivered
    private bool sourceIsEmpty;

    // The view is valid only until the next call, because the buffer is used again.
    public bool TryRead(out ReadOnlySpan<char> line)
    {
        ObjectDisposedException.ThrowIf(buffer.Length == 0, this);
        int searched = 0;
        while (true)
        {
            ReadOnlySpan<char> waiting = buffer.AsSpan(start..end);
            int length = waiting[searched..].IndexOf('\n');
            if (length >= 0)
            {
                line = WithoutReturn(waiting[..(searched + length)]);
                start += searched + length + 1;
                return true;
            }
            if (sourceIsEmpty)
            {
                line = WithoutReturn(waiting);                                // the last line has no \n behind it
                start = end;
                return !waiting.IsEmpty;
            }
            searched = waiting.Length;
            Fill();
        }
    }

    public void Dispose()
    {
        if (buffer.Length > 0)
        {
            ArrayPool<char>.Shared.Return(buffer);
            buffer = [];
            source.Dispose();
        }
    }

    private static ReadOnlySpan<char> WithoutReturn(ReadOnlySpan<char> line) => line is [.. var text, '\r'] ? text : line;

    // Moves the rest to the front, into a larger array if there is no room, and reads on.
    private void Fill()
    {
        Span<char> rest = buffer.AsSpan(start..end);
        if (rest.Length == buffer.Length)
        {
            char[] larger = ArrayPool<char>.Shared.Rent(2 * buffer.Length);
            rest.CopyTo(larger);
            ArrayPool<char>.Shared.Return(buffer);
            buffer = larger;
        }
        else
        {
            rest.CopyTo(buffer);
        }
        (start, end) = (0, rest.Length);
        int read = source.Read(buffer.AsSpan(end));
        end += read;
        sourceIsEmpty = read == 0;
    }
}
