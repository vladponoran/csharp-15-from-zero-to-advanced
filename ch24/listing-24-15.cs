// Listing 24.15: generic methods in a non-generic class
string first = "Dune", second = "Emma";
ArrayTools.Swap(ref first, ref second);            // T is inferred: string
Console.WriteLine($"{first}, {second}");

int low = 1, high = 9;
ArrayTools.Swap<int>(ref low, ref high);            // T given explicitly
Console.WriteLine($"{low}, {high}");

string[] stars = ArrayTools.Repeat("*", 5);
Console.WriteLine(string.Join("", stars));

int[] years = [1965, 1969, 1974, 1969];
Console.WriteLine($"1969 is at index {ArrayTools.IndexOf(years, 1969)}");
Console.WriteLine($"2001 is at index {ArrayTools.IndexOf(years, 2001)}");
Console.WriteLine($"last title: {ArrayTools.LastOr(new[] { "Dune", "Emma" }, "none")}");
Console.WriteLine($"last of none: {ArrayTools.LastOr(Array.Empty<string>(), "none")}");

static class ArrayTools
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temporary = a;
        a = b;
        b = temporary;
    }

    public static T[] Repeat<T>(T value, int count)
    {
        var result = new T[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = value;
        }
        return result;
    }

    public static int IndexOf<T>(T[] items, T value)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (EqualityComparer<T>.Default.Equals(items[i], value))
            {
                return i;
            }
        }
        return -1;
    }

    public static T LastOr<T>(T[] items, T fallback) => items.Length > 0 ? items[^1] : fallback;
}
