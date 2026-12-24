// Listing 14.7: the cost of a property: field, property, method, and a call that is not inlined
using System.Diagnostics;
using System.Runtime.CompilerServices;

const int Count = 300_000_000;
Sample sample = new Sample();
for (int round = 1; round <= 3; round++)
{
    Console.WriteLine($"round {round}: field {ReadField(sample)} ms, property {ReadProperty(sample)} ms, " +
        $"method {CallMethod(sample)} ms, not inlined {ReadNotInlined(sample)} ms");
}

static long ReadField(Sample s)
{
    Stopwatch watch = Stopwatch.StartNew();
    long sum = 0;
    for (int i = 0; i < Count; i++) { sum += s.Field; s.Field ^= 1; }
    return Check(sum, watch);
}

static long ReadProperty(Sample s)
{
    Stopwatch watch = Stopwatch.StartNew();
    long sum = 0;
    for (int i = 0; i < Count; i++) { sum += s.Property; s.Field ^= 1; }
    return Check(sum, watch);
}

static long CallMethod(Sample s)
{
    Stopwatch watch = Stopwatch.StartNew();
    long sum = 0;
    for (int i = 0; i < Count; i++) { sum += s.GetValue(); s.Field ^= 1; }
    return Check(sum, watch);
}

static long ReadNotInlined(Sample s)
{
    Stopwatch watch = Stopwatch.StartNew();
    long sum = 0;
    for (int i = 0; i < Count; i++) { sum += s.NotInlined; s.Field ^= 1; }
    return Check(sum, watch);
}

static long Check(long sum, Stopwatch watch)
{
    long elapsed = watch.ElapsedMilliseconds;
    if (sum != Count / 2)                           // using the sum keeps the loop from being removed
    {
        throw new InvalidOperationException("wrong sum");
    }
    return elapsed;
}

class Sample
{
    public int Field;

    public int Property => Field;

    public int GetValue() => Field;

    public int NotInlined
    {
        [MethodImpl(MethodImplOptions.NoInlining)]  // forbids inlining: a real call every time
        get => Field;
    }
}
