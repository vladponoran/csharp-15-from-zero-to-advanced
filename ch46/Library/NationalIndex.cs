using System.Runtime.InteropServices;

namespace Library;

public sealed record IndexReport(NationalIndex Index, int Lines, int Refused);

// Which book exists how often in the country. Hundreds of thousands of numbers, and not one string.
public sealed class NationalIndex
{
    private readonly Entry[] entries;                                         // sorted by the number, each number once

    private NationalIndex(Entry[] entries) => this.entries = entries;

    public int Count => entries.Length;

    public int CopiesOf(IsbnCode code)
    {
        int index = entries.AsSpan().BinarySearch(new Entry(code, 0));
        return index >= 0 ? entries[index].Copies : 0;
    }

    // Each line: number;title;copies. The titles are not needed here. A line that cannot be used is counted and skipped.
    public static IndexReport Read(TextReader source)
    {
        var found = new List<Entry>();
        int lines = 0, refused = 0;
        using var reader = new LineReader(source);
        while (reader.TryRead(out ReadOnlySpan<char> line))
        {
            lines++;
            if (TryParse(line, out Entry entry))
            {
                found.Add(entry);
            }
            else
            {
                refused++;
            }
        }
        Span<Entry> all = CollectionsMarshal.AsSpan(found);                   // the list does not grow any more
        all.Sort();
        return new(new NationalIndex(all[..Merge(all)].ToArray()), lines, refused);
    }

    private static bool TryParse(ReadOnlySpan<char> line, out Entry entry)
    {
        var fields = new FieldReader(line);
        int copies = 0;
        bool good = fields.TryRead(out var number) & fields.TryRead(out _) & fields.TryRead(out var amount)
            && !fields.TryRead(out _) && !fields.IsBroken
            && int.TryParse(amount, out copies) && copies >= 0;
        entry = default;
        if (!good || !IsbnCode.TryParse(number, out IsbnCode code))
        {
            return false;
        }
        entry = new Entry(code, copies);
        return true;
    }

    // Adds up what belongs to the same number, in place, and returns how many entries are left.
    private static int Merge(Span<Entry> sorted)
    {
        int count = 0;
        foreach (ref readonly Entry entry in sorted)
        {
            if (count > 0 && sorted[count - 1].Code == entry.Code)
            {
                sorted[count - 1].Copies += entry.Copies;
            }
            else
            {
                sorted[count++] = entry;
            }
        }
        return count;
    }

    // 16 bytes in the array itself
    private struct Entry(IsbnCode code, int copies) : IComparable<Entry>
    {
        public readonly IsbnCode Code = code;
        public int Copies = copies;

        public readonly int CompareTo(Entry other) => Code.CompareTo(other.Code);
    }
}
