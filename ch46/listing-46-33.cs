// Listing 46.33: a borrowed array with an owner
using System.Buffers;
using System.Runtime.CompilerServices;

// What can go wrong: the array is used after it was given back
int[] mine = ArrayPool<int>.Shared.Rent(16);
mine[0] = 1965;
ArrayPool<int>.Shared.Return(mine);
int[] yours = ArrayPool<int>.Shared.Rent(16);
yours[0] = -1;                                                 // somebody else writes into it
Console.WriteLine($"my number: {mine[0]}");
ArrayPool<int>.Shared.Return(yours);

using (var numbers = new Borrowed<int>(3))
{
    numbers.Span[2] = 9;
    Console.WriteLine($"length: {numbers.Span.Length}, content: {string.Join(" ", numbers.Span.ToArray())}");
}

var late = new Borrowed<int>(3);
late.Dispose();
late.Dispose();                                                // does nothing: the array is given back once
try
{
    late.Span[0] = 1;
}
catch (ObjectDisposedException)
{
    Console.WriteLine("too late");
}

// .NET has a class like this: MemoryPool<T>. Its Memory is as long as the array, not as we have asked
using IMemoryOwner<int> owner = MemoryPool<int>.Shared.Rent(3);
Console.WriteLine($"IMemoryOwner: {owner.Memory.Length} elements");

// An array from the pool with exactly the wanted length, and only until Dispose
sealed class Borrowed<T> : IDisposable
{
    private readonly int length;
    private T[]? array;

    public Borrowed(int length)
    {
        this.length = length;
        array = ArrayPool<T>.Shared.Rent(length);
        array.AsSpan(0, length).Clear();                       // what the last one has left there
    }

    public Span<T> Span => (array ?? throw new ObjectDisposedException(nameof(Borrowed<T>))).AsSpan(0, length);

    public void Dispose()
    {
        if (Interlocked.Exchange(ref array, null) is T[] rented)
        {
            // References that stay in the array would keep their objects alive
            ArrayPool<T>.Shared.Return(rented, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }
    }
}
