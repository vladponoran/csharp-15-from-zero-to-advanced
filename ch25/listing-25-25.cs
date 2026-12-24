// Listing 25.25: one Sum for every numeric type
using System.Globalization;
using System.Numerics;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] pages = [412, 232, 352];
double[] weights = [0.45, 0.3, 1.25];
decimal[] fines = [0.10m, 2.50m, 0.40m];
byte[] ratings = [200, 100];

Console.WriteLine($"pages:   {Numbers.Sum(pages)}");
Console.WriteLine($"weights: {Numbers.Sum(weights)}");
Console.WriteLine($"fines:   {Numbers.Sum(fines)}");
Console.WriteLine($"ratings: {Numbers.Sum(ratings)} (a byte wraps around)");

int[] huge = [int.MaxValue, 1];
Console.WriteLine($"unchecked: {Numbers.Sum(huge)}");
try
{
    Console.WriteLine($"checked:   {Numbers.CheckedSum(huge)}");
}
catch (OverflowException e)
{
    Console.WriteLine($"checked:   {e.Message}");
}
Console.WriteLine($"checked double: {Numbers.CheckedSum([double.MaxValue, double.MaxValue])}");

static class Numbers
{
    public static T Sum<T>(T[] values) where T : INumber<T>
    {
        T total = T.Zero;                              // the zero of whatever T is
        foreach (T value in values)
        {
            total += value;                            // the + operator of T
        }
        return total;
    }

    public static T CheckedSum<T>(T[] values) where T : INumber<T>
    {
        T total = T.Zero;
        foreach (T value in values)
        {
            total = checked(total + value);            // the checked + operator of T
        }
        return total;
    }
}
