using System.Numerics;

namespace Library;

public static class Stats
{
    public static T Sum<T>(List<T> values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
    {
        T total = T.AdditiveIdentity;
        foreach (T value in values)
        {
            total += value;
        }
        return total;
    }

    public static TResult Average<T, TResult>(List<T> values)
        where T : INumber<T>
        where TResult : INumber<TResult>
    {
        ArgumentOutOfRangeException.ThrowIfZero(values.Count);
        return TResult.CreateChecked(Sum(values)) / TResult.CreateChecked(values.Count);
    }

    public static List<int> PagesOf(IReadOnlyStore<Publication> store)
    {
        var pages = new List<int>(store.Count);             // the final size is known: no regrowth
        for (int i = 0; i < store.Count; i++)
        {
            pages.Add(store[i].Pages);
        }
        return pages;
    }
}
