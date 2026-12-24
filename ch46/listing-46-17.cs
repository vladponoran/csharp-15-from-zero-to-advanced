#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.17: reading numbers without cutting strings
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string[] lines = [.. Enumerable.Range(0, 100_000).Select(i => $"978-0441013593;Main street;{i % 50};{i % 7}")];

Measure("Split", lines, line => int.Parse(line.Split(';')[2]));
Measure("Substring", lines, line =>
{
    int start = line.IndexOf(';', line.IndexOf(';') + 1) + 1;
    return int.Parse(line.Substring(start, line.IndexOf(';', start) - start));
});
Measure("a span", lines, line =>
{
    ReadOnlySpan<char> rest = line;
    rest = rest[(rest.IndexOf(';') + 1)..];
    rest = rest[(rest.IndexOf(';') + 1)..];
    return int.Parse(rest[..rest.IndexOf(';')]);
});
Measure("Split of a span", lines, line =>
{
    Span<Range> fields = stackalloc Range[5];                  // where the fields are, not what they are
    ReadOnlySpan<char> text = line;
    return text.Split(fields, ';') == 4 ? int.Parse(text[fields[2]]) : throw new FormatException(line);
});

static void Measure(string name, string[] lines, Func<string, int> copiesOf)
{
    copiesOf(lines[0]);
    long before = GC.GetAllocatedBytesForCurrentThread();
    int sum = 0;
    foreach (string line in lines)
    {
        sum += copiesOf(line);
    }
    Console.WriteLine($"{name,-16} {sum:N0} copies, {GC.GetAllocatedBytesForCurrentThread() - before,12:N0} bytes of garbage");
}
