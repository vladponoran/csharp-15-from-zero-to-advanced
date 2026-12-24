using System.Collections.Immutable;
using System.Numerics;

namespace Library;

public static class Stats
{
    // LINQ's Sum knows only int, long, float, double and decimal; Aggregate adds any type with + and a zero.
    public static T Sum<T>(IEnumerable<T> values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T> =>
        values.Aggregate(T.AdditiveIdentity, static (total, value) => total + value);

    public static TResult Average<T, TResult>(IReadOnlyCollection<T> values)
        where T : INumber<T>
        where TResult : INumber<TResult>
    {
        ArgumentOutOfRangeException.ThrowIfZero(values.Count);
        return TResult.CreateChecked(Sum(values)) / TResult.CreateChecked(values.Count);
    }

    public static ImmutableArray<int> PagesOf(IReadOnlyList<Publication> items)
    {
        var pages = ImmutableArray.CreateBuilder<int>(items.Count);   // the exact final size
        for (int i = 0; i < items.Count; i++)
        {
            pages.Add(items[i].Pages);
        }
        return pages.MoveToImmutable();                                // hands over the array: no copy
    }
}
