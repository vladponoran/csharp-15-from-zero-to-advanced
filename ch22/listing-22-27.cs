// Listing 22.27: a union of value types that does not box
using System.Runtime.CompilerServices;

Quantity q = 42;
Console.WriteLine("q is int i:");
if (q is int i) Console.WriteLine($"  -> {i}");
Console.WriteLine("q is null:");
Console.WriteLine($"  -> {q is null}");
Console.WriteLine("q switch:");
Console.WriteLine($"  -> {Describe(q)}");
Console.WriteLine("q.Value:");
Console.WriteLine($"  -> {q.Value}");
Console.WriteLine("q is IComparable:");
Console.WriteLine($"  -> {q is IComparable}");      // no TryGetValue fits: Value, and a box
Console.WriteLine("q is object:");
Console.WriteLine($"  -> {q is object}");           // a null test in disguise: HasValue

Quantity.Trace = false;
Console.WriteLine($"bytes for 1000 values, hand-written: {Measure(1000)}");
Console.WriteLine($"bytes for 1000 values, declared:     {MeasureDeclared(1000)}");

static string Describe(Quantity quantity) => quantity switch
{
    int count => $"{count} items",
    bool flag => flag ? "some" : "none",
};

static long Measure(int count)
{
    long total = 0, before = GC.GetAllocatedBytesForCurrentThread();
    for (int n = 0; n < count; n++)
    {
        Quantity value = n;                         // stored in an int field: no box
        if (value is int number) total += number;   // TryGetValue: no box
    }
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

static long MeasureDeclared(int count)
{
    long total = 0, before = GC.GetAllocatedBytesForCurrentThread();
    for (int n = 0; n < count; n++)
    {
        Declared value = n;                         // boxed into the object? property
        if (value is int number) total += number;
    }
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

union Declared(int, bool);

[Union]
public readonly struct Quantity : IUnion
{
    public static bool Trace = true;

    private readonly int number;
    private readonly bool flag;
    private readonly byte tag;                      // 0 = empty, 1 = int, 2 = bool

    public Quantity(int value) => (number, tag) = (value, 1);
    public Quantity(bool value) => (flag, tag) = (value, 2);

    public object? Value
    {
        get
        {
            Log("Value");
            return tag switch { 1 => number, 2 => flag, _ => null };   // boxes
        }
    }

    public bool HasValue { get { Log("HasValue"); return tag != 0; } }

    public bool TryGetValue(out int value)
    {
        Log("TryGetValue(out int)");
        value = number;
        return tag == 1;
    }

    public bool TryGetValue(out bool value)
    {
        Log("TryGetValue(out bool)");
        value = flag;
        return tag == 2;
    }

    private static void Log(string member)
    {
        if (Trace) Console.WriteLine($"  calls {member}");
    }
}
