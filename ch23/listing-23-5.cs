// Listing 23.5: extension methods on a struct: by value, by ref and by in
Counter counter = new Counter();

counter.AddByValue(5);                           // works on a copy
Console.WriteLine($"after AddByValue(5):   {counter.Value}");

counter.AddInPlace(5);                           // works on the variable itself
Console.WriteLine($"after AddInPlace(5):   {counter.Value}");

Console.WriteLine($"Describe (in):         {counter.Describe()}");

static class CounterExtensions
{
    // The receiver is a copy of the caller's struct: the change is lost
    public static void AddByValue(this Counter counter, int amount) => counter.Value += amount;

    // ref this: the receiver is the caller's variable
    public static void AddInPlace(ref this Counter counter, int amount) => counter.Value += amount;

    // in this: passed by reference, but read-only
    public static string Describe(in this Counter counter) => $"Counter at {counter.Value}";
}

struct Counter
{
    public int Value;
}
