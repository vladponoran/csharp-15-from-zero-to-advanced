#!/usr/bin/env dotnet
#:property Optimize=true
// Exercise 46.4: a list that begins on the stack
using System.Buffers;

Console.WriteLine($"primes up to 50:  {string.Join(" ", Primes(50))}");
Console.WriteLine($"primes up to 10,000: {Primes(10_000).Length}");

Sum(20);
Sum(10_000);
Console.WriteLine($"20 numbers:     {Cost(20)} bytes");
Console.WriteLine($"10,000 numbers: {Cost(10_000)} bytes");

static int[] Primes(int limit)
{
    using var primes = new SmallList<int>(stackalloc int[32]);
    for (int candidate = 2; candidate <= limit; candidate++)
    {
        bool isPrime = true;
        foreach (int prime in primes.Items)
        {
            if (prime * prime > candidate)
            {
                break;
            }
            if (candidate % prime == 0)
            {
                isPrime = false;
                break;
            }
        }
        if (isPrime)
        {
            primes.Add(candidate);
        }
    }
    return primes.Items.ToArray();
}

static long Sum(int count)
{
    using var numbers = new SmallList<int>(stackalloc int[32]);
    for (int i = 0; i < count; i++)
    {
        numbers.Add(i);
    }
    long sum = 0;
    foreach (int number in numbers.Items)
    {
        sum += number;
    }
    return sum;
}

static long Cost(int count)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    Sum(count);
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

// Uses the memory of the caller first, and arrays from the pool when it is full
ref struct SmallList<T>(Span<T> memory)
{
    private Span<T> memory = memory;
    private T[]? rented;
    private int count;

    public readonly ReadOnlySpan<T> Items => memory[..count];

    public void Add(T item)
    {
        if (count == memory.Length)
        {
            Grow();
        }
        memory[count++] = item;
    }

    public void Dispose()
    {
        T[]? array = rented;
        this = default;                                        // a second call finds nothing to return
        Return(array);
    }

    private void Grow()
    {
        T[] larger = ArrayPool<T>.Shared.Rent(Math.Max(16, 2 * memory.Length));
        memory.CopyTo(larger);
        T[]? old = rented;
        memory = rented = larger;
        Return(old);
    }

    private static void Return(T[]? array)
    {
        if (array is not null)
        {
            ArrayPool<T>.Shared.Return(array, clearArray: System.Runtime.CompilerServices.RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }
    }
}
