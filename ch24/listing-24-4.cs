// Listing 24.4: one generic class, many constructed types
var dates = new Shelf<DateOnly>();
dates.Add(new DateOnly(2027, 1, 6));
dates.Add(new DateOnly(2027, 2, 3));

var grids = new Shelf<int[]>();
grids.Add([1, 2, 3]);
grids.Add([4, 5]);

var shelves = new Shelf<Shelf<string>>();
var fiction = new Shelf<string>();
fiction.Add("Dune");
fiction.Add("Emma");
shelves.Add(fiction);

var maybeTitles = new Shelf<string?>();
maybeTitles.Add("Walden");
maybeTitles.Add(null);                             // allowed: the element type is string?

var maybeYears = new Shelf<int?>();
maybeYears.Add(1854);
maybeYears.Add(null);                              // allowed: the element type is int?

Console.WriteLine($"dates:   {dates.Get(1):yyyy-MM-dd}, {dates.Count} items");
Console.WriteLine($"grids:   second array has {grids.Get(1).Length} elements");
Console.WriteLine($"shelves: first shelf holds {shelves.Get(0).Count} titles, {shelves.Get(0).Get(1)} last");
Console.WriteLine($"titles:  {maybeTitles.Get(0)}, {maybeTitles.Get(1) ?? "(none)"}");
Console.WriteLine($"years:   {maybeYears.Get(0)}, {maybeYears.Get(1)?.ToString() ?? "(none)"}");

class Shelf<T>
{
    private T[] items = new T[2];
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
}
