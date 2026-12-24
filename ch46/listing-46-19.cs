// Listing 46.19: list patterns on spans
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int[] pages = [.. Enumerable.Range(1, 2_000)];

long before = GC.GetAllocatedBytesForCurrentThread();
int total = SumOfArray(pages);
long arrays = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
total -= SumOfSpan(pages);
long spans = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"difference: {total}, with arrays: {arrays:N0} bytes, with spans: {spans} bytes");

Console.WriteLine($"{Describe("978-0441013593")}, {Describe("0-441-01359-7")}, {Describe("Dune")}, {Describe("")}");

Span<int> row = [1, 2, 3, 4];
if (row is [_, .. var inner, _])
{
    inner.Clear();                                             // the slice is a view, so this changes the row
}
Console.WriteLine($"the row: {string.Join(" ", row.ToArray())}");

static int SumOfArray(int[] values) => values is [var first, .. var rest] ? first + SumOfArray(rest) : 0;

static int SumOfSpan(ReadOnlySpan<int> values) => values is [var first, .. var rest] ? first + SumOfSpan(rest) : 0;

static string Describe(ReadOnlySpan<char> number) => number switch
{
    [] => "nothing",
    ['9', '7', '8' or '9', '-', .. var rest] => $"13 digits, {rest.Length} of them after the prefix",
    [>= '0' and <= '9', ..] => "perhaps an old number",
    _ => "no number",
};
