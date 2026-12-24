// Everything that .NET 10 lacks and this project needs. When .NET 10 is no longer a target, delete this file.
#if !NET10_0_OR_GREATER
#error The library needs .NET 10 or later.
#endif

#if !NET11_0_OR_GREATER
namespace System.Runtime.CompilerServices
{
    // The compiler looks for these three when it translates union and closed.
    internal interface IUnion
    {
        object? Value { get; }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
    internal sealed class UnionAttribute : Attribute;

    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    internal sealed class IsClosedTypeAttribute : Attribute
    {
        public Type[] DerivedTypes { get; set; } = [];
    }
}

namespace Library
{
    internal static class OlderLinq
    {
        // Like Enumerable.FullJoin of .NET 11: first the outer items in their order, then the inner ones without a partner, key by key.
        public static IEnumerable<TResult> FullJoin<TOuter, TInner, TKey, TResult>(
            this IEnumerable<TOuter> outer, IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector,
            Func<TOuter?, TInner?, TResult> resultSelector, IEqualityComparer<TKey>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(outer);                         // here, and not in Join: an iterator would check too late
            ArgumentNullException.ThrowIfNull(inner);
            ArgumentNullException.ThrowIfNull(outerKeySelector);
            ArgumentNullException.ThrowIfNull(innerKeySelector);
            ArgumentNullException.ThrowIfNull(resultSelector);
            return Join(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);
        }

        private static IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(
            IEnumerable<TOuter> outer, IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKey, Func<TInner, TKey> innerKey,
            Func<TOuter?, TInner?, TResult> result, IEqualityComparer<TKey>? comparer)
        {
            using IEnumerator<TOuter> rows = outer.GetEnumerator();
            if (!rows.MoveNext())                                             // nothing on the left: the inner items keep their own order
            {
                foreach (TInner item in inner)
                {
                    yield return result(default, item);
                }
                yield break;
            }
            ILookup<TKey, TInner> partners = inner.ToLookup(innerKey, comparer);
            var matched = new HashSet<TKey>(comparer);
            do
            {
                TOuter item = rows.Current;
                TKey key = outerKey(item);
                if (key is null || !partners.Contains(key))                   // null has no partner, not even another null
                {
                    yield return result(item, default);
                    continue;
                }
                matched.Add(key);
                foreach (TInner partner in partners[key])
                {
                    yield return result(item, partner);
                }
            }
            while (rows.MoveNext());
            foreach (IGrouping<TKey, TInner> rest in partners.Where(group => group.Key is null || !matched.Contains(group.Key)))
            {
                foreach (TInner item in rest)
                {
                    yield return result(default, item);
                }
            }
        }
    }
}
#endif
