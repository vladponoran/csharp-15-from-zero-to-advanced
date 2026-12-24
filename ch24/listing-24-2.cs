// Listing 24.2: one shelf for everything, built on object
var years = new ObjectShelf();
years.Add(1965);
years.Add(1969);
years.Add("1974");                                 // a string slips in: the compiler cannot tell

int total = 0;
for (int i = 0; i < years.Count; i++)
{
    try
    {
        total += (int)years.Get(i);                // a cast is needed to get an int back
    }
    catch (InvalidCastException e)
    {
        Console.WriteLine($"item {i}: {e.Message}");
    }
}
Console.WriteLine($"total of the years that are ints: {total}");

var numbers = new ObjectShelf(1000);
long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    numbers.Add(i);                                // every int is boxed
}
long boxed = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"adding 1000 ints allocated {boxed} bytes");

class ObjectShelf
{
    private object[] items;
    private int count;

    public ObjectShelf(int capacity = 2) => items = new object[capacity];

    public int Count => count;

    public void Add(object item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[count++] = item;
    }

    public object Get(int index)
    {
        if ((uint)index >= (uint)count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        return items[index];
    }
}
