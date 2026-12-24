// Listing 25.23: variance at run time, and why value types are left out
object books = new Shelf<Book>([new Book("Dune")]);
object years = new Shelf<int>([1965, 1974]);
object tags = new Shelf<Tag>([new Tag("classic")]);

Console.WriteLine($"books is IShelfReader<Publication>:       {books is IShelfReader<Publication>}");
Console.WriteLine($"books is IShelfReader<object>:            {books is IShelfReader<object>}");
Console.WriteLine($"years is IShelfReader<int>:               {years is IShelfReader<int>}");
Console.WriteLine($"years is IShelfReader<object>:            {years is IShelfReader<object>}");
Console.WriteLine($"tags  is IShelfReader<IComparable<Tag>>:  {tags is IShelfReader<IComparable<Tag>>}");

// IShelfReader<object> direct = new Shelf<int>([1]);  // error CS0266: no variance for int

try
{
    var forced = (IShelfReader<object>)years;           // compiles: years is an object
    Console.WriteLine(forced.Get(0));
}
catch (InvalidCastException e)
{
    Console.WriteLine(e.Message);
}

interface IShelfReader<out T>
{
    T Get(int index);
}

class Shelf<T>(T[] items) : IShelfReader<T>
{
    public T Get(int index) => items[index];
}

record Publication(string Title);
record Book(string Title) : Publication(Title);

readonly record struct Tag(string Name) : IComparable<Tag>
{
    public int CompareTo(Tag other) => string.CompareOrdinal(Name, other.Name);
}
