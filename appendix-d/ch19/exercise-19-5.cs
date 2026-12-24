// Exercise 19.5: find the boxing
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Count = 100_000;

Measurement[] measurements = new Measurement[Count];
for (int i = 0; i < Count; i++)
{
    measurements[i] = new Measurement(i % 50);
}

long before = GC.GetAllocatedBytesForCurrentThread();
double slow = SumSlow(measurements);
long slowBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
double fast = SumFast(measurements);
long fastBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"SumSlow: {slow}, {slowBytes:N0} bytes allocated");
Console.WriteLine($"SumFast: {fast}, {fastBytes:N0} bytes allocated");

static double SumSlow(Measurement[] items)
{
    double total = 0;
    foreach (Measurement m in items)
    {
        IValue value = m;                             // 1: boxing to the interface
        object key = m.Value;                         // 2: boxing a double
        if (!key.Equals(0.0))                         // 3: boxing 0.0 for Equals(object)
        {
            total += value.Get();
        }
    }
    return total;
}

static double SumFast(Measurement[] items)
{
    double total = 0;
    foreach (Measurement m in items)
    {
        if (m.Value != 0.0)                           // compares doubles directly
        {
            total += Get(m);                          // a generic method: no box
        }
    }
    return total;
}

static double Get<T>(T item) where T : IValue => item.Get();

interface IValue
{
    double Get();
}

readonly struct Measurement(double value) : IValue
{
    public double Value { get; } = value;

    public double Get() => Value;
}
