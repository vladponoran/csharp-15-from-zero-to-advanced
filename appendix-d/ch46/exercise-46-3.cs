#!/usr/bin/env dotnet
#:property Optimize=true
// Exercise 46.3: a journal read with views
using System.Globalization;

string[] journal =
[
    "2027-03-26 09:05 lend 978-0441013593 Ana",
    "2027-03-26 09:40 return 978-0441013593 Ana",
    "2027-03-26 10:00 lend 978-0141439587 Ion",
    "2027-03-26 10:15 lend",
    "yesterday lend 978-0141439587 Ion",
    "2027-03-27 09:00 lend 978-0141183633 Ana Maria",
];

foreach (string line in journal)
{
    Console.WriteLine(Entry.TryParse(line, out Entry entry)
        ? $"{entry.At:MM-dd HH:mm} {(entry.IsLoan ? "loan" : "end")} of {entry.Isbn} by [{entry.Member}]"
        : $"refused: {line}");
}

LoansOf(journal, "Ana");
long before = GC.GetAllocatedBytesForCurrentThread();
int loans = LoansOf(journal, "Ana");
long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"Ana: {loans} loan, {bytes} bytes allocated");

static int LoansOf(ReadOnlySpan<string> journal, ReadOnlySpan<char> member)
{
    int count = 0;
    foreach (string line in journal)
    {
        count += Entry.TryParse(line, out Entry entry) && entry.IsLoan && entry.Member.SequenceEqual(member) ? 1 : 0;
    }
    return count;
}

// One line, seen in parts. It is a view, so it does not live longer than the line
readonly ref struct Entry
{
    public DateTime At { get; private init; }
    public bool IsLoan { get; private init; }
    public ReadOnlySpan<char> Isbn { get; private init; }
    public ReadOnlySpan<char> Member { get; private init; }

    public static bool TryParse(ReadOnlySpan<char> line, out Entry entry)
    {
        entry = default;
        if (line.Length < 17 || line[16] != ' '
            || !DateTime.TryParseExact(line[..16], "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime at))
        {
            return false;
        }
        ReadOnlySpan<char> rest = line[17..];
        ReadOnlySpan<char> verb = Take(ref rest), isbn = Take(ref rest);
        if (verb is not ("lend" or "return") || isbn.IsEmpty || rest.IsEmpty)
        {
            return false;
        }
        entry = new Entry { At = at, IsLoan = verb is "lend", Isbn = isbn, Member = rest };
        return true;
    }

    // Returns the text before the next space, and moves the view behind it
    private static ReadOnlySpan<char> Take(scoped ref ReadOnlySpan<char> rest)
    {
        int end = rest.IndexOf(' ');
        ReadOnlySpan<char> part = end < 0 ? rest : rest[..end];
        rest = end < 0 ? default : rest[(end + 1)..];
        return part;
    }
}
