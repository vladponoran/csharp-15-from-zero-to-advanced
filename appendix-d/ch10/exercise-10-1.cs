// Exercise 10.1 (solution): statistics of an array
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Report([4, 8, 15, 16, 23, 42]);
Report([7, 3, 9]);
Report([5]);

static void Report(int[] values)
{
    int min = values[0], max = values[0];
    long sum = 0;
    foreach (int v in values)
    {
        if (v < min) { min = v; }
        if (v > max) { max = v; }
        sum += v;
    }
    double average = (double)sum / values.Length;

    int[] sorted = [.. values];                     // sort a copy, not the caller's array
    Array.Sort(sorted);
    int n = sorted.Length;
    double median = n % 2 == 1 ? sorted[n / 2] : (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;

    Console.WriteLine($"[{string.Join(", ", values)}]: min {min}, max {max}, average {average:F2}, median {median}");
}
