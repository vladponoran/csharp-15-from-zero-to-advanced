// Listing 30.20: pure and impure functions, and what caching does to an impure one
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Pure: the result depends only on the argument, and nothing else changes
static decimal Fine(int daysLate) => Math.Min(Math.Max(daysLate, 0) * 0.25m, 10m);
Console.WriteLine($"pure:   Fine(9) = {Fine(9)}, again {Fine(9)}");

// static, but not pure: it reads static state that can change
Func<int, decimal> fineByRate = static days => days * Rates.PerDay;
Console.WriteLine($"impure: fineByRate(9) = {fineByRate(9)}");
Rates.PerDay = 0.50m;
Console.WriteLine($"impure: fineByRate(9) = {fineByRate(9)} after the rate changed");

// Impure because it changes its argument: the caller's list is sorted behind its back
List<string> shelf = ["Emma", "Dune", "Walden"];
string first = FirstAlphabeticallyBySorting(shelf);
Console.WriteLine($"first: {first}; the caller's list is now: {string.Join(", ", shelf)}");
List<string> shelf2 = ["Emma", "Dune", "Walden"];
Console.WriteLine($"first: {FirstAlphabetically(shelf2)}; the caller's list is still: {string.Join(", ", shelf2)}");

// Caching is correct only for pure functions
Rates.PerDay = 0.25m;
Func<int, decimal> cachedPure = Memo.Memoize<int, decimal>(Fine);
Func<int, decimal> cachedImpure = Memo.Memoize(fineByRate);
Console.WriteLine($"cached: pure {cachedPure(9)}, impure {cachedImpure(9)}");
Rates.PerDay = 1.00m;
Console.WriteLine($"rate is now 1: pure {cachedPure(9)}, impure cached {cachedImpure(9)}, impure real {fineByRate(9)}");

static string FirstAlphabeticallyBySorting(List<string> titles)
{
    titles.Sort(StringComparer.Ordinal);               // a side effect on the caller's list
    return titles[0];
}

static string FirstAlphabetically(IReadOnlyList<string> titles)
{
    string best = titles[0];                           // local variables may change: nobody sees them
    for (int i = 1; i < titles.Count; i++)
    {
        if (string.CompareOrdinal(titles[i], best) < 0)
        {
            best = titles[i];
        }
    }
    return best;
}

static class Rates
{
    public static decimal PerDay = 0.25m;
}

static class Memo
{
    public static Func<T, TResult> Memoize<T, TResult>(Func<T, TResult> function) where T : notnull
    {
        Dictionary<T, TResult> cache = [];
        return x =>
        {
            if (!cache.TryGetValue(x, out TResult? result))
            {
                result = function(x);
                cache.Add(x, result);
            }
            return result;
        };
    }
}
