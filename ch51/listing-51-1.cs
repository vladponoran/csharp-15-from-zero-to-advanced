// Listing 51.1: the same method, called again and again
using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int[] pages = [.. Enumerable.Range(0, 2_000).Select(i => 80 + i * 7919 % 900)];
int calls = 0;
foreach (int until in (int[])[1, 2, 10, 100, 1_000, 10_000, 100_000])
{
    int first = calls + 1;
    long start = Stopwatch.GetTimestamp();
    while (calls < until)
    {
        LongBooks(pages);
        calls++;
    }
    double micros = Stopwatch.GetElapsedTime(start).TotalMicroseconds / (until - first + 1);
    Console.WriteLine($"calls {first,6} to {until,6}: {micros,8:0.00} µs each");
}

static int LongBooks(int[] pages)
{
    int count = 0;
    foreach (int number in pages)
    {
        if (number > 500)
        {
            count++;
        }
    }
    return count;
}
