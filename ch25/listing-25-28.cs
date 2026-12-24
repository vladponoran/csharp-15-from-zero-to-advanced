// Listing 25.28: asking only for the operators that are needed
using System.Globalization;
using System.Numerics;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Money[] fines = [new(0.10m), new(2.50m), new(0.45m)];
Complex[] points = [new(1, 2), new(3, -1)];             // complex numbers have + but no order
int[] pages = [412, 232, 352];

Console.WriteLine($"fines:    total {Totals.Sum(fines)}, mean {Totals.Mean(fines)}");
Console.WriteLine($"points:   total {Totals.Sum(points)}");
Console.WriteLine($"pages:    total {Totals.Sum(pages)}, mean {Totals.Mean(pages)}");
// Totals.Mean(points);                                 // error CS0315: no Complex / int operator
// Numbers.Sum(points) with INumber<T> would fail too: Complex is not an INumber<Complex>

static class Totals
{
    public static T Sum<T>(T[] values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
    {
        T total = T.AdditiveIdentity;                  // zero, for this kind of value
        foreach (T value in values)
        {
            total += value;
        }
        return total;
    }

    public static T Mean<T>(T[] values)
        where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>, IDivisionOperators<T, int, T> =>
        Sum(values) / values.Length;                   // T / int, as the third interface promises
}

readonly record struct Money(decimal Amount) :
    IAdditionOperators<Money, Money, Money>,
    IAdditiveIdentity<Money, Money>,
    IDivisionOperators<Money, int, Money>
{
    public static Money AdditiveIdentity => new(0m);
    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);
    public static Money operator /(Money left, int right) => new(decimal.Round(left.Amount / right, 2));
    public override string ToString() => $"EUR {Amount:0.00}";
}
