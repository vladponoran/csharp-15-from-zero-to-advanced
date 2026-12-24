// Exercise 25.2: an object pool
var pool = new Pool<Scratchpad>(capacity: 2);

Scratchpad first = pool.Rent();
Scratchpad second = pool.Rent();
first.Use();
second.Use();
pool.Return(first);
Scratchpad again = pool.Rent();                            // the returned object comes back
again.Use();
Console.WriteLine($"same object: {ReferenceEquals(first, again)}, used {again.Uses} times");
Console.WriteLine($"created {pool.Created}, available {pool.Available}");

pool.Return(again);
pool.Return(second);
pool.Return(new Scratchpad());                             // the pool is full: this one is dropped
Console.WriteLine($"created {pool.Created}, available {pool.Available}");

try
{
    pool.Return(null!);
}
catch (ArgumentNullException e)
{
    Console.WriteLine(e.Message);
}

class Pool<T> where T : class, new()
{
    private readonly T[] unused;
    private int available;

    public Pool(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        unused = new T[capacity];
    }

    public int Created { get; private set; }
    public int Available => available;

    public T Rent()
    {
        if (available > 0)
        {
            T item = unused[--available];
            unused[available] = null!;                 // the pool no longer refers to it
            return item;
        }
        Created++;
        return new T();
    }

    public void Return(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (available < unused.Length)
        {
            unused[available++] = item;
        }
    }
}

class Scratchpad
{
    public int Uses { get; private set; }
    public void Use() => Uses++;
}
