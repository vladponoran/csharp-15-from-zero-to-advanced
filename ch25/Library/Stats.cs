using System.Numerics;

namespace Library;

public static class Stats
{
    public static T Sum<T>(T[] values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
    {
        T total = T.AdditiveIdentity;
        foreach (T value in values)
        {
            total += value;
        }
        return total;
    }

    public static TResult Average<T, TResult>(T[] values)
        where T : INumber<T>
        where TResult : INumber<TResult>
    {
        ArgumentOutOfRangeException.ThrowIfZero(values.Length);
        return TResult.CreateChecked(Sum(values)) / TResult.CreateChecked(values.Length);
    }

    public static int[] PagesOf(IReadOnlyStore<Publication> store)
    {
        var pages = new int[store.Count];
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i] = store[i].Pages;
        }
        return pages;
    }
}
