// Listing 24.21: a generic method inside a generic class
var titles = new Shelf<string>();
titles.Add("Dune");
titles.Add("Emma");
titles.Add("Walden");

var years = new Shelf<int>();
years.Add(1965);
years.Add(1815);

Shelf<Pair<string, int>> pairs = titles.ZipWith(years);   // T = string, TOther = int
for (int i = 0; i < pairs.Count; i++)
{
    Console.WriteLine(pairs.Get(i));
}

record Pair<TFirst, TSecond>(TFirst First, TSecond Second);

class Shelf<T>
{
    private T[] items = new T[4];
    private int count;

    public int Count => count;

    public void Add(T item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[count++] = item;
    }

    public T Get(int index) =>
        (uint)index < (uint)count ? items[index] : throw new ArgumentOutOfRangeException(nameof(index));

    public Shelf<Pair<T, TOther>> ZipWith<TOther>(Shelf<TOther> other)
    {
        var result = new Shelf<Pair<T, TOther>>();
        int shorter = Math.Min(count, other.Count);
        for (int i = 0; i < shorter; i++)
        {
            result.Add(new Pair<T, TOther>(items[i], other.Get(i)));
        }
        return result;
    }
}
