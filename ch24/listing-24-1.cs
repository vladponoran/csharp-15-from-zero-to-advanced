// Listing 24.1: two shelves that differ only in the element type
var years = new YearShelf();
years.Add(1965);
years.Add(1969);
years.Add(1974);

var titles = new TitleShelf();
titles.Add("Dune");
titles.Add("The Left Hand of Darkness");
titles.Add("The Dispossessed");

Console.WriteLine($"{years.Count} years, first {years.Get(0)}, last {years.Get(years.Count - 1)}");
Console.WriteLine($"{titles.Count} titles, first {titles.Get(0)}, last {titles.Get(titles.Count - 1)}");

class YearShelf
{
    private int[] items = new int[2];
    private int count;

    public int Count => count;

    public void Add(int item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[count++] = item;
    }

    public int Get(int index)
    {
        if ((uint)index >= (uint)count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        return items[index];
    }
}

class TitleShelf
{
    private string[] items = new string[2];
    private int count;

    public int Count => count;

    public void Add(string item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[count++] = item;
    }

    public string Get(int index)
    {
        if ((uint)index >= (uint)count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        return items[index];
    }
}
