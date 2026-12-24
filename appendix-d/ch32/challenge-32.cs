// Challenge 32: a hash join and a full join written by hand, checked against LINQ's
using System.Globalization;
using System.Runtime.InteropServices;
// Dictionary<TKey, TValue> requires TKey : notnull; these joins never put a null key into one,
// because null keys are skipped before they reach the dictionary, so the nullability warning is silenced.
#pragma warning disable CS8714

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Member[] members = [new(1, "Ana"), new(2, "Ion"), new(3, "Maria"), new(null, "Guest"), new(2, "Ion Jr")];
Loan[] loans = [new(2, "Emma"), new(1, "Dune"), new(9, "Kim"), new(null, "Atlas"), new(2, "Ulysses")];

var counter = new CountingComparer();
var nested = members.NestedJoin(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m.Name}+{l.Title}", counter);
Show("nested loops", nested, counter);
var hashed = members.HashJoin(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m.Name}+{l.Title}", counter);
Show("hash join", hashed, counter);
var linq = members.Join(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m.Name}+{l.Title}", counter);
Show("LINQ Join", linq, counter);
Console.WriteLine($"same as LINQ: nested {nested.SequenceEqual(linq)}, hash {hashed.SequenceEqual(linq)}");

var full = members.MyFullJoin(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m?.Name ?? "-"}+{l?.Title ?? "-"}", counter);
Show("my FullJoin", full, counter);
var linqFull = members.FullJoin(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m?.Name ?? "-"}+{l?.Title ?? "-"}", counter);
Show("LINQ FullJoin", linqFull, counter);
Console.WriteLine($"same as LINQ: {full.SequenceEqual(linqFull)}");

// A bigger test: 300 members, 3000 loans
Member[] many = [.. Enumerable.Range(1, 300).Select(i => new Member(i, $"M{i}"))];
Loan[] manyLoans = [.. Enumerable.Range(1, 3000).Select(i => new Loan(i % 400 + 1, $"B{i}"))];
counter.Reset();
int pairs = many.NestedJoin(manyLoans, m => m.Id, l => l.MemberId, (m, l) => 0, counter).Count();
Console.WriteLine($"300 x 3000, nested: {pairs} pairs, {counter.Equal:N0} Equals calls, {counter.Hashes:N0} hash codes");
counter.Reset();
pairs = many.HashJoin(manyLoans, m => m.Id, l => l.MemberId, (m, l) => 0, counter).Count();
Console.WriteLine($"300 x 3000, hash:   {pairs} pairs, {counter.Equal:N0} Equals calls, {counter.Hashes:N0} hash codes");

static void Show(string label, IEnumerable<string> pairs, CountingComparer counter)
{
    counter.Reset();
    string text = string.Join(" ", pairs);
    Console.WriteLine($"{label,-13} {text}  [Equals {counter.Equal}, hash codes {counter.Hashes}]");
}

static class Joins
{
    extension<TOuter>(IEnumerable<TOuter> outer)
    {
        // Every pair compared: |outer| x |inner| comparisons. Null keys never match, as in SQL and in LINQ.
        public IEnumerable<TResult> NestedJoin<TInner, TKey, TResult>(IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKey, Func<TInner, TKey> innerKey,
            Func<TOuter, TInner, TResult> result, IEqualityComparer<TKey> comparer)
        {
            foreach (TOuter o in outer)
            {
                TKey key = outerKey(o);
                if (key is null)
                {
                    continue;
                }
                foreach (TInner i in inner)
                {
                    TKey other = innerKey(i);
                    if (other is not null && comparer.Equals(key, other))
                    {
                        yield return result(o, i);
                    }
                }
            }
        }

        // The inner sequence is read once into a hash table (a lookup); each outer key is then one lookup.
        public IEnumerable<TResult> HashJoin<TInner, TKey, TResult>(IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKey, Func<TInner, TKey> innerKey,
            Func<TOuter, TInner, TResult> result, IEqualityComparer<TKey> comparer)
        {
            Dictionary<TKey, List<TInner>>? table = null;
            foreach (TOuter o in outer)
            {
                table ??= Build(inner, innerKey, comparer);          // only when the first outer item arrives
                TKey key = outerKey(o);
                if (key is not null && table.TryGetValue(key, out List<TInner>? matches))
                {
                    foreach (TInner i in matches)
                    {
                        yield return result(o, i);
                    }
                }
            }
        }

        // Every outer item in order, with its matches or alone; then the inner items that matched nothing.
        public IEnumerable<TResult> MyFullJoin<TInner, TKey, TResult>(IEnumerable<TInner> inner,
            Func<TOuter, TKey> outerKey, Func<TInner, TKey> innerKey,
            Func<TOuter?, TInner?, TResult> result, IEqualityComparer<TKey> comparer)
        {
            List<TInner> innerItems = [.. inner];
            Dictionary<TKey, List<int>> table = new(comparer);
            for (int n = 0; n < innerItems.Count; n++)
            {
                TKey key = innerKey(innerItems[n]);
                if (key is not null)
                {
                    ref List<int>? positions = ref CollectionsMarshal.GetValueRefOrAddDefault(table, key, out _);
                    (positions ??= []).Add(n);                       // one hash code per key, as in section 26.2
                }
            }
            bool[] matched = new bool[innerItems.Count];
            foreach (TOuter o in outer)
            {
                TKey key = outerKey(o);
                if (key is not null && table.TryGetValue(key, out List<int>? positions))
                {
                    foreach (int n in positions)
                    {
                        matched[n] = true;
                        yield return result(o, innerItems[n]);
                    }
                }
                else
                {
                    yield return result(o, default);
                }
            }
            for (int n = 0; n < innerItems.Count; n++)
            {
                if (!matched[n])
                {
                    yield return result(default, innerItems[n]);
                }
            }
        }
    }

    private static Dictionary<TKey, List<TInner>> Build<TInner, TKey>(IEnumerable<TInner> inner,
        Func<TInner, TKey> innerKey, IEqualityComparer<TKey> comparer)
    {
        var table = new Dictionary<TKey, List<TInner>>(comparer);
        foreach (TInner i in inner)
        {
            TKey key = innerKey(i);
            if (key is not null)
            {
                ref List<TInner>? list = ref CollectionsMarshal.GetValueRefOrAddDefault(table, key, out _);
                (list ??= []).Add(i);
            }
        }
        return table;
    }
}

// Counts how often a join compares keys and computes hash codes.
sealed class CountingComparer : IEqualityComparer<int?>
{
    public int Equal { get; private set; }
    public int Hashes { get; private set; }
    public void Reset() => (Equal, Hashes) = (0, 0);
    public bool Equals(int? x, int? y)
    {
        Equal++;
        return x == y;
    }
    public int GetHashCode(int? key)
    {
        Hashes++;
        return key.GetHashCode();
    }
}

record Member(int? Id, string Name);
record Loan(int? MemberId, string Title);
