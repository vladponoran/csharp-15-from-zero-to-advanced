// Listing 25.27: converting between numeric types in generic code
using System.Globalization;
using System.Numerics;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] pages = [412, 232, 353];
decimal[] fines = [0.10m, 2.50m, 0.45m];

Console.WriteLine($"average pages as double: {Stats.Average<int, double>(pages)}");
Console.WriteLine($"average pages as int:    {Stats.Average<int, int>(pages)}");
Console.WriteLine($"average fine as decimal: {Stats.Average<decimal, decimal>(fines)}");

Console.WriteLine($"300 to byte:   truncating {byte.CreateTruncating(300)}, saturating {byte.CreateSaturating(300)}");
Console.WriteLine($"-7 to byte:    truncating {byte.CreateTruncating(-7)}, saturating {byte.CreateSaturating(-7)}");
Console.WriteLine($"3.9 to int:    checked {int.CreateChecked(3.9)}, saturating {int.CreateSaturating(3.9)}");
Console.WriteLine($"1e10 to int:   saturating {int.CreateSaturating(1e10)}, truncating {int.CreateTruncating(1e10)}");
Console.WriteLine($"NaN to int:    saturating {int.CreateSaturating(double.NaN)}");
foreach (double value in new[] { 300.0, double.NaN })
{
    try
    {
        Console.WriteLine(Stats.Convert<double, byte>(value));
    }
    catch (OverflowException e)
    {
        Console.WriteLine($"{value} to byte, checked: {e.Message}");
    }
}

static class Stats
{
    public static TResult Average<T, TResult>(T[] values)
        where T : INumber<T>
        where TResult : INumber<TResult>
    {
        T total = T.Zero;
        foreach (T value in values)
        {
            total += value;
        }
        return TResult.CreateChecked(total) / TResult.CreateChecked(values.Length);
    }

    public static TTo Convert<TFrom, TTo>(TFrom value)
        where TFrom : INumberBase<TFrom>
        where TTo : INumberBase<TTo> => TTo.CreateChecked(value);
}
