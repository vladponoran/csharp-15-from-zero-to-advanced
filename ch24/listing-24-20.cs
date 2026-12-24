// Listing 24.20: comparing values of type T without knowing T
int[] years = [1965, 1854, 1974];
string[] titles = ["Emma", "Dune", "Walden"];
DateOnly[] dates = [new(2027, 1, 6), new(2026, 12, 24)];

Console.WriteLine($"largest year:  {Ranking.Largest(years)}");
Console.WriteLine($"largest title: {Ranking.Largest(titles)}");
Console.WriteLine($"latest date:   {Ranking.Largest(dates):yyyy-MM-dd}");
Console.WriteLine($"years sorted:  {Ranking.IsSorted(years)}, Emma counted {Ranking.Count(titles, "Emma")} time(s)");

try
{
    Ranking.Largest(new[] { new Note("b"), new Note("a") });
}
catch (ArgumentException e)
{
    Console.WriteLine($"Note: {e.Message}");
}

try
{
    Ranking.Largest(new object[] { "Dune", 1965 });
}
catch (ArgumentException e)
{
    Console.WriteLine($"object: {e.Message}");
}

class Note(string text)
{
    public string Text { get; } = text;
}

static class Ranking
{
    public static T Largest<T>(T[] items)
    {
        T best = items[0];
        for (int i = 1; i < items.Length; i++)
        {
            if (Comparer<T>.Default.Compare(items[i], best) > 0)
            {
                best = items[i];
            }
        }
        return best;
    }

    public static bool IsSorted<T>(T[] items)
    {
        for (int i = 1; i < items.Length; i++)
        {
            if (Comparer<T>.Default.Compare(items[i - 1], items[i]) > 0)
            {
                return false;
            }
        }
        return true;
    }

    public static int Count<T>(T[] items, T value)
    {
        int count = 0;
        foreach (T item in items)
        {
            if (EqualityComparer<T>.Default.Equals(item, value))
            {
                count++;
            }
        }
        return count;
    }
}
