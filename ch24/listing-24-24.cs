// Listing 24.24: a generic interface, implemented by a generic and a non-generic class
IShelf<int> years = new ArrayShelf<int>();
years.Add(1965);
years.Add(1854);

IShelf<string> titles = new TitleList();
titles.Add("dune");
titles.Add("emma");

Report.Print(years);                               // Print<int>
Report.Print(titles);                              // Print<string>
Console.WriteLine($"first title, as stored: {titles[0]}");

interface IShelf<T>
{
    int Count { get; }
    T this[int index] { get; }
    void Add(T item);
}

class ArrayShelf<T> : IShelf<T>                    // generic class, generic interface
{
    private T[] items = new T[4];
    private int count;

    public int Count => count;
    public T this[int index] => items[index];

    public void Add(T item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[count++] = item;
    }
}

class TitleList : IShelf<string>                   // non-generic class, closed interface
{
    private string[] titles = new string[4];
    private int count;

    public int Count => count;
    public string this[int index] => titles[index];

    public void Add(string item) => titles[count++] = char.ToUpperInvariant(item[0]) + item[1..];
}

static class Report
{
    public static void Print<T>(IShelf<T> shelf)
    {
        Console.Write($"{typeof(T).Name} shelf:");
        for (int i = 0; i < shelf.Count; i++)
        {
            Console.Write($" {shelf[i]}");
        }
        Console.WriteLine();
    }
}
