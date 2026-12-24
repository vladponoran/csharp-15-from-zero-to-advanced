// Listing 25.11: an interface constraint: IComparable<T>
int[] years = [1965, 1854, 1974];
string[] titles = ["Emma", "Dune", "Walden"];
DateOnly[] dates = [new(2026, 12, 24), new(2027, 1, 6)];

Console.WriteLine($"largest year:  {Ranking.Largest(years)}");
Console.WriteLine($"largest title: {Ranking.Largest(titles)}");
Console.WriteLine($"dates sorted:  {Ranking.IsSorted(dates)}, years sorted: {Ranking.IsSorted(years)}");
Console.WriteLine($"clamped:       {Ranking.Clamp(2031, 1900, 2027)}, {Ranking.Clamp("Aesop", "B", "Y")}");
Console.WriteLine($"largest stamp: {Ranking.Largest([new Stamp(3), new Stamp(12), new Stamp(7)])}");
// Ranking.Largest(new[] { new Note("b"), new Note("a") });   // error CS0311: Note is not IComparable<Note>

static class Ranking
{
    public static T Largest<T>(T[] items) where T : IComparable<T>
    {
        T best = items[0];
        for (int i = 1; i < items.Length; i++)
        {
            if (items[i].CompareTo(best) > 0)          // a member of the interface, called on a T
            {
                best = items[i];
            }
        }
        return best;
    }

    public static bool IsSorted<T>(T[] items) where T : IComparable<T>
    {
        for (int i = 1; i < items.Length; i++)
        {
            if (items[i - 1].CompareTo(items[i]) > 0)
            {
                return false;
            }
        }
        return true;
    }

    public static T Clamp<T>(T value, T min, T max) where T : IComparable<T> =>
        value.CompareTo(min) < 0 ? min : value.CompareTo(max) > 0 ? max : value;
}

readonly record struct Stamp(int Value) : IComparable<Stamp>
{
    public int CompareTo(Stamp other) => Value.CompareTo(other.Value);
}

class Note(string text)
{
    public string Text { get; } = text;
}
