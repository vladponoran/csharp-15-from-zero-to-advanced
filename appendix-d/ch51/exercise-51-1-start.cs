// Exercise 51.1: a guest book that becomes slower and slower
using System.Diagnostics;
using System.Globalization;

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
    private string text = "";
    private string[] names = [];

    public int Guests => names.Length;
    public string Text => text;

    public void Add(string name, string remark)
    {
        text += $"{name}: {remark}\n";
        if (!names.Contains(name))
        {
            names = [.. names, name];
        }
    }
}
