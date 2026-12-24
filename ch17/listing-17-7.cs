// Listing 17.7: What a virtual call costs: non-virtual, virtual, and virtual through a sealed class
using System.Diagnostics;

const int Rounds = 200_000;
Item[] mixed = new Item[1000];
Item[] booksAsItems = new Item[1000];
Dvd[] dvds = new Dvd[1000];
for (int i = 0; i < mixed.Length; i++)
{
    mixed[i] = i % 2 == 0 ? new Book(1) : new Dvd(1);   // two classes, alternating
    booksAsItems[i] = new Book(1);                     // one class behind the Item type
    dvds[i] = new Dvd(1);                              // a sealed class, known statically
}

Console.WriteLine("milliseconds  non-virtual  virtual, 1 class  virtual, 2 classes  sealed");
for (int round = 1; round <= 3; round++)
{
    Console.WriteLine($"round {round}      {NonVirtual(mixed),11}  {Virtual(booksAsItems),16}  " +
        $"{Virtual(mixed),18}  {ThroughSealed(dvds),6}");
}

static long NonVirtual(Item[] items)
{
    Stopwatch watch = Stopwatch.StartNew();
    long sum = 0;
    for (int r = 0; r < Rounds; r++)
    {
        foreach (Item item in items) { sum += item.Weight(); }
    }
    return Check(sum, items.Length, watch);
}

static long Virtual(Item[] items)
{
    Stopwatch watch = Stopwatch.StartNew();
    long sum = 0;
    for (int r = 0; r < Rounds; r++)
    {
        foreach (Item item in items) { sum += item.Fee(); }
    }
    return Check(sum, items.Length, watch);
}

static long ThroughSealed(Dvd[] items)
{
    Stopwatch watch = Stopwatch.StartNew();
    long sum = 0;
    for (int r = 0; r < Rounds; r++)
    {
        foreach (Dvd item in items) { sum += item.Fee(); }
    }
    return Check(sum, items.Length, watch);
}

static long Check(long sum, int length, Stopwatch watch)
{
    long elapsed = watch.ElapsedMilliseconds;
    if (sum != (long)Rounds * length)                   // using the sum keeps the loop from being removed
    {
        throw new InvalidOperationException("wrong sum");
    }
    return elapsed;
}

class Item(int weight)
{
    private readonly int weight = weight;

    public int Weight() => weight;                      // not virtual
    public virtual int Fee() => weight;                 // virtual
}

class Book(int weight) : Item(weight)
{
    public override int Fee() => Weight();
}

sealed class Dvd(int weight) : Item(weight)
{
    public override int Fee() => Weight();
}
