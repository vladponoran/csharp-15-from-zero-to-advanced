// Exercise 25.4: generic statistics
using System.Globalization;
using System.Numerics;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] pages = [412, 232, 352, 474];
double[] hours = [1.5, 2.0, 0.5, 4.0];
decimal[] fines = [0.10m, 2.50m, 0.45m];

var (fewest, most) = Statistics.MinMax(pages);
Console.WriteLine($"pages: {fewest}..{most}, mean {Statistics.Mean<int, double>(pages)}, " +
                  $"deviation {Statistics.StandardDeviation(ToDoubles(pages)):0.00}");
Console.WriteLine($"hours: {Statistics.MinMax(hours)}, mean {Statistics.Mean<double, double>(hours)}, " +
                  $"deviation {Statistics.StandardDeviation(hours):0.000}");
Console.WriteLine($"fines: {Statistics.MinMax(fines)}, mean {Statistics.Mean<decimal, decimal>(fines):0.0000}");
Console.WriteLine($"float deviation: {Statistics.StandardDeviation(new float[] { 2, 4, 4, 4, 5, 5, 7, 9 })}");
// Statistics.StandardDeviation(fines);                 // error CS0315: decimal has no IRootFunctions<decimal>

try
{
    Statistics.MinMax(Array.Empty<int>());
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

static double[] ToDoubles(int[] values)
{
    var result = new double[values.Length];
    for (int i = 0; i < values.Length; i++)
    {
        result[i] = values[i];
    }
    return result;
}

static class Statistics
{
    public static (T Min, T Max) MinMax<T>(T[] values) where T : INumber<T>
    {
        ArgumentOutOfRangeException.ThrowIfZero(values.Length);
        T min = values[0], max = values[0];
        foreach (T value in values)
        {
            min = T.Min(min, value);
            max = T.Max(max, value);
        }
        return (min, max);
    }

    public static TResult Mean<T, TResult>(T[] values)
        where T : INumber<T>
        where TResult : INumber<TResult>
    {
        ArgumentOutOfRangeException.ThrowIfZero(values.Length);
        T total = T.Zero;
        foreach (T value in values)
        {
            total += value;
        }
        return TResult.CreateChecked(total) / TResult.CreateChecked(values.Length);
    }

    public static T StandardDeviation<T>(T[] values) where T : INumber<T>, IRootFunctions<T>
    {
        T mean = Mean<T, T>(values);
        T squares = T.Zero;
        foreach (T value in values)
        {
            T difference = value - mean;
            squares += difference * difference;
        }
        return T.Sqrt(squares / T.CreateChecked(values.Length));
    }
}
