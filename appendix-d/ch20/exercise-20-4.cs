// Exercise 20.4: statistics and a histogram returned as tuples
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double[] temperatures = [12.5, 14.0, 9.8, 17.2, 21.4, 19.9, 15.1, 11.3, 8.7, 13.6,
                         22.8, 18.4, 16.0, 10.2, 14.9, 20.5, 17.7, 12.0, 15.5, 19.1];

var (count, min, max, mean, stdDev) = Stats(temperatures);
Console.WriteLine($"count {count}, min {min}, max {max}, mean {mean:0.00}, std. dev. {stdDev:0.00}");

foreach (var (from, to, n) in Histogram(temperatures, 5))
{
    Console.WriteLine($"{from,5:0.0} - {to,5:0.0}  {new string('#', n)} {n}");
}

(min, max) = (max, min);                          // the swap idiom
Console.WriteLine($"after the swap: min {min}, max {max}");

Console.WriteLine($"two calls equal: {Stats(temperatures) == Stats(temperatures)}");
Console.WriteLine($"different data:  {Stats(temperatures) == Stats([1.0, 2.0])}");

static (int Count, double Min, double Max, double Mean, double StdDev) Stats(double[] values)
{
    double min = values[0], max = values[0], sum = 0;
    foreach (double v in values)
    {
        min = Math.Min(min, v);
        max = Math.Max(max, v);
        sum += v;
    }
    double mean = sum / values.Length;
    double squares = 0;
    foreach (double v in values)
    {
        squares += (v - mean) * (v - mean);
    }
    return (values.Length, min, max, mean, Math.Sqrt(squares / values.Length));
}

static (double From, double To, int Count)[] Histogram(double[] values, int buckets)
{
    var (_, min, max, _, _) = Stats(values);
    double width = (max - min) / buckets;
    (double From, double To, int Count)[] result = new (double, double, int)[buckets];
    for (int i = 0; i < buckets; i++)
    {
        result[i] = (min + i * width, min + (i + 1) * width, 0);
    }
    foreach (double v in values)
    {
        int index = Math.Min((int)((v - min) / width), buckets - 1);   // the maximum goes into the last bucket
        result[index].Count++;
    }
    return result;
}
