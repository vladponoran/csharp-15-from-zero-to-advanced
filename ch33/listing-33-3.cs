// Listing 33.3: generic operators with generic math: a Total for any type that can be added
using System.Globalization;
using System.Numerics;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Money[] fines = [new(1.75m), new(5.25m), new(0.50m)];
int[] pages = [412, 474, 387];
double[] ratings = [4.5, 3.0, 5.0, 4.0];

// One operator for every type with + and a zero, including Money, which LINQ's Sum refuses (CS1929)
Console.WriteLine($"Total of fines:   {fines.Total()}");
Console.WriteLine($"Total of pages:   {pages.Total()}");
Console.WriteLine($"Total of nothing: {Array.Empty<Money>().Total()}");
Console.WriteLine($"TotalBy(Amount): {fines.TotalBy(f => f.Amount)}");

// Mean needs division too: INumber<T> provides it, and the result keeps the type of the items
Console.WriteLine($"Mean of ratings:  {ratings.Mean()}");
Console.WriteLine($"Mean of pages:    {pages.Mean()}  (an int, like the items)");
Console.WriteLine($"Mean as double:   {pages.Select(p => (double)p).Mean():0.00}");

static class NumericOperators
{
    extension<T>(IEnumerable<T> source) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
    {
        public T Total()
        {
            ArgumentNullException.ThrowIfNull(source);
            T total = T.AdditiveIdentity;
            foreach (T item in source)
            {
                total += item;
            }
            return total;
        }
    }

    extension<TSource>(IEnumerable<TSource> source)
    {
        public TResult TotalBy<TResult>(Func<TSource, TResult> selector)
            where TResult : IAdditionOperators<TResult, TResult, TResult>, IAdditiveIdentity<TResult, TResult> =>
            source.Select(selector).Total();
    }

    extension<T>(IEnumerable<T> source) where T : INumber<T>
    {
        public T Mean()
        {
            ArgumentNullException.ThrowIfNull(source);
            T total = T.Zero, count = T.Zero;
            foreach (T item in source)
            {
                total += item;
                count++;
            }
            return count == T.Zero ? throw new InvalidOperationException("Sequence contains no elements") : total / count;
        }
    }
}

readonly record struct Money(decimal Amount) : IAdditionOperators<Money, Money, Money>, IAdditiveIdentity<Money, Money>
{
    public static Money AdditiveIdentity => new(0m);
    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);
    public override string ToString() => $"EUR {Amount:0.00}";
}
