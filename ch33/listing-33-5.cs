// Listing 33.5: operators for ordered sequences: OrderByNatural, and ThenBy... built on CreateOrderedEnumerable
string[] files = ["part10.txt", "Part2.txt", "part1.txt", "appendix.txt", "part2b.txt", "Part1.txt"];

// Ordinal order compares character by character: "part10" comes before "part2"
Console.WriteLine($"Order(Ordinal): {string.Join(" ", files.Order(StringComparer.Ordinal))}");

// Our OrderByNatural returns an IOrderedEnumerable, so LINQ's ThenBy can extend it
var natural = files.OrderByNatural(f => f).ThenBy(f => f, StringComparer.Ordinal);
Console.WriteLine($"OrderByNatural: {string.Join(" ", natural)}");

// Our ThenByLength extends any ordered sequence, LINQ's or ours, exactly as ThenBy does
var byFirst = files.OrderBy(f => char.ToLowerInvariant(f[0])).ThenByLength(f => f).ThenBy(f => f, StringComparer.Ordinal);
Console.WriteLine($"ThenByLength:   {string.Join(" ", byFirst)}");

// ThenBy is nothing more than a call of CreateOrderedEnumerable
var a = files.OrderBy(f => f.Length).ThenByDescending(f => f, StringComparer.Ordinal);
var b = files.OrderBy(f => f.Length).CreateOrderedEnumerable(f => f, StringComparer.Ordinal, descending: true);
Console.WriteLine($"same order: {a.SequenceEqual(b)}; types: {a.GetType().Name}, {b.GetType().Name}");

static class OrderingOperators
{
    extension<T>(IEnumerable<T> source)
    {
        public IOrderedEnumerable<T> OrderByNatural(Func<T, string> keySelector) =>
            source.OrderBy(keySelector, NaturalComparer.Instance);
    }

    extension<T>(IOrderedEnumerable<T> source)
    {
        public IOrderedEnumerable<T> ThenByLength(Func<T, string> keySelector)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(keySelector);
            return source.CreateOrderedEnumerable(item => keySelector(item).Length, null, descending: false);
        }
    }
}

// Compares runs of digits by their value and everything else without regard to case
sealed class NaturalComparer : IComparer<string>
{
    public static readonly NaturalComparer Instance = new();

    public int Compare(string? x, string? y)
    {
        if (x is null || y is null)
        {
            return x is null ? (y is null ? 0 : -1) : 1;
        }
        int i = 0, j = 0;
        while (i < x.Length && j < y.Length)
        {
            if (char.IsAsciiDigit(x[i]) && char.IsAsciiDigit(y[j]))
            {
                int startX = i, startY = j;
                while (i < x.Length && char.IsAsciiDigit(x[i]))
                {
                    i++;
                }
                while (j < y.Length && char.IsAsciiDigit(y[j]))
                {
                    j++;
                }
                int byValue = long.Parse(x[startX..i]).CompareTo(long.Parse(y[startY..j]));
                if (byValue != 0)
                {
                    return byValue;
                }
            }
            else
            {
                int byChar = char.ToLowerInvariant(x[i]).CompareTo(char.ToLowerInvariant(y[j]));
                if (byChar != 0)
                {
                    return byChar;
                }
                i++;
                j++;
            }
        }
        return (x.Length - i).CompareTo(y.Length - j);
    }
}
