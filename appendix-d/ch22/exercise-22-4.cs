// Exercise 22.4: a union of int and double that never boxes
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Measure[] values = [3, 2.5, -7, 0.125];
foreach (Measure value in values)
{
    Console.WriteLine($"{value,-14} doubled: {value.Doubled(),-14} as double: {value.AsDouble()}");
}
Measure empty = default;
Console.WriteLine($"default: {empty}, is null: {empty is null}, HasValue: {empty.HasValue}");

Console.WriteLine($"bytes, hand-written union: {Allocated(useDeclared: false)}");
Console.WriteLine($"bytes, declared union:     {Allocated(useDeclared: true)}");

static long Allocated(bool useDeclared)
{
    double sum = 0;
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < 1000; i++)
    {
        if (useDeclared)
        {
            Number n;
            if (i % 2 == 0) n = i; else n = i / 2.0;    // an int, then a double
            sum += n switch { int k => k, double d => d };
        }
        else
        {
            Measure m;
            if (i % 2 == 0) m = i; else m = i / 2.0;
            sum += m switch { int k => k, double d => d };
        }
    }
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

union Number(int, double);

[Union]
readonly struct Measure : IUnion
{
    private readonly long bits;          // the int, or the bits of the double
    private readonly byte tag;           // 0 = empty, 1 = int, 2 = double

    public Measure(int value) => (bits, tag) = (value, 1);
    public Measure(double value) => (bits, tag) = (BitConverter.DoubleToInt64Bits(value), 2);

    public object? Value => tag switch
    {
        1 => (int)bits,
        2 => BitConverter.Int64BitsToDouble(bits),
        _ => null,
    };

    public bool HasValue => tag != 0;

    public bool TryGetValue(out int value)
    {
        value = tag == 1 ? (int)bits : 0;
        return tag == 1;
    }

    public bool TryGetValue(out double value)
    {
        value = tag == 2 ? BitConverter.Int64BitsToDouble(bits) : 0;
        return tag == 2;
    }

    public Measure Doubled() => this switch
    {
        int i => i * 2,
        double d => d * 2,
        null => default(Measure),
    };

    public double AsDouble() => this switch
    {
        int i => i,
        double d => d,
        null => double.NaN,
    };

    public override string ToString() => this switch
    {
        int i => $"{i} (int)",
        double d => $"{d} (double)",
        null => "(empty)",
    };
}
