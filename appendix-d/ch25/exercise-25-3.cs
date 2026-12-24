// Exercise 25.3: covariant sources and contravariant sinks
var arrivals = new Conveyor<Book>();
arrivals.Put(new Book("Dune"));
arrivals.Put(new Book("Emma"));
var shelf = new Conveyor<Publication>();

int moved = Pipe.Move<Book>(arrivals, shelf);          // ISink<Publication> used as ISink<Book>
Console.WriteLine($"moved {moved} with T = Book, shelf holds {shelf.Count}");

arrivals.Put(new Book("Walden"));
moved = Pipe.Move<Publication>(arrivals, shelf);       // ISource<Book> used as ISource<Publication>
Console.WriteLine($"moved {moved} with T = Publication, shelf holds {shelf.Count}");

while (shelf.HasMore)
{
    Console.WriteLine($"  {shelf.Take()}");
}

object numbers = new Conveyor<int>();
Console.WriteLine($"Conveyor<int> is ISource<object>: {numbers is ISource<object>}");

interface ISource<out T>
{
    bool HasMore { get; }
    T Take();
}

interface ISink<in T>
{
    void Put(T item);
}

class Conveyor<T> : ISource<T>, ISink<T>
{
    private T[] items = new T[4];
    private int first;                                 // index of the next item to take
    private int count;

    public int Count => count;
    public bool HasMore => count > 0;

    public void Put(T item)
    {
        if (count == items.Length)
        {
            var larger = new T[items.Length * 2];
            for (int i = 0; i < count; i++)
            {
                larger[i] = items[(first + i) % items.Length];
            }
            items = larger;
            first = 0;
        }
        items[(first + count) % items.Length] = item;
        count++;
    }

    public T Take()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("The conveyor is empty.");
        }
        T item = items[first];
        items[first] = default!;
        first = (first + 1) % items.Length;
        count--;
        return item;
    }
}

static class Pipe
{
    public static int Move<T>(ISource<T> from, ISink<T> to)
    {
        int moved = 0;
        while (from.HasMore)
        {
            to.Put(from.Take());
            moved++;
        }
        return moved;
    }
}

record Publication(string Title);
record Book(string Title) : Publication(Title);
