using System.Numerics;

namespace Library;

// The library's own LINQ operators, written like LINQ's: checks at the call, work at enumeration.
public static class Sequences
{
    extension<T>(IEnumerable<T> source)
    {
        // Every intermediate result of a left fold: running totals, running maxima.
        public IEnumerable<TAccumulate> Scan<TAccumulate>(TAccumulate seed, Func<TAccumulate, T, TAccumulate> func)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(func);
            return ScanIterator(source, seed, func);

            static IEnumerable<TAccumulate> ScanIterator(IEnumerable<T> source, TAccumulate state, Func<TAccumulate, T, TAccumulate> func)
            {
                foreach (T item in source)
                {
                    state = func(state, item);
                    yield return state;
                }
            }
        }

        // A collection as it is, or a copy of a query: what an operator needs before reading items more than once.
        public IReadOnlyList<T> Materialize() => source as IReadOnlyList<T> ?? [.. source];
    }

    extension<T>(IEnumerable<T> source) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
    {
        // The sum of any type with + and a zero, such as Money, which LINQ's Sum does not add.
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
}
