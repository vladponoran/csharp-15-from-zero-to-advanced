// Exercise 51.1: a guest book that stays quick
using System.Diagnostics;
using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
long start = Stopwatch.GetTimestamp();
var book = new GuestBook();
for (int i = 0; i < 20_000; i++)
{
    book.Add($"Guest {i % 7_000}", "It was nice here, thank you.");
}
Console.WriteLine($"{book.Guests} guests, {book.Text.Length} characters");
Console.WriteLine($"{Stopwatch.GetElapsedTime(start).TotalMilliseconds:0} ms, {GC.GetTotalAllocatedBytes() / 1e6:0} MB, {GC.CollectionCount(2)} full collections");

public class GuestBook
{
    private readonly StringBuilder text = new();
    private readonly HashSet<string> names = [];

    public int Guests => names.Count;
    public string Text => text.ToString();                                     // a copy each time: ask once, at the end

    public void Add(string name, string remark)
    {
        text.Append(CultureInfo.InvariantCulture, $"{name}: {remark}\n");      // directly into the builder, without a text in between
        names.Add(name);
    }
}
