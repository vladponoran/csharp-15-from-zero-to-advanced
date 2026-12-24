#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.21: params and collection expressions without arrays
int a = Environment.ProcessorCount, b = 7;                     // values that the compiler does not know

Console.WriteLine($"params int[]:             {Cost(() => LargestOfArray(a, b, 3))} bytes");
Console.WriteLine($"params ReadOnlySpan<int>: {Cost(() => Largest(a, b, 3))} bytes");
Console.WriteLine($"an existing array:        {Cost(() => Largest(Numbers.Known))} bytes");
Console.WriteLine($"a collection expression:  {Cost(() => { Span<int> numbers = [a, b, 3]; return Largest(numbers); })} bytes");
Console.WriteLine($"constants:                {Cost(() => { ReadOnlySpan<int> primes = [2, 3, 5, 7]; return Largest(primes); })} bytes");

static int LargestOfArray(params int[] values) => Largest(values);

static int Largest(params ReadOnlySpan<int> values)
{
    int largest = values[0];
    foreach (int value in values)
    {
        largest = Math.Max(largest, value);
    }
    return largest;
}

static long Cost(Func<int> work)
{
    work();
    long before = GC.GetAllocatedBytesForCurrentThread();
    work();
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

static class Numbers
{
    public static int[] Known { get; } = [4, 8, 15];
}
