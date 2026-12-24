// Exercise 24.2: generic algorithms on arrays
int[] years = [1965, 1969, 1974, 1969, 1965, 1854];
string[] titles = ["Dune", "Emma", "Walden"];

ArrayAlgorithms.Reverse(titles);
Console.WriteLine($"reversed:   {string.Join(", ", titles)}");

ArrayAlgorithms.Rotate(titles, 1);
Console.WriteLine($"rotated 1:  {string.Join(", ", titles)}");

Console.WriteLine($"1969 occurs {ArrayAlgorithms.CountOf(years, 1969)} times");
Console.WriteLine($"distinct:   {string.Join(", ", ArrayAlgorithms.Distinct(years))}");
Console.WriteLine($"same contents: {ArrayAlgorithms.SameContents(new[] { 'a', 'b' }, ['a', 'b'])}, {ArrayAlgorithms.SameContents(titles, ["Dune"])}");

int[] none = [];
ArrayAlgorithms.Rotate(none, 5);                    // no division by zero
Console.WriteLine($"empty rotated: {none.Length} items");

static class ArrayAlgorithms
{
    public static void Reverse<T>(T[] items)
    {
        for (int i = 0, j = items.Length - 1; i < j; i++, j--)
        {
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    public static void Rotate<T>(T[] items, int steps)
    {
        if (items.Length == 0)
        {
            return;
        }
        steps = ((steps % items.Length) + items.Length) % items.Length;
        T[] copy = [.. items];
        for (int i = 0; i < items.Length; i++)
        {
            items[(i + steps) % items.Length] = copy[i];
        }
    }

    public static int CountOf<T>(T[] items, T value)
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

    public static T[] Distinct<T>(T[] items)
    {
        var result = new T[items.Length];
        int count = 0;
        foreach (T item in items)
        {
            if (CountOf(result[..count], item) == 0)
            {
                result[count++] = item;
            }
        }
        return result[..count];
    }

    public static bool SameContents<T>(T[] first, T[] second)
    {
        if (first.Length != second.Length)
        {
            return false;
        }
        for (int i = 0; i < first.Length; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(first[i], second[i]))
            {
                return false;
            }
        }
        return true;
    }
}
