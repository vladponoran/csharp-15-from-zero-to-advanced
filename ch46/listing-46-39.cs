#!/usr/bin/env dotnet
#:property AllowUnsafeBlocks=true
// Listing 46.39: memory outside of the heap
using System.Runtime.InteropServices;

long before = GC.GetTotalAllocatedBytes(precise: true);
using (var numbers = new NativeArray<double>(1_000_000))
{
    Span<double> span = numbers.Span;
    span.Fill(0.5);
    double sum = 0;
    foreach (double number in span)
    {
        sum += number;
    }
    long onHeap = GC.GetTotalAllocatedBytes(precise: true) - before;
    Console.WriteLine($"sum: {sum}, 8 million bytes, on the heap less than a thousand: {onHeap < 1_000}");
}

// Memory for elements that contain no references. The only unsafe lines of the program are in this class
sealed unsafe class NativeArray<T> : IDisposable where T : unmanaged
{
    private T* elements;

    public NativeArray(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        elements = (T*)NativeMemory.AllocZeroed((nuint)length, (nuint)sizeof(T));
        Length = length;
    }

    public int Length { get; private set; }

    public Span<T> Span
    {
        get
        {
            ObjectDisposedException.ThrowIf(elements is null, this);
            return new Span<T>(elements, Length);
        }
    }

    public void Dispose()
    {
        Release();
        GC.SuppressFinalize(this);
    }

    private void Release()
    {
        NativeMemory.Free(elements);                           // allowed with null as well
        elements = null;
        Length = 0;
    }

    ~NativeArray() => Release();
}
