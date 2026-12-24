// Listing 24.3: one generic shelf for every element type
var years = new Shelf<int>();
years.Add(1965);
years.Add(1969);
years.Add(1974);
// years.Add("1974");                              // error CS1503: a string is not an int

var titles = new Shelf<string>();
titles.Add("Dune");
titles.Add("The Left Hand of Darkness");
titles.Add("The Dispossessed");

int total = 0;
for (int i = 0; i < years.Count; i++)
{
    total += years.Get(i);                         // no cast: Get returns an int
}
Console.WriteLine($"{years.Count} years, total {total}");
Console.WriteLine($"{titles.Count} titles, the longest has {Longest(titles)} characters");

var numbers = new Shelf<int>(1000);
long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    numbers.Add(i);                                // stored as int, no boxing
}
long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"adding 1000 ints allocated {bytes} bytes");

static int Longest(Shelf<string> shelf)
{
    int longest = 0;
    for (int i = 0; i < shelf.Count; i++)
    {
        longest = Math.Max(longest, shelf.Get(i).Length);   // Get returns a string
    }
    return longest;
}

class Shelf<T>
{
    private T[] items;
    private int count;

    public Shelf(int capacity = 2) => items = new T[capacity];

    public int Count => count;

    public void Add(T item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[count++] = item;
    }

    public T Get(int index)
    {
        if ((uint)index >= (uint)count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        return items[index];
    }
}
